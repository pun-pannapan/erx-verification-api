using Erx.Verification.Application.Ocr.Queries.PassportQuery;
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
    public class OcrController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OcrController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Authorize]
        [Route("passport")]
        public async Task<IActionResult> OcrPassportAsync([FromBody] object request, CancellationToken token)
        {
            var result = await _mediator.Send(new PassportQuery
            {
                Request = request
            }, token);
            return Ok(result);
        }
    }
}
