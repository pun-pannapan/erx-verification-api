using Erx.Verification.Api.Authentications;
using Erx.Verification.Application.Pii.Queries.GetInvestorPiiQuery;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Api.Controllers.Version1_0
{
    [ApiController]
    [Route("v/{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class PiiController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PiiController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Route("{token}")]
        [Authorize(AuthenticationSchemes = ApiKeyAuthenticationDefaults.SchemaName, Policy = ApiKeyAuthenticationDefaults.PiiPolicy)]
        public async Task<IActionResult> GetInvestorPiiInformationAsync([FromRoute] string token, [FromBody] List<string> ids, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetInvestorPiiQuery
            {
                Token = token,
                Ids = ids
            }, cancellationToken);
            return Ok(result);
        }
    }
}
