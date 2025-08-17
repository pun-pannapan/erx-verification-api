using Erx.Verification.Application.KycOps.Commands.CreateReKycApplicationCommand;
using Erx.Verification.Application.KycOps.Commands.CreateRiskUpdateApprovesCommand;
using Erx.Verification.Application.KycOps.Commands.ResetVerificationLevelCommand;
using Erx.Verification.Application.KycOps.Commands.UpdateReKycApplicationChangeRequestByIdCommand;
using Erx.Verification.Application.KycOps.Commands.UpdateReKycDuplicateCommand;
using Erx.Verification.Application.KycOps.Queries.GetReKycApplicationChangeRequestByIdQuery;
using Erx.Verification.Application.KycOps.Queries.GetReKycApplicationsQuery;
using Erx.Verification.Application.KycOps.Queries.GetRiskUpdatedApplicationsQuery;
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
    public class ReKycController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ReKycController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("{id}")]
        //[ProducesResponseType(typeof(GetReKycApplicationChangeRequestByIdQueryResult), 200)]
        public async Task<IActionResult> GetPendingReKycApplicationByIdAsync([FromRoute] string id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetReKycApplicationChangeRequestByIdQuery
            {
                Id = id
            }, cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("")]
        //[ProducesResponseType(typeof(GetReKycApplicationsQueryResult), 200)]
        public async Task<IActionResult> GetPendingReKycApplicationsAsync(
            [FromQuery] int page,
            [FromQuery] int pageSize,
            [FromQuery] string investorId,
            [FromQuery] string customerName,
            [FromQuery] string customerType,
            [FromQuery] string emailAddress,
            [FromQuery] string complyAdvantage,
            [FromQuery] string dopa,
            [FromQuery] string led,
            [FromQuery] string mati,
            [FromQuery] bool? isFatcaCompleted,
            [FromQuery] string submittedDateTime,
            [FromQuery] string lastUpdatedBy,
            [FromQuery] string sort,
            [FromQuery] string order,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetReKycApplicationsQuery
            {
                PageSize = pageSize,
                Page = page,
                InvestorId = investorId,
                CustomerName = customerName,
                CustomerType = customerType,
                EmailAddress = emailAddress,
                ComplyAdvantageStatus = complyAdvantage,
                DopaStatus = dopa,
                LedStatus = led,
                MatiStatus = mati,
                IsFatcaCompleted = isFatcaCompleted,
                SubmittedDateTime = submittedDateTime,
                LastUpdateBy = lastUpdatedBy,
                SortBy = order,
                SortColumn = sort
            }, cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("RiskUpdated")]
        [ProducesResponseType(typeof(GetRiskUpdatedApplicationsQueryResult), 200)]
        public async Task<IActionResult> GetRiskUpdatedReKycApplicationsAsync(
            [FromQuery] int page,
            [FromQuery] int pageSize,
            [FromQuery] string investorId,
            [FromQuery] string customerName,
            [FromQuery] string customerType,
            [FromQuery] string emailAddress,
            [FromQuery] string complyAdvantage,
            [FromQuery] int? previousRiskLevel,
            [FromQuery] int? currentRiskLevel,
            [FromQuery] string submittedDateTime,
            [FromQuery] string lastUpdatedBy,
            [FromQuery] string sort,
            [FromQuery] string order,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetRiskUpdatedApplicationsQuery
            {
                PageSize = pageSize,
                Page = page,
                InvestorId = investorId,
                CustomerName = customerName,
                CustomerType = customerType,
                EmailAddress = emailAddress,
                ComplyAdvantageStatus = complyAdvantage,
                PreviousRiskLevel = previousRiskLevel,
                CurrentRiskLevel = currentRiskLevel,
                SubmittedDateTime = submittedDateTime,
                LastUpdateBy = lastUpdatedBy,
                SortBy = order,
                SortColumn = sort
            }, cancellationToken);
            return Ok(result);
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("AllPending")]
        //[ProducesResponseType(typeof(GetReKycApplicationsQueryResult), 200)]
        public async Task<IActionResult> GetAllPendingReKycApplicationsAsync(
            [FromQuery] int page,
            [FromQuery] int pageSize,
            [FromQuery] string investorId,
            [FromQuery] string customerName,
            [FromQuery] string customerType,
            [FromQuery] string emailAddress,
            [FromQuery] string complyAdvantage,
            [FromQuery] string dopa,
            [FromQuery] string led,
            [FromQuery] string mati,
            [FromQuery] string state,
            [FromQuery] bool? isFatcaCompleted,
            [FromQuery] string submittedDateTime,
            [FromQuery] string lastUpdatedBy,
            [FromQuery] string sort,
            [FromQuery] string order,
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetReKycApplicationsQuery
            {
                PageSize = pageSize,
                Page = page,
                InvestorId = investorId,
                CustomerName = customerName,
                CustomerType = customerType,
                EmailAddress = emailAddress,
                ComplyAdvantageStatus = complyAdvantage,
                DopaStatus = dopa,
                LedStatus = led,
                MatiStatus = mati,
                State = state,
                IsFatcaCompleted = isFatcaCompleted,
                SubmittedDateTime = submittedDateTime,
                LastUpdateBy = lastUpdatedBy,
                SortBy = order,
                SortColumn = sort,
                CompleteState = true
            }, cancellationToken);
            return Ok(result);
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("RiskUpdated")]
        [ProducesResponseType(typeof(CreateRiskUpdateApprovesCommandResult), 200)]
        public async Task<IActionResult> CreateRiskUpdatedApprovesAsync([FromBody] CreateRiskUpdateApprovesCommand request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(request, cancellationToken);
            return Ok(result);
        }

        [HttpPost]
        [Route("Schedule")]
        [ProducesResponseType(typeof(CreateReKycApplicationCommandResult), 200)]
        public async Task<IActionResult> ScheduleReKycAsync([FromQuery] string datetime, [FromQuery] string id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new CreateReKycApplicationCommand
            {
                DateTime = datetime,
                OktaId = id
            }, cancellationToken);
            return Ok();
        }

        [HttpPost]
        [Route("KycCheckDuplicate")]
        [ProducesResponseType(typeof(CreateReKycApplicationCommandResult), 200)]
        public async Task<IActionResult> UpdateReKycDuplicateAsync([FromQuery] string id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new UpdateReKycDuplicateCommand
            {
                OktaId = id
            }, cancellationToken);
            return Ok();
        }

        [HttpPost]
        [Route("ScheduleSetVerificationLevel")]
        [ProducesResponseType(typeof(ResetVerificationLevelCommandResult), 200)]
        public async Task<IActionResult> ScheduleSetVerificationLevel([FromQuery] string datetime, [FromQuery] string id, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new ResetVerificationLevelCommand
            {
                DateTime = datetime,
                OktaId = id
            }, cancellationToken);
            return Ok();
        }

        [HttpPatch]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("")]
        [ProducesResponseType(typeof(UpdateReKycApplicationChangeRequestByIdCommandResult), 200)]
        public async Task<IActionResult> UpdatePendingReKycApplicationAsync([FromBody] UpdateReKycApplicationChangeRequestByIdCommand request, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(request, cancellationToken);
            return Ok();
        }
    }
}
