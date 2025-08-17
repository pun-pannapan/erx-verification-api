using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.UpdatePassportDuplicateCommand
{
    public class UpdatePassportDuplicateCommand : AzureAdHttpContextRequest, IRequest<UpdatePassportDuplicateCommandResult>
    {
        public string ApplicationId { get; set; }
        public PassportValidateStatus Status { get; set; }
        public string OperatorId { get; set; }
        public string Reason { get; set; }
    }

    internal class UpdatePassportDuplicateCommandHandler : IRequestHandler<UpdatePassportDuplicateCommand, UpdatePassportDuplicateCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _kycRepository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public UpdatePassportDuplicateCommandHandler(
            IVerificationRepository<KycApplication> kycRepository,
            IDateTimeProvider dateTimeProvider)
        {
            _kycRepository = kycRepository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<UpdatePassportDuplicateCommandResult> Handle(UpdatePassportDuplicateCommand request, CancellationToken cancellationToken)
        {
            var application = await _kycRepository.GetEntityByIdAsync(request.ApplicationId);

            if (application != null)
            {
                if (application.PassportValidate == null)
                {
                    application.PassportValidate = new Domain.Models.Verification.PassportValidateList.PassportValidate();
                }

                application.PassportValidate.Status = request.Status;
                application.PassportValidate.LastUpdateDateTime = _dateTimeProvider.UtcNow;
                application.PassportValidate.VerifiedBy = request.Name;
                application.PassportValidate.VerifiedById = request.OperatorId;
                application.PassportValidate.VerifiedMessage = request.Reason;

                if (request.Status == PassportValidateStatus.Reject)
                {
                    application.State = KycState.Rejected;
                }

                await _kycRepository.UpdateEntityAsync(application);
            }

            return new UpdatePassportDuplicateCommandResult();
        }
    }

}
