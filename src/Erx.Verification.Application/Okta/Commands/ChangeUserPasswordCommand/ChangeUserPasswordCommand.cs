using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Okta.Commands.ChangeUserPasswordCommand
{
    public class ChangeUserPasswordCommand : OktaHttpContextRequest, IRequest<bool>
    {
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
    }

    internal class ChangeUserPasswordCommandHandler : IRequestHandler<ChangeUserPasswordCommand, bool>
    {
        private readonly IOktaService _oktaService;

        public ChangeUserPasswordCommandHandler(
            IOktaService oktaService)
        {
            _oktaService = oktaService;
        }

        public async Task<bool> Handle(ChangeUserPasswordCommand request, CancellationToken cancellationToken)
        {
            await _oktaService.ChangeUserPasswordAsync(
                        request.OktaId,
                        request.OldPassword,
                        request.NewPassword,
                        cancellationToken);
            return true;
        }
    }
}
