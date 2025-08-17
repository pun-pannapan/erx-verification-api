using Erx.Verification.Application.Kyc.Internal.Queries.GetStateValueQuery;
using Erx.Verification.Application.PepList.Commands.CheckPepListCommand;
using Erx.Verification.Application.PepList.Queries.GetPepListVerifyByNameQuery;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Api.Controllers.Version1_1
{
    [Route("api/[controller]")]
    [ApiController]
    public class PepListController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PepListController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route("{name}")]
        public async Task<IActionResult> GetPepListVerify(string name, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetPepListVerificationQuery
            {
                Name = name,
            }, cancellationToken);
            return Ok(result);
        }

        [HttpPost]
        [Route("schedule/{date}")]
        public async Task<IActionResult> PostManualScheduleTrigger(string date, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new CheckPepListCommand
            {
                Date = date,
            }, cancellationToken);
            return Ok(result);
        }
    }
}
