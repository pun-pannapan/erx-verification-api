using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Webhook.Commands.MatiCommand;
using Erx.Verification.Application.Webhook.Commands.RelayMatiCommand;
using Erx.Verification.Application.Webhook.Commands.RPRequestCommand;
using Erx.Verification.Domain.Cosnstant;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Api.Controllers.Version1_1
{
    [ApiController]
    [Route("v/{version:apiVersion}/[controller]")]
    [ApiVersion("1.1")]
    public class WebhookController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IJsonSerializer _jsonSerializer;

        public WebhookController(IMediator mediator, IJsonSerializer jsonSerializer)
        {
            _mediator = mediator;
            _jsonSerializer = jsonSerializer;
        }

        [HttpPost]
        [Route("Mati")]
        public async Task<IActionResult> MatiWebhookAsync([FromBody] object obj, CancellationToken cancellationToken)
        {
            var body = _jsonSerializer.Serialize(obj);

            var result = await _mediator.Send(new MatiCommand
            {
                Body = body
            }, cancellationToken);

            if (result.IsUpdated)
            {
                return Ok();
            }

            await _mediator.Send(new RelayMatiCommand
            {
                Body = body
            }, cancellationToken);

            return Ok();
        }


        [HttpPost]
        [Route("rp_request")]
        public async Task<IActionResult> RPRequestWebhookAsync([FromBody] object obj, CancellationToken cancellationToken)
        {
            var body = _jsonSerializer.Serialize(obj);

            var result = await _mediator.Send(new RpRequestCommand
            {
                Body = body,
                EndPoint = "rp_request"
            }, cancellationToken);

            return RPReturnRequest(result);
        }

        [HttpPost]
        [Route("close_rp_request")]
        public async Task<IActionResult> CloseRPRequestWebhookAsync([FromBody] object obj, CancellationToken cancellationToken)
        {
            var body = _jsonSerializer.Serialize(obj);

            var result = await _mediator.Send(new RpRequestCommand
            {
                Body = body,
                EndPoint = "close_rp_request"
            }, cancellationToken);

            return RPReturnRequest(result);
        }


        [HttpPost]
        [Route("rp_error")]
        public async Task<IActionResult> RPErrorWebhookAsync([FromBody] object obj, CancellationToken cancellationToken)
        {
            var body = _jsonSerializer.Serialize(obj);

            var result = await _mediator.Send(new RpRequestCommand
            {
                Body = body,
                EndPoint = "rp_error"
            }, cancellationToken);

            return RPReturnRequest(result);
        }

        private IActionResult RPReturnRequest(RpRequestCommandResult result)
        {
            try
            {
                var statusCode = result.Header.StatusCode;
                if (statusCode == RpStatusCode.Success)
                {
                    return Ok(result);
                }
                else if (statusCode == RpStatusCode.BadRequest || string.IsNullOrWhiteSpace(statusCode))
                {
                    return StatusCode(400, result);
                }
                else if (statusCode == RpStatusCode.ServerError)
                {
                    return StatusCode(500, result);
                }
            }
            catch
            {
                return StatusCode(500, result);
            }
            return Ok(result);
        }
    }
}
