using Erx.Verification.Application.Verifications.Commands.CreateNfcVerificationCommand;
using Erx.Verification.Application.Verifications.Commands.CreateTokenCommand;
using Erx.Verification.Application.Verifications.Commands.ManualVerificationCommand;
using Erx.Verification.Application.Verifications.Commands.OtherVerificationDocumentCommand;
using Erx.Verification.Application.Verifications.Commands.ThaiOtherVerificationDocumentCommand;
using Erx.Verification.Application.Verifications.Commands.UpdateDocumentStatusCommand;
using Erx.Verification.Application.Verifications.Queries.GetVerificationDocumentsQuery;
using Erx.Verification.Domain.Enums;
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
    public class VerificationsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public VerificationsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Route("token")]
        [Authorize]
        public async Task<IActionResult> TokenAsync(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new CreateTokenCommand(), cancellationToken);
            return Ok(result);
        }

        [HttpPost]
        [Route("nfc-passport")]
        [Authorize]
        public async Task<IActionResult> NfcPassportAsync([FromForm] CreateNfcVerificationCommand request, CancellationToken token)
        {
            await _mediator.Send(request, token);
            return Ok();
        }

        [HttpPost]
        [Authorize]
        [Route("other-document/foreign")]
        public async Task<IActionResult> OtherDocumentAsync([FromForm] OtherVerificationDocumentCommand request, CancellationToken token)
        {
            await _mediator.Send(request, token);
            return Ok();
        }

        [HttpPost]
        [Authorize]
        [Route("other-document/thai")]
        public async Task<IActionResult> ThaiOtherDocumentAsync([FromForm] ThaiOtherVerificationDocumentCommand request, CancellationToken token)
        {
            await _mediator.Send(request, token);
            return Ok();
        }

        [HttpPost]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("manual")]
        public async Task<IActionResult> ManualVerificationAsync([FromForm] ManualVerificationCommand request, CancellationToken token)
        {
            var result = await _mediator.Send(request, token);
            return Ok(result);
        }

        [HttpPatch]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("{id}/approve")]
        public async Task<IActionResult> ApproveDocumentAsync([FromRoute] string id, [FromBody] UpdateDocumentStatusCommand request, CancellationToken token)
        {
            request.DocumentId = id;
            request.Status = VerificationStatus.Approved;
            await _mediator.Send(request, token);
            return Ok();
        }

        [HttpPatch]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("{id}/reject")]
        public async Task<IActionResult> RejectDocumentAsync([FromRoute] string id, [FromBody] UpdateDocumentStatusCommand request, CancellationToken token)
        {
            request.DocumentId = id;
            request.Status = VerificationStatus.Rejected;
            await _mediator.Send(request, token);
            return Ok();
        }

        [HttpGet]
        [Authorize(AuthenticationSchemes = "OC")]
        [Route("{id}/documents/{investorId}")]
        public async Task<IActionResult> GetDocumentsAsync([FromRoute] string id, [FromRoute] string investorId, CancellationToken token)
        {
            var result = await _mediator.Send(new GetVerificationDocumentsQuery
            {
                Id = id,
                InvestorId = investorId
            }, token);
            return Ok(result);
        }
    }
}
