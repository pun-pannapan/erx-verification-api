using Erx.Verification.Application.Investors.Commands.SendPendingInvestorEmailNotificationCommand;
using Erx.Verification.Application.Investors.Commands.SendPendingKycEmailNotificationCommand;
using Erx.Verification.Application.Investors.Commands.UpdateRevenueSharingMethodCommand;
using Erx.Verification.Application.Investors.Queries.GetMonthlyAccountOpeningReportQuery;
using Erx.Verification.Application.Investors.Queries.GetRenewKycReportQuery;
using Erx.Verification.Application.Investors.Queries.GetVerificationStatusQuery;
using Erx.Verification.Application.Verifications.Queries.GetVerificationsQuery;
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
    public class InvestorsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public InvestorsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route("Status")]
        [Authorize]
        public async Task<IActionResult> GetStatusAsync(CancellationToken token)
        {
            var result = await _mediator.Send(new GetVerificationStatusQuery(), token);
            return Ok(result);
        }

        [HttpPatch]
        [Route("RevenueSharingMethod")]
        [Authorize]
        public async Task<IActionResult> UpdateRevenueSharingMethodAsync([FromQuery] string method, CancellationToken token)
        {
            var result = await _mediator.Send(new UpdateRevenueSharingMethodCommand
            {
                RevenueSharingMethod = method
            }, token);
            return Ok(result);
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("{id}/Verifications")]
        public async Task<IActionResult> GetVerificationsAsync([FromRoute] string id, CancellationToken token)
        {
            var result = await _mediator.Send(new GetVerificationsQuery { InvestorId = id }, token);
            return Ok(result);
        }

        [HttpPost]
        [Route("PendingInvestorEmail")]
        public async Task<IActionResult> SendPendingInvestorEmailNotificationAsync(CancellationToken token)
        {
            await _mediator.Send(new SendPendingInvestorEmailNotificationCommand(), token);
            return Ok();
        }

        [HttpPost]
        [Route("PendingKycEmail")]
        public async Task<IActionResult> SendPendingKycEmailNotificationAsync(CancellationToken token)
        {
            await _mediator.Send(new SendPendingKycEmailNotificationCommand(), token);
            return Ok();
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("MonthlyAccountOpeningReport")]
        public async Task<IActionResult> GetMonthlyAccountOpeningReport([FromQuery] GetMonthlyAccountOpeningReportQuery request, CancellationToken token)
        {
            var result = await _mediator.Send(request, token);
            return Ok(result);
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("RenewKycReport")]
        public async Task<IActionResult> GetRenewKycReport([FromQuery] GetRenewKycReportQuery request, CancellationToken token)
        {
            var result = await _mediator.Send(request, token);
            return Ok(result);
        }
    }
}
