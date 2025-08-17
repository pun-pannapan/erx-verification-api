using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.QueueObjects;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.CreateRiskUpdateApprovesCommand
{
    public class CreateRiskUpdateApprovesCommand : AzureAdHttpContextRequest, IRequest<CreateRiskUpdateApprovesCommandResult>
    {
        public string Id { get; set; }
        public Approve Approve1 { get; set; }
        public Approve Approve2 { get; set; }
    }

    internal class CreateRiskUpdateApprovesCommandHandler : IRequestHandler<CreateRiskUpdateApprovesCommand, CreateRiskUpdateApprovesCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _kycRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IBackgroundQueueService<IdentityCheckModel> _channel;

        public CreateRiskUpdateApprovesCommandHandler(
            IVerificationRepository<KycApplication> kycRepository,
            IDateTimeProvider dateTimeProvider,
            IBackgroundQueueService<IdentityCheckModel> channel)
        {
            _kycRepository = kycRepository;
            _dateTimeProvider = dateTimeProvider;
            _channel = channel;
        }

        public async Task<CreateRiskUpdateApprovesCommandResult> Handle(CreateRiskUpdateApprovesCommand request, CancellationToken cancellationToken)
        {
            var app = await _kycRepository.GetEntityByIdAsync(request.Id);
            app.RiskUpdateApprove ??= new RiskUpdateApprove();
            app.RiskUpdateApprove.Status = IdentityStatus.Error;
            if (request.Approve1 is not null)
            {
                app.RiskUpdateApprove.Approve1 = MapApprove(request.Approve1, request.Name);
            }

            if (request.Approve2 is not null)
            {
                app.RiskUpdateApprove.Approve2 = MapApprove(request.Approve2, request.Name);
            }

            if (app.RiskUpdateApprove.Approve1 is not null &&
                app.RiskUpdateApprove.Approve2 is not null &&
                app.RiskUpdateApprove.Approve1.Status == ApproveStatus.Approved &&
                app.RiskUpdateApprove.Approve2.Status == ApproveStatus.Approved)
            {
                app.RiskUpdateApprove.Status = IdentityStatus.Completed;
            }

            await _kycRepository.UpdateEntityAsync(app);

            await _channel.EnqueueAsync(new IdentityCheckModel
            {
                ApplicationId = app.Id
            }, cancellationToken);

            return new CreateRiskUpdateApprovesCommandResult();
        }

        private Domain.Models.Verification.Kyc.Approve MapApprove(Approve approve, string name)
        {
            return new Domain.Models.Verification.Kyc.Approve
            {
                DateTime = _dateTimeProvider.Parse(approve.DateTime),
                Name = approve.Name,
                Reason = approve.Reason,
                Status = Enum.Parse<ApproveStatus>(approve.Status),
                UpdatedBy = name
            };
        }
    }
}
