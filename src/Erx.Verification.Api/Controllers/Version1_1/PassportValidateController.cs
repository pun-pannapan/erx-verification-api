using Erx.Verification.Application.PassportValidate.Commands.PassportValidateCommand;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Api.Controllers.Version1_1
{
    [Route("api/[controller]")]
    [ApiController]
    public class PassportValidateController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PassportValidateController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Route("schedule")]
        public async Task<IActionResult> PostManualScheduleTrigger(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new PassportValidateCommand(), cancellationToken);
            return Ok(result);
        }
    }
}
