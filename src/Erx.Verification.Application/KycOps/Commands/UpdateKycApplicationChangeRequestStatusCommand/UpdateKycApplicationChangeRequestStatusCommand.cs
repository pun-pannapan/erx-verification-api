using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification.ChangeRequest;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.QueueObjects;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using Serilog;

namespace Erx.Verification.Application.KycOps.Commands.UpdateKycApplicationChangeRequestStatusCommand
{
    public class UpdateKycApplicationChangeRequestStatusCommand : AzureAdHttpContextRequest, IRequest<UpdateKycApplicationChangeRequestStatusCommandResult>
    {
        public string Id { get; set; }
        public string Status { get; set; }
        public string RejectReason { get; set; }
    }

    internal class UpdateKycApplicationChangeRequestStatusCommandHandler : IRequestHandler<UpdateKycApplicationChangeRequestStatusCommand, UpdateKycApplicationChangeRequestStatusCommandResult>
    {
        private readonly IVerificationRepository<KycApplicationChangeRequest> _changeRequestRepository;
        private readonly IVerificationRepository<KycApplication> _applicationRepository;
        private readonly IBackgroundQueueService<IdentityCheckModel> _identityCheckService;
        private readonly IExchangeRepository<InvestorV2> _investorV2Repository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly ILogger _logger;

        public UpdateKycApplicationChangeRequestStatusCommandHandler(
            IVerificationRepository<KycApplicationChangeRequest> changeRequestRepository,
            IDateTimeProvider dateTimeProvider,
            IVerificationRepository<KycApplication> applicationRepository,
            IExchangeRepository<InvestorV2> investorV2Repository,
            IBackgroundQueueService<IdentityCheckModel> identityCheckService,
            ILogger logger)
        {
            _changeRequestRepository = changeRequestRepository;
            _dateTimeProvider = dateTimeProvider;
            _applicationRepository = applicationRepository;
            _identityCheckService = identityCheckService;
            _investorV2Repository = investorV2Repository;
            _logger = logger;
        }

        public async Task<UpdateKycApplicationChangeRequestStatusCommandResult> Handle(UpdateKycApplicationChangeRequestStatusCommand request, CancellationToken cancellationToken)
        {
            var status = Enum.Parse<ChangeRequestStatus>(request.Status, true);
            var changeRequest = await _changeRequestRepository.GetEntityByIdAsync(request.Id, skipCache: true);
            changeRequest.Status = status;
            changeRequest.UpdatedStatusBy = request.Name;
            changeRequest.LastUpdatedDateTime = _dateTimeProvider.UtcNow;

            switch (status)
            {
                case ChangeRequestStatus.Rejected:
                    changeRequest.RejectReason = request.RejectReason;
                    break;
                case ChangeRequestStatus.Approved:
                    changeRequest.After.LastUpdateDateTime = _dateTimeProvider.UtcNow;
                    changeRequest.After.RiskLevel3 = null;
                    changeRequest.After.LastUpdatedBy = request.Name;
                    await _applicationRepository.UpdateEntityAsync(changeRequest.After);
                    await _identityCheckService.EnqueueAsync(new IdentityCheckModel
                    {
                        ApplicationId = changeRequest.After.Id
                    }, cancellationToken);
                    break;
                case ChangeRequestStatus.Pending:
                default:
                    return new UpdateKycApplicationChangeRequestStatusCommandResult();
            }

            await _changeRequestRepository.UpdateEntityAsync(changeRequest);
            return new UpdateKycApplicationChangeRequestStatusCommandResult();
        }
    }
}
