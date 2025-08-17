using Erx.Verification.Application.Okta.Queries.IsUserVerifiedQuery;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Api.Controllers.Version1_0
{
    [ApiController]
    [Route("v/{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class OktaController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OktaController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route("verified")]
        [Authorize]
        public async Task<IActionResult> GetIsVerifiedUserAsync(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new IsUserVerifiedQuery(), cancellationToken);
            return Ok(result);
        }
    }
}
