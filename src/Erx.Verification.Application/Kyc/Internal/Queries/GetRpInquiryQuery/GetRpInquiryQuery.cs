using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Kyc.Internal.Commands.UpdateRpRequestCommand;
using Erx.Verification.Application.Kyc.Internal.Commands.UpdateRpResponseCommand;
using MediatR;
using Serilog;
using System;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetRpInquiryQuery
{
    public class GetRpInquiryQuery : IRequest<object>
    {
        public string Body { get; set; }
        public string EndPoint { get; set; }
    }

    internal class GetRpInquiryQueryHandler : IRequestHandler<GetRpInquiryQuery, object>
    {
        private readonly IHttpClientFactory _httpClientfactory;
        private readonly IJsonSerializer _jsonSerializer;
        private readonly IMediator _imediator;
        private readonly ILogger _logger;

        public GetRpInquiryQueryHandler(IHttpClientFactory httpClientfactory,
                        IJsonSerializer jsonSerializer,
                        IMediator imediator,
                        ILogger logger)
        {
            _httpClientfactory = httpClientfactory;
            _jsonSerializer = jsonSerializer;
            _imediator = imediator;
            _logger = logger;
        }

        public async Task<object> Handle(GetRpInquiryQuery request, CancellationToken cancellationToken)
        {

            var result = new object();
            try
            {

                using var client = _httpClientfactory.CreateClient("NdidRP");

                _logger.Information("Sending request to {EndPoint} with body: {Body}", request.EndPoint, request.Body);

                await _imediator.Send(new UpdateRpRequestCommand
                {
                    Body = request.Body,
                    Endpoint = request.EndPoint
                }, cancellationToken);
                var httpContent = new StringContent(request.Body, Encoding.UTF8, "application/json");

                using var response = await client.PostAsync(request.EndPoint, httpContent, cancellationToken);

                var content = await response.Content.ReadAsStringAsync(cancellationToken);

                _logger.Information("Response content: {Content}", content);

                await _imediator.Send(new UpdateRpResponseCommand
                {
                    Body = content,
                    Endpoint = request.EndPoint
                }, cancellationToken);
                result = _jsonSerializer.Deserialize<object>(content);
                return result;
            }
            catch (Exception exception)
            {
                _logger?.Error("{GetRpInquiryQuery}", exception.Message);
                return (object)exception;
            }
        }
    }
}
