using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetFatcaQuery
{
    public class GetFatcaQuery : KycApplicationRequest, IRequest<GetFatcaQueryResult>
    {
    }

    internal class GetFatcaQueryHandler : IRequestHandler<GetFatcaQuery, GetFatcaQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IBlobService _blobService;

        public GetFatcaQueryHandler(IVerificationRepository<KycApplication> repository, IBlobService blobService)
        {
            _repository = repository;
            _blobService = blobService;
        }

        public async Task<GetFatcaQueryResult> Handle(GetFatcaQuery request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId);
            if (application.Fatca is null) return new GetFatcaQueryResult();
            var fatca = application.Fatca;
            var result = new GetFatcaQueryResult
            {
                IsPermanentResident = fatca.IsPermanentResident,
                IsSurrenderedCitizenship = fatca.IsSurrenderedCitizenship,
                IsUsCitizen = fatca.IsUsCitizen,
                IsUsTaxPayer = fatca.IsUsTaxPayer,
                SurrenderCitizenshipUrl = _blobService.GetDocumentUri(fatca.SurrenderCitizenshipReferenceId, 30)?.AbsoluteUri,
                W8BenUrl = _blobService.GetDocumentUri(fatca.W8BenReferenceId, 30)?.AbsoluteUri,
                W9Url = _blobService.GetDocumentUri(fatca.W9ReferenceId, 30)?.AbsoluteUri
            };
            return result;
        }
    }
}
