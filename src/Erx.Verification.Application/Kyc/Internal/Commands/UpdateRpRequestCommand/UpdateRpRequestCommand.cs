using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Verification.Rp;
using MediatR;
using System;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateRpRequestCommand
{
    public class UpdateRpRequestCommand : IRequest<object>
    {
        public string Body { get; set; }
        public string Endpoint { get; set; }
    }
    internal class UpdateRpRequestCommandHandler : IRequestHandler<UpdateRpRequestCommand, object>
    {
        private readonly IVerificationRepository<RpRequest> _rpRepository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public UpdateRpRequestCommandHandler(IVerificationRepository<RpRequest> rpRepository, IDateTimeProvider dateTimeProvider)
        {
            _rpRepository = rpRepository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<object> Handle(UpdateRpRequestCommand request, CancellationToken cancellationToken)
        {
            var rpRequest = new RpRequest();
            var requestJson = Regex.Replace(request.Body, @"\t|\n|\r", string.Empty);
            requestJson = Regex.Replace(requestJson, @"\\", string.Empty);
            rpRequest.Id = Guid.NewGuid().ToString("N");
            rpRequest.RequestJson = requestJson;
            rpRequest.Endpoint = request.Endpoint;
            rpRequest.CreateTime = _dateTimeProvider.ThaiTime;
            await _rpRepository.CreateEntityAsync(rpRequest);

            return request.Body;
        }
    }
}
