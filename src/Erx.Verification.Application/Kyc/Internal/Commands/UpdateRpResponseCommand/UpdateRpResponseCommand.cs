using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Verification.Rp;
using MediatR;
using System;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateRpResponseCommand
{
    public class UpdateRpResponseCommand : IRequest<object>
    {
        public string Body { get; set; }
        public string Endpoint { get; set; }
    }

    internal class UpdateRpRequestCommandHandler : IRequestHandler<UpdateRpResponseCommand, object>
    {
        private readonly IVerificationRepository<RpResponse> _rpRepository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public UpdateRpRequestCommandHandler(IVerificationRepository<RpResponse> rpRepository, IDateTimeProvider dateTimeProvider)
        {
            _rpRepository = rpRepository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<object> Handle(UpdateRpResponseCommand request, CancellationToken cancellationToken)
        {
            var rpResponse = new RpResponse();
            var responseJson = string.Empty;
            if (!string.IsNullOrWhiteSpace(request.Body))
            {
                responseJson = request.Body;
                responseJson = Regex.Replace(request.Body, @"\t|\n|\r", string.Empty);
                responseJson = Regex.Replace(responseJson, @"\\", string.Empty);
            }
            rpResponse.Id = Guid.NewGuid().ToString("N");
            rpResponse.ResponseJson = responseJson;
            rpResponse.Endpoint = request.Endpoint;
            rpResponse.CreateTime = _dateTimeProvider.ThaiTime;
            await _rpRepository.CreateEntityAsync(rpResponse);
            return request.Body;
        }
    }
}
