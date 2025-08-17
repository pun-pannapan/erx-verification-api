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

namespace Erx.Verification.Application.IdentityVerifications.UpdateLedStatusCommand
{
    public class UpdateLedStatusCommand : AzureAdHttpContextRequest, IRequest<UpdateLedStatusCommandResult>
    {
        public string ApplicationId { get; set; }
        public bool IsForceRecheck { get; set; }
    }

    internal class UpdateLedStatusCommandHandler : IRequestHandler<UpdateLedStatusCommand, UpdateLedStatusCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IExternalVerificationService _service;
        private readonly ILogger _logger;

        public UpdateLedStatusCommandHandler(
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

        public async Task<UpdateLedStatusCommandResult> Handle(UpdateLedStatusCommand request, CancellationToken cancellationToken)
        {
            var app = await _repository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);
            app.Led ??= new IdentityVerification { Reasons = new List<Reason>() };
            if (!request.IsForceRecheck && app.Led.Status is IdentityStatus.Completed or IdentityStatus.NotRequired) return new UpdateLedStatusCommandResult();
            var datetime = _dateTimeProvider.UtcNow;
            if (!app.Nationality.IsThai) // non Thai investor
            {
                app.Led = new IdentityVerification
                {
                    LastUpdateDateTime = datetime,
                    Reasons = new List<Reason> { new() { DateTime = _dateTimeProvider.UtcNow, Message = "Non-Thai" } },
                    Status = IdentityStatus.NotRequired
                };
                await _repository.UpdateEntityAsync(app);
                return new UpdateLedStatusCommandResult();
            }

            try
            {
                var model = new ExternalVerificationRequest
                {
                    NationalIdCardNumber = app.NationalIdCard.IdCardNumber.Replace(" ", string.Empty),
                    LaserId = app.NationalIdCard.LaserId.Replace(" ", string.Empty).Replace("-", string.Empty),
                    DateOfBirth = app.DateOfBirth,
                    FirstName = app.FirstNameThai,
                    MiddleName = app.MiddleNameThai,
                    LastName = app.LastNameThai
                };

                var result = await _service.LedAsync(model);
                app.Led.LastUpdateDateTime = datetime;
                app.Led.Status = result.IsError switch
                {
                    false when result.IsValid => IdentityStatus.Completed,
                    _ => IdentityStatus.InvalidIdentity
                };

                app.Led.Reasons.Add(new Reason
                {
                    DateTime = _dateTimeProvider.UtcNow,
                    Message = result.IsError switch
                    {
                        false when result.IsValid => "not blacklisted",
                        _ => $"{result.ErrorMessage} - {result.Description}"
                    }
                });

                await _repository.UpdateEntityAsync(app);
            }
            catch (Exception e)
            {
                _logger.Error(e, "LED error");

                app.Led.LastUpdateDateTime = datetime;
                app.Led.Status = IdentityStatus.InvalidIdentity;
                app.Led.Reasons.Add(new Reason
                {
                    DateTime = _dateTimeProvider.UtcNow,
                    Message = "Request timeout"
                });
                await _repository.UpdateEntityAsync(app);
            }

            return new UpdateLedStatusCommandResult();
        }
    }
}
