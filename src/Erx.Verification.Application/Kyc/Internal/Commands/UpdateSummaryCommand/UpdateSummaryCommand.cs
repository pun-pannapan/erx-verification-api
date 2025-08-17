using Erx.Verification.Application.PipelineBehaviors;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateSummaryCommand
{
    public class UpdateSummaryCommand : UpdateKycApplicationRequest, IRequest<UpdateSummaryCommandResult>
    {
    }

    internal class UpdateSummaryCommandHandler : IRequestHandler<UpdateSummaryCommand, UpdateSummaryCommandResult>
    {
        private readonly IMediator _mediator;

        public UpdateSummaryCommandHandler(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<UpdateSummaryCommandResult> Handle(UpdateSummaryCommand request, CancellationToken cancellationToken)
        {
            await _mediator.Send(new ApplicationCompletedCommand.ApplicationCompletedCommand
            {
                ApplicationId = request.ApplicationId
            }, cancellationToken);

            return new UpdateSummaryCommandResult();
        }
    }
}
