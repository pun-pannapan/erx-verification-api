using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetNationalIdCardBackQuery
{
    public class GetNationalIdCardBackQuery : KycApplicationRequest, IRequest<GetNationalIdCardBackQueryResult>
    {
    }

    internal class GetNationalIdCardBackQueryHandler : IRequestHandler<GetNationalIdCardBackQuery, GetNationalIdCardBackQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IBlobService _blobService;

        public GetNationalIdCardBackQueryHandler(IVerificationRepository<KycApplication> repository, IBlobService blobService)
        {
            _repository = repository;
            _blobService = blobService;
        }

        public async Task<GetNationalIdCardBackQueryResult> Handle(GetNationalIdCardBackQuery request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId);
            var imageUrl = _blobService.GetDocumentUri(application.NationalIdCard?.BackImageReferenceId, 30)?.AbsoluteUri;
            var ocr = application.NationalIdCard?.OcrBack;
            var matiReference = application.MatiVerification?.References?.FirstOrDefault(e => e.IsActive);
            var isMatiSuccess = matiReference is not null && (matiReference.UploadedContents?.OrderByDescending(f => f.UploadedDateTime).FirstOrDefault(e => e.FileType == FileType.NationalIdBack && e.IsSucceeded)?.IsSucceeded ?? false);
            if (string.IsNullOrWhiteSpace(application.NationalIdCard?.LaserId) && ocr is not null && isMatiSuccess)
            {
                return new GetNationalIdCardBackQueryResult
                {
                    ImageUrl = imageUrl,
                    LaserId = ocr.LaserNumber,
                    IsMatiSuccess = isMatiSuccess,
                    IsOcrSuccess = ocr is not null
                };
            }

            return application.NationalIdCard?.LaserId is null
            ? new GetNationalIdCardBackQueryResult()
            : new GetNationalIdCardBackQueryResult
            {
                ImageUrl = imageUrl,
                LaserId = application.NationalIdCard.LaserId,
                IsMatiSuccess = isMatiSuccess,
                IsOcrSuccess = ocr is not null
            };
        }
    }
}
