using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.IdentityVerifications.UpdateComplyAdvantageCommand
{
    public class UpdateComplyAdvantageCommand : AzureAdHttpContextRequest, IRequest<UpdateComplyAdvantageCommandResult>
    {
        public string ApplicationId { get; set; }
        public bool IsForceRecheck { get; set; }
    }

    internal class UpdateComplyAdvantageCommandHandler : IRequestHandler<UpdateComplyAdvantageCommand, UpdateComplyAdvantageCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IExternalVerificationService _service;
        private readonly ILogger _logger;

        public UpdateComplyAdvantageCommandHandler(
            IVerificationRepository<KycApplication> repository,
            IDateTimeProvider dateTimeProvider,
            IExternalVerificationService service,
            ILogger logger)
        {
            _repository = repository;
            _dateTimeProvider = dateTimeProvider;
            _service = service;
            _logger = logger;
        }

        public async Task<UpdateComplyAdvantageCommandResult> Handle(UpdateComplyAdvantageCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var app = await _repository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);
                app.ComplyAdvantage ??= new IdentityVerification { Reasons = new List<Reason>() };
                var complyAdvantage = app.ComplyAdvantage;
                if (!request.IsForceRecheck && complyAdvantage.Status is IdentityStatus.Completed) return new UpdateComplyAdvantageCommandResult();
                var isMarried = app.Family.IsMarried ?? false;
                if (app.IsRenewKyc && app.Family.Spouse is null && isMarried)
                {
                    app.ComplyAdvantage.Reasons.Add(new Reason
                    {
                        DateTime = _dateTimeProvider.UtcNow,
                        Message = "Verification skipped, no spouse"
                    });
                    return new UpdateComplyAdvantageCommandResult();
                }

                var results = new List<ExternalVerificationResponse>
                {
                    await _service.ComplyAdvantageAsync(new ExternalVerificationRequest
                    {
                        DateOfBirth = app.DateOfBirth,
                        FirstName = app.FirstNameEnglish,
                        MiddleName = app.MiddleNameEnglish,
                        LastName = app.LastNameEnglish,
                        ApplicationId = app.Id
                    })
                };

                if (app.Nationality.IsThai) // Thai investor
                {
                    results.AddRange(new[]
                    {
                        // Thai name with title
                        await _service.ComplyAdvantageAsync(new ExternalVerificationRequest
                        {
                            DateOfBirth = app.DateOfBirth,
                            FirstName = $"{app.Title.Thai} {app.FirstNameThai}",
                            MiddleName = app.MiddleNameThai,
                            LastName = app.LastNameThai,
                            ApplicationId = app.Id
                        }),

                        // Thai name without title
                        await _service.ComplyAdvantageAsync(new ExternalVerificationRequest
                        {
                            DateOfBirth = app.DateOfBirth,
                            FirstName = app.FirstNameThai,
                            MiddleName = app.MiddleNameThai,
                            LastName = app.LastNameThai,
                            ApplicationId = app.Id
                        })
                    });
                }

                if (app.Family.Spouse is not null)
                {
                    var result = await _service.ComplyAdvantageAsync(new ExternalVerificationRequest
                    {
                        FirstName = app.Family.Spouse.FirstName,
                        MiddleName = app.Family.Spouse.MiddleName,
                        LastName = app.Family.Spouse.LastName,
                        ApplicationId = app.Id
                    });

                    results.Add(result);
                }

                var datetime = _dateTimeProvider.UtcNow;
                complyAdvantage.LastUpdateDateTime = datetime;
                complyAdvantage.Status = results.Any(e => e.IsError) switch
                {
                    false when results.All(e => e.IsValid) => IdentityStatus.Completed,
                    _ => IdentityStatus.InvalidIdentity
                };

                var reasons = results.Select(e => new Reason
                {
                    DateTime = datetime,
                    Message = e.IsError switch
                    {
                        false when e.IsValid => "no match",
                        _ => $"{e.ErrorMessage} - {e.Description}"
                    }
                });
                complyAdvantage.Reasons.AddRange(reasons);
                app.ComplyAdvantage = complyAdvantage;
                await _repository.UpdateEntityAsync(app);
            }
            catch (Exception e)
            {
                _logger.Error(e, "ComplyAdvantage error");
            }

            return new UpdateComplyAdvantageCommandResult();
        }
    }
}
