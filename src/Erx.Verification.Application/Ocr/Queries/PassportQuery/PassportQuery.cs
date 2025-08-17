using Erx.Verification.Application.Interfaces;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Ocr.Queries.PassportQuery
{
    public class PassportQuery : IRequest<object>
    {
        public object Request { get; set; }
    }

    public class PassportQueryHandler : IRequestHandler<PassportQuery, object>
    {
        private readonly IOcrService _ocrService;

        public PassportQueryHandler(IOcrService ocrService)
        {
            _ocrService = ocrService;
        }

        public async Task<object> Handle(PassportQuery request, CancellationToken cancellationToken)
        {
            var result = await _ocrService.ReadPassportAsync(request.Request);
            return result;
        }
    }
}
