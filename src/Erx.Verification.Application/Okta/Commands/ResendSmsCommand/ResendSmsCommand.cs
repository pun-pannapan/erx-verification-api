using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Okta.Commands.ResendSmsCommand
{
    public class ResendSmsCommand : OktaHttpContextRequest, IRequest<ResendSmsCommandResult>
    {
        public string FactorId { get; set; }
    }

    internal class ResendSmsCommandHandler : IRequestHandler<ResendSmsCommand, ResendSmsCommandResult>
    {
        private readonly IOktaService _oktaService;

        public ResendSmsCommandHandler(IOktaService oktaService)
        {
            _oktaService = oktaService;
        }

        public async Task<ResendSmsCommandResult> Handle(ResendSmsCommand request, CancellationToken cancellationToken)
        {
            await _oktaService.ResendSmsMfaAsync(request.OktaId, request.FactorId);
            return new ResendSmsCommandResult();
        }
    }
}
