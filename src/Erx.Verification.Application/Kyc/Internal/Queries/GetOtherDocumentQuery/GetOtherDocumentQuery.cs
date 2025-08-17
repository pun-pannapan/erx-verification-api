using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Verification;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetOtherDocumentQuery
{
    public class GetOtherDocumentQuery : OktaHttpContextRequest, IRequest<GetOtherDocumentQueryResult>
    {
        public string ApplicationId { get; set; }
    }

    internal class GetOtherDocumentQueryHandler : IRequestHandler<GetOtherDocumentQuery, GetOtherDocumentQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IJsonSerializer _jsonSerializer;
        private readonly IBlobService _blobService;

        public GetOtherDocumentQueryHandler(
             IVerificationRepository<KycApplication> repository,
             IJsonSerializer jsonSerializer,
            IBlobService blobService
        )
        {
            _repository = repository;
            _jsonSerializer = jsonSerializer;
            _blobService = blobService;
        }

        public async Task<GetOtherDocumentQueryResult> Handle(GetOtherDocumentQuery request, CancellationToken cancellationToken)
        {
            var kycApplication = await _repository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);
            if (kycApplication == null || kycApplication?.NewForeignerRegister == null) return default;
            var result = new GetOtherDocumentQueryResult()
            {
                Documents = new List<PassportDocument>()
            };
            foreach (var item in kycApplication.NewForeignerRegister.Documents)
            {
                Document document = _jsonSerializer.Deserialize<Document>(item.ToString());
                if (document.Type != Domain.Enums.VerificationDocumentType.PassportNfc)
                {
                    result.Documents.Add(new PassportDocument()
                    {
                        Document = _jsonSerializer.Deserialize<object>(item.ToString()),
                        ImageUrl = _blobService.GetDocumentUri(document.FileUrl).AbsoluteUri
                    });
                }
            }
            if (result.Documents.Count > 0)
            {
                result.Status = kycApplication.NewForeignerRegister.Status;
                return result;
            }
            return default;

        }
    }
}
