using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateLivenessTestCommand
{
    public class UpdateLivenessTestCommand : UpdateKycApplicationRequest, IRequest<UpdateLivenessTestCommandResult>
    {
    }

    internal class UpdateLivenessTestCommandHandler : IRequestHandler<UpdateLivenessTestCommand, UpdateLivenessTestCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IMediator _mediator;

        public UpdateLivenessTestCommandHandler(IVerificationRepository<KycApplication> repository, IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        public async Task<UpdateLivenessTestCommandResult> Handle(UpdateLivenessTestCommand request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);

            await _mediator.Send(new UpdateKycApplicationCommand.UpdateKycApplicationCommand
            {
                Application = application,
                NextState = request.NextState
            }, cancellationToken);
            return new UpdateLivenessTestCommandResult();
        }
    }
}
