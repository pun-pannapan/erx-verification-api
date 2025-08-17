using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.DataTransferObjects;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Investors.Queries.GetDopaInfoQuery
{
    public class GetDopaInfoQuery : IRequest<GetDopaInfoQueryResult>
    {
        public string ThailandIdCardNumber { get; set; }
        public string LaserId { get; set; }
        public string DateOfBirth { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
    }

    internal class GetDopaInfoQueryHandler : IRequestHandler<GetDopaInfoQuery, GetDopaInfoQueryResult>
    {
        private readonly IExternalVerificationService _service;
        private readonly IDateTimeProvider _dateTimeProvider;

        public GetDopaInfoQueryHandler(IExternalVerificationService service, IDateTimeProvider dateTimeProvider)
        {
            _service = service;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<GetDopaInfoQueryResult> Handle(GetDopaInfoQuery request, CancellationToken cancellationToken)
        {
            var model = new ExternalVerificationRequest
            {
                NationalIdCardNumber = request.ThailandIdCardNumber.Replace(" ", string.Empty),
                LaserId = request.LaserId.Replace(" ", string.Empty).Replace("-", string.Empty),
                DateOfBirth = _dateTimeProvider.Parse(request.DateOfBirth),
                FirstName = request.FirstName,
                MiddleName = request.MiddleName,
                LastName = request.LastName
            };

            var result = await _service.DopaAsync(model);

            return new GetDopaInfoQueryResult
            {
                Status = result.Description
            };
        }
    }
}
