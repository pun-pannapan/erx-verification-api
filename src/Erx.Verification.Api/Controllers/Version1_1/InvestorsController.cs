using Erx.Verification.Application.Investors.Queries.GetDopaInfoQuery;
using Erx.Verification.Application.Investors.Queries.GetPassportValidateListQuery;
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
    public class InvestorsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public InvestorsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("Dopa")]
        public async Task<IActionResult> GetRenewKycReport([FromBody] GetDopaInfoQuery request, CancellationToken token)
        {
            var result = await _mediator.Send(request, token);
            return Ok(result);
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("{id}/passportValidateList")]
        public async Task<IActionResult> GetPassportValidateListAsync([FromRoute] string id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetPassportValidateListQuery()
            {
                Id = id
            }, cancellationToken);
            return Ok(result);
        }
    }
}
