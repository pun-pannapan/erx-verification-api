using Erx.Verification.Api.Authentications;
using Erx.Verification.Application.Kyc.External.Commands.CompleteKycCommand;
using Erx.Verification.Application.Kyc.External.Commands.KycIntegrationCommand;
using Erx.Verification.Application.Kyc.External.Commands.UploadDocumentCommand;
using Erx.Verification.Domain.DataTransferObjects;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Api.Controllers.Version1_0
{
    [ApiController]
    [Route("v/{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    public class KycController : ControllerBase
    {
        private readonly IMediator _mediator;

        public KycController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [ProducesResponseType(typeof(KycIntegrationCommandResult), (int)HttpStatusCode.Created)]
        [ProducesResponseType(typeof(ErrorResponse), (int)HttpStatusCode.BadRequest)]
        [Authorize(AuthenticationSchemes = ApiKeyAuthenticationDefaults.SchemaName, Policy = ApiKeyAuthenticationDefaults.IntegrationPolicy)]
        public async Task<IActionResult> KycIntegrationAsync([FromBody] KycIntegrationCommand request, CancellationToken token)
        {
            var result = await _mediator.Send(request, token);
            return Ok(result);
        }

        [HttpPost]
        [Route("{referenceId}/Upload")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ErrorResponse), (int)HttpStatusCode.BadRequest)]
        [Authorize(AuthenticationSchemes = ApiKeyAuthenticationDefaults.SchemaName, Policy = ApiKeyAuthenticationDefaults.IntegrationPolicy)]
        public async Task<IActionResult> UploadDocumentsAsync([FromRoute] string referenceId, [FromForm] FileUpload request, CancellationToken token)
        {
            await _mediator.Send(new UploadDocumentCommand
            {
                File = request.File,
                Type = request.Type,
                ReferenceId = referenceId
            }, token);

            return Ok();
        }

        [HttpPost]
        [Route("{referenceId}/Completed")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ErrorResponse), (int)HttpStatusCode.BadRequest)]
        [Authorize(AuthenticationSchemes = ApiKeyAuthenticationDefaults.SchemaName, Policy = ApiKeyAuthenticationDefaults.IntegrationPolicy)]
        public async Task<IActionResult> CompletedAsync([FromRoute] string referenceId, [FromBody] KycCompletedRequest request, CancellationToken token)
        {
            await _mediator.Send(new CompleteKycCommand
            {
                ReferenceId = referenceId,
                WebHookUrl = request.WebHookUrl
            }, token);

            return Ok();
        }

        [HttpGet]
        [Route("{referenceId}/Status")]
        [ProducesResponseType(typeof(KycIntegrationCommandResult), (int)HttpStatusCode.Created)]
        [ProducesResponseType(typeof(ErrorResponse), (int)HttpStatusCode.BadRequest)]
        [Authorize(AuthenticationSchemes = ApiKeyAuthenticationDefaults.SchemaName, Policy = ApiKeyAuthenticationDefaults.IntegrationPolicy)]
        public async Task<IActionResult> IntegrationStatusAsync([FromRoute] string referenceId, CancellationToken token)
        {
            return Ok();
        }
    }
}
