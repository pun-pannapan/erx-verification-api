using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetLivenessTestQuery
{
    public class GetLivenessTestQuery : KycApplicationRequest, IRequest<GetLivenessTestQueryResult>
    {
    }

    internal class GetLivenessTestQueryHandler : IRequestHandler<GetLivenessTestQuery, GetLivenessTestQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IBlobService _blobService;

        public GetLivenessTestQueryHandler(IVerificationRepository<KycApplication> repository, IBlobService blobService)
        {
            _repository = repository;
            _blobService = blobService;
        }

        public async Task<GetLivenessTestQueryResult> Handle(GetLivenessTestQuery request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId);
            var imageUrl = string.IsNullOrWhiteSpace(application?.SelfieReferenceId)
                ? null
                : _blobService.GetDocumentUri(application.SelfieReferenceId, 30).AbsoluteUri;
            var matiReference = application?.MatiVerification?.References?.FirstOrDefault(e => e.IsActive);
            return new GetLivenessTestQueryResult
            {
                ImageUrl = imageUrl,
                IsMatiSuccess = matiReference is not null && (matiReference.UploadedContents
                    ?.FirstOrDefault(e => e.FileType == FileType.SelfieVideo && e.IsSucceeded)?.IsSucceeded ?? false),
                NationalityId = application?.Nationality?.Id
            };
        }
    }
}
