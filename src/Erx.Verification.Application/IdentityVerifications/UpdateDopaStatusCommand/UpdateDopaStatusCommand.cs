using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using Serilog;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.IdentityVerifications.UpdateDopaStatusCommand
{
    public class UpdateDopaStatusCommand : AzureAdHttpContextRequest, IRequest<UpdateDopaStatusCommandResult>
    {
        public string ApplicationId { get; set; }
        public bool IsForceRecheck { get; set; }
    }

    internal class UpdateDopaStatusCommandHandler : IRequestHandler<UpdateDopaStatusCommand, UpdateDopaStatusCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IExternalVerificationService _service;
        private readonly ILogger _logger;

        public UpdateDopaStatusCommandHandler(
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

        public async Task<UpdateDopaStatusCommandResult> Handle(UpdateDopaStatusCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var app = await _repository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);
                app.Dopa ??= new IdentityVerification { Reasons = new List<Reason>() };
                app.Dopa.Reasons ??= new List<Reason>();
                if (!request.IsForceRecheck && app.Dopa.Status is IdentityStatus.Completed or IdentityStatus.NotRequired) return new UpdateDopaStatusCommandResult();
                var datetime = _dateTimeProvider.UtcNow;

                if (!app.Nationality.IsThai) // non Thai investor
                {
                    app.Dopa = new IdentityVerification
                    {
                        LastUpdateDateTime = datetime,
                        Reasons = new List<Reason> { new() { DateTime = _dateTimeProvider.UtcNow, Message = "Non-Thai" } },
                        Status = IdentityStatus.NotRequired
                    };
                    await _repository.UpdateEntityAsync(app);
                    return new UpdateDopaStatusCommandResult();
                }

                var model = new ExternalVerificationRequest
                {
                    NationalIdCardNumber = app.NationalIdCard.IdCardNumber.Replace(" ", string.Empty),
                    LaserId = app.NationalIdCard.LaserId.Replace(" ", string.Empty).Replace("-", string.Empty),
                    DateOfBirth = app.DateOfBirth,
                    FirstName = app.FirstNameThai,
                    MiddleName = app.MiddleNameThai,
                    LastName = app.LastNameThai
                };

                var result = await _service.DopaAsync(model);
                app.Dopa.LastUpdateDateTime = datetime;
                app.Dopa.Status = result.IsError switch
                {
                    false when result.IsValid => IdentityStatus.Completed,
                    _ => IdentityStatus.InvalidIdentity
                };
                app.Dopa.Reasons.Add(new Reason
                {
                    DateTime = datetime,
                    Message = result.IsError switch
                    {
                        false when result.IsValid => result.Description,
                        _ => $"{result.ErrorMessage} - {result.Description}"
                    }
                });

                await _repository.UpdateEntityAsync(app);
            }
            catch (Exception e)
            {
                _logger.Error(e, "DOPA error");
            }

            return new UpdateDopaStatusCommandResult();
        }
    }
}
