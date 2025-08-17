using Erx.Verification.Application.ApiKey.Commands.CreateApiKeyCommand;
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
    public class ApiKeyController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ApiKeyController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = "OC")]
        public async Task<IActionResult> CreateApiKeyAsync([FromBody] CreateApiKeyCommand request, CancellationToken token)
        {
            var result = await _mediator.Send(request, token);
            return Ok(result);
        }
    }
}
