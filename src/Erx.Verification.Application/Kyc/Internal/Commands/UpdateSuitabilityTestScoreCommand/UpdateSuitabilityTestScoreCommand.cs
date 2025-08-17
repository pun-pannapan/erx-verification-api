using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateSuitabilityTestScoreCommand
{
    public class UpdateSuitabilityTestScoreCommand : UpdateKycApplicationRequest, IRequest<UpdateSuitabilityTestScoreCommandResult>
    {
    }

    internal class UpdateSuitabilityTestScoreCommandHandler : IRequestHandler<UpdateSuitabilityTestScoreCommand, UpdateSuitabilityTestScoreCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IMediator _mediator;

        public UpdateSuitabilityTestScoreCommandHandler(IVerificationRepository<KycApplication> repository, IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        public async Task<UpdateSuitabilityTestScoreCommandResult> Handle(UpdateSuitabilityTestScoreCommand request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);
            await _mediator.Send(new UpdateKycApplicationCommand.UpdateKycApplicationCommand
            {
                Application = application,
                NextState = request.NextState
            }, cancellationToken);
            return new UpdateSuitabilityTestScoreCommandResult();
        }
    }
}
