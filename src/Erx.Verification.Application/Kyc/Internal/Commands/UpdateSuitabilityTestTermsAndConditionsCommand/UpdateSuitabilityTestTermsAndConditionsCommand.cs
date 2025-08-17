using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateSuitabilityTestTermsAndConditionsCommand
{
    public class UpdateSuitabilityTestTermsAndConditionsCommand : UpdateKycApplicationRequest, IRequest<UpdateSuitabilityTestTermsAndConditionsCommandResult>
    {
        public bool IsAcceptedRisk { get; set; }
    }

    internal class UpdateSuitabilityTestTermsAndConditionsCommandHandler : IRequestHandler<UpdateSuitabilityTestTermsAndConditionsCommand, UpdateSuitabilityTestTermsAndConditionsCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IMediator _mediator;
        private readonly IDateTimeProvider _dateTimeProvider;

        public UpdateSuitabilityTestTermsAndConditionsCommandHandler(
            IVerificationRepository<KycApplication> repository,
            IMediator mediator,
            IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _mediator = mediator;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<UpdateSuitabilityTestTermsAndConditionsCommandResult> Handle(UpdateSuitabilityTestTermsAndConditionsCommand request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);
            application.SuitabilityTest ??= new SuitabilityTest();
            application.SuitabilityTest.LastUpdateDateTime = _dateTimeProvider.UtcNow;
            application.SuitabilityTest.IsAcceptedRisk = request.IsAcceptedRisk;
            if (application.KnowledgeTest == null)
            {
                application.KnowledgeTest = new KnowledgeTest
                {
                    Status = KnowledgeTestStatus.Unfinished,
                    LastUpdateDateTime = _dateTimeProvider.UtcNow
                };
            }
            await _mediator.Send(new UpdateKycApplicationCommand.UpdateKycApplicationCommand
            {
                Application = application,
                NextState = request.NextState
            }, cancellationToken);
            return new UpdateSuitabilityTestTermsAndConditionsCommandResult();
        }
    }
}
