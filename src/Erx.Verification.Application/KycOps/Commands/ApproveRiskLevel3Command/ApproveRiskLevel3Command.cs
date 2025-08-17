using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.QueueObjects;
using MediatR;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.ApproveRiskLevel3Command
{
    public class ApproveRiskLevel3Command : AzureAdHttpContextRequest, IRequest<ApproveRiskLevel3CommandResult>
    {
        public string Id { get; set; }
        public RiskApprovalInformation Approve1 { get; set; }
        public RiskApprovalInformation Approve2 { get; set; }
    }

    internal class ApproveRiskLevel3CommandHandler : IRequestHandler<ApproveRiskLevel3Command, ApproveRiskLevel3CommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IExchangeRepository<InvestorV2> _exchange;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMediator _mediator;
        private readonly IBackgroundQueueService<IdentityCheckModel> _channel;

        public ApproveRiskLevel3CommandHandler(
            IVerificationRepository<KycApplication> repository,
            IExchangeRepository<InvestorV2> exchange,
            IDateTimeProvider dateTimeProvider,
            IMediator mediator,
            IBackgroundQueueService<IdentityCheckModel> channel)
        {
            _repository = repository;
            _exchange = exchange;
            _dateTimeProvider = dateTimeProvider;
            _mediator = mediator;
            _channel = channel;
        }

        public async Task<ApproveRiskLevel3CommandResult> Handle(ApproveRiskLevel3Command request, CancellationToken cancellationToken)
        {
            var app = await _repository.GetEntityByIdAsync(request.Id, skipCache: true);
            var approve1 = MapApproveInformation(request.Approve1, request.Name);
            var approve2 = MapApproveInformation(request.Approve2, request.Name);
            app.RiskLevel3.Approves = new List<Approve> { approve1, approve2 };

            app.RiskLevel3.LastUpdateDateTime = _dateTimeProvider.UtcNow;
            app.LastUpdateDateTime = _dateTimeProvider.UtcNow;
            app.LastUpdatedBy = request.Name;
            app.RiskLevel3.Status = approve2.Status switch
            {
                ApproveStatus.Approved => IdentityStatus.Completed,
                ApproveStatus.Rejected => IdentityStatus.InvalidIdentity,
                _ => app.RiskLevel3.Status
            };
            await _repository.UpdateEntityAsync(app);

            var investor = await _exchange.GetEntityByIdAsync(app.InvestorId);

            if (investor != null)
            {
                investor.ApexPrimaryAccountVerificationLevel = app.CurrentVerificationLevel;
            }

            if (approve2.Status == ApproveStatus.Approved)
            {

                await _channel.EnqueueAsync(new IdentityCheckModel
                {
                    ApplicationId = app.Id
                }, cancellationToken);
            }

            if (approve2.Status == ApproveStatus.Rejected)
            {
                await _mediator.Send(new RejectKycApplicationCommand.RejectKycApplicationCommand
                {
                    Id = request.Id,
                    Name = request.Name,
                    Reason = approve2.Reason
                }, cancellationToken);
            }

            return new ApproveRiskLevel3CommandResult();
        }

        private Approve MapApproveInformation(RiskApprovalInformation approval, string updatedBy)
        {
            return new Approve
            {
                Name = approval.Name,
                Reason = approval.Reason,
                DateTime = _dateTimeProvider.Parse(approval.Date),
                Status = Enum.TryParse<ApproveStatus>(approval.Status, true, out var v) ? v : ApproveStatus.Pending,
                UpdatedBy = updatedBy
            };
        }
    }
}
