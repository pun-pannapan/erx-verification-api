using Erx.Verification.Application.Mobile.Queries.GetInstrumentsQuery;
using Erx.Verification.Application.Mobile.Queries.GetLoyaltyProductQuery;
using Erx.Verification.Application.Mobile.Queries.GetUserAccountQuery;
using Erx.Verification.Application.Okta.Commands.ChangeUserPasswordCommand;
using Erx.Verification.Application.Okta.Commands.UpdateLoyaltySettingCommand;
using Erx.Verification.Domain.DataTransferObjects;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Api.Controllers.Version1_0
{
    [ApiController]
    [Route("v/{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [Authorize]
    public class MobileController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MobileController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route("UserAccount")]
        [ProducesResponseType(typeof(GetUserAccountQueryResult), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ErrorResponse), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> UserAccount(CancellationToken token)
        {
            var result = await _mediator.Send(new GetUserAccountQuery(), token);
            return Ok(result);
        }

        [HttpGet]
        [Route("LoyaltyProduct")]
        [ProducesResponseType(typeof(GetLoyaltyProductQueryResult), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ErrorResponse), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> GetLoyaltyProductAsync(CancellationToken token)
        {
            var result = await _mediator.Send(new GetLoyaltyProductQuery(), token);
            return Ok(result);
        }

        [HttpPatch]
        [Route("LoyaltyEnable")]
        [ProducesResponseType(typeof(UpdateLoyaltySettingCommandResult), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ErrorResponse), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> LoyaltyEnable(UpdateLoyaltySettingCommand request, CancellationToken token)
        {
            var result = await _mediator.Send(request, token);
            return Ok(result);
        }

        [HttpGet]
        [AllowAnonymous]
        [Route("Instruments")]
        [ProducesResponseType(typeof(List<GetInstrumentsQueryResult>), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ErrorResponse), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> LoyaltyEnable(CancellationToken token)
        {
            var result = await _mediator.Send(new GetInstrumentsQuery(), token);
            return Ok(result);
        }

        [HttpPost]
        [Route("ChangeUserPassword")]
        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ErrorResponse), (int)HttpStatusCode.BadRequest)]
        [ProducesResponseType((int)HttpStatusCode.InternalServerError)]
        public async Task<IActionResult> ChangeUserPassword(ChangeUserPasswordCommand request, CancellationToken token)
        {
            var result = await _mediator.Send(request, token);
            return Ok(result);
        }
    }
}
