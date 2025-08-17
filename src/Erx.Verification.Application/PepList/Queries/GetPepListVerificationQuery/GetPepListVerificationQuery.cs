using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Exchange;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Pep = Erx.Verification.Domain.Models.Verification.PepList.PepList;

namespace Erx.Verification.Application.PepList.Queries.GetPepListVerifyByNameQuery
{
    public class GetPepListVerificationQuery : IRequest<GetPepListVerificationQueryResult>
    {
        public string Name { get; set; }
    }

    internal class GetVerificationDocumentsQueryHandler : IRequestHandler<GetPepListVerificationQuery, GetPepListVerificationQueryResult>
    {
        private readonly IVerificationRepository<Pep> _pepRepository;
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IJsonSerializer _jsonSerializer;
        private readonly IBlobService _blobService;

        public GetVerificationDocumentsQueryHandler(
            IVerificationRepository<Pep> pepRepository,
            IExchangeRepository<Investor> investorRepository,
            IJsonSerializer jsonSerializer,
            IBlobService blobService)
        {
            _pepRepository = pepRepository;
            _investorRepository = investorRepository;
            _jsonSerializer = jsonSerializer;
            _blobService = blobService;
        }

        public async Task<GetPepListVerificationQueryResult> Handle(GetPepListVerificationQuery request, CancellationToken cancellationToken)
        {
            var checkPepList = await _pepRepository.QueryDefinitionAsync(e => e.Where(i =>
                                        i.Key == request.Name.Replace(" ", string.Empty)),
                                        cancellationToken);

            if (checkPepList.Any())
            {
                return new GetPepListVerificationQueryResult
                {
                    Name = request.Name,
                    Description = checkPepList.OrderBy(p => p.Id).Select(p => p.Description).FirstOrDefault(),
                    IsValid = false
                };
            }

            return new GetPepListVerificationQueryResult
            {
                Name = request.Name,
                IsValid = true
            };
        }

        private string GetImageUrl(string investorId, string fileId)
        {
            var url = _blobService.GetDocumentUri($"{investorId}/{fileId}");
            return url.AbsoluteUri;
        }
    }
}
