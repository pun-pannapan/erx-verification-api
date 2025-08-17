using Erx.Verification.Application.Okta.Commands.EnrollSmsFactorCommand;
using Erx.Verification.Application.Okta.Commands.ResendSmsCommand;
using Erx.Verification.Application.Okta.Commands.VerifySmsCommand;
using Erx.Verification.Application.Okta.Queries.IsUserVerifiedQuery;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Api.Controllers.Version1_1
{
    [ApiController]
    [Route("v/{version:apiVersion}/[controller]")]
    [ApiVersion("1.1")]
    public class OktaController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OktaController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route("Verified")]
        [Authorize]
        public async Task<IActionResult> GetIsVerifiedUserAsync(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new IsUserVerifiedQuery(), cancellationToken);
            return Ok(result);
        }

        [HttpPost]
        [Route("Sms")]
        [Authorize]
        public async Task<IActionResult> EnrollSmsMfaAsync(EnrollSmsFactorCommand request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(request, cancellationToken);
            return Ok(result);
        }

        [HttpPost]
        [Route("Resend-Sms")]
        [Authorize]
        public async Task<IActionResult> ResendSmsMfaAsync(ResendSmsCommand request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(request, cancellationToken);
            return Ok(result);
        }

        [HttpPost]
        [Route("Verify")]
        [Authorize]
        public async Task<IActionResult> VerifySmsMfaAsync(VerifySmsCommand request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(request, cancellationToken);
            return Ok(result);
        }
    }
}
