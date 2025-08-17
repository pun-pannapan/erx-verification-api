using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetPassportQuery
{
    public class GetPassportQuery : KycApplicationRequest, IRequest<GetPassportQueryResult>
    {
    }

    internal class GetPassportQueryHandler : IRequestHandler<GetPassportQuery, GetPassportQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IBlobService _blobService;
        private readonly IDateTimeProvider _dateTimeProvider;

        public GetPassportQueryHandler(
            IVerificationRepository<KycApplication> repository,
            IBlobService blobService,
            IDateTimeProvider dateTimeProvider)
        {
            _repository = repository;
            _blobService = blobService;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<GetPassportQueryResult> Handle(GetPassportQuery request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId);

            var result = application.IsRenewKyc
                ? RenewKyc(application)
                : Kyc(application);
            return result;
        }

        private GetPassportQueryResult RenewKyc(KycApplication application)
        {
            var ocr = application.Passport?.Ocr;
            var matiReference = application.MatiVerification?.References?.FirstOrDefault(r => r.IsActive);

            switch (ocr)
            {
                case null:
                    return new GetPassportQueryResult
                    {
                        FirstName = application.FirstNameEnglish,
                        MiddleName = application.MiddleNameEnglish,
                        LastName = application.LastNameEnglish,
                        DateOfBirth = application.DateOfBirth,
                        TitleId = application.Title?.Id,
                        ThaiTaxId = application.Passport?.ThaiTaxId,
                        IsMatiSuccess = matiReference is not null && (matiReference.UploadedContents
                            ?.OrderByDescending(f => f.UploadedDateTime)
                            .FirstOrDefault(f => f.FileType == FileType.Passport && f.IsSucceeded)?.IsSucceeded ?? false),
                        IsOcrSuccess = false
                    };
                default:
                    var imageUrl = application.Passport?.ImageReferenceId is null
                        ? null
                        : _blobService.GetDocumentUri(application.Passport.ImageReferenceId, 30).AbsoluteUri;
                    return new GetPassportQueryResult
                    {
                        DateOfExpiry = application.Passport?.ExpiryDate ?? (_dateTimeProvider.TryParse(ocr.DateOfExpiry, out var e) ? e : null),
                        TitleId = application.Title?.Id,
                        TitleDescription = application.Title?.Description,
                        ThaiTaxId = application.Passport?.ThaiTaxId,
                        PassportNumber = ocr.PassportNumber,
                        FirstName = application.FirstNameEnglish,
                        MiddleName = application.MiddleNameEnglish,
                        LastName = application.LastNameEnglish,
                        DateOfBirth = _dateTimeProvider.TryParse(ocr.DateOfBirth, out var d) ? d : null,
                        ImageUrl = imageUrl,
                        IsMatiSuccess = matiReference is not null && (matiReference.UploadedContents
                            ?.OrderByDescending(f => f.UploadedDateTime)
                            .FirstOrDefault(f => f.FileType == FileType.Passport && f.IsSucceeded)?.IsSucceeded ?? false),
                        IsOcrSuccess = true
                    };
            }
        }

        private GetPassportQueryResult Kyc(KycApplication application)
        {
            var imageUrl = application.Passport?.ImageReferenceId is null
                   ? null
                   : _blobService.GetDocumentUri(application.Passport.ImageReferenceId, 30).AbsoluteUri;
            var matiReference = application.MatiVerification?.References?.FirstOrDefault(e => e.IsActive);
            var isMatiSuccess = matiReference is not null && (matiReference.UploadedContents
                            ?.OrderByDescending(f => f.UploadedDateTime)
                            .FirstOrDefault(f => f.FileType == FileType.Passport && f.IsSucceeded)?.IsSucceeded ?? false);
            var ocr = application.Passport?.Ocr;
            var isOcrSuccess = ocr is not null;
            var imageReferenceId = application.Passport?.ImageReferenceId;

            switch (isMatiSuccess)
            {
                case true when ocr is not null && application.Passport?.PassportNumber is not null:
                    return new GetPassportQueryResult
                    {
                        PassportNumber = ocr.PassportNumber,
                        FirstName = ocr.GivenName,
                        LastName = ocr.Surname,
                        DateOfBirth = _dateTimeProvider.TryParse(ocr.DateOfBirth, out var d) ? d : null,
                        DateOfExpiry = _dateTimeProvider.TryParse(ocr.DateOfExpiry, out var e) ? e : null,
                        ImageUrl = string.IsNullOrWhiteSpace(imageReferenceId)
                            ? default
                            : _blobService.GetDocumentUri($"{imageReferenceId}", 30).AbsoluteUri,
                        TitleId = application.Passport?.Title?.Id,
                        IsMatiSuccess = isMatiSuccess,
                        IsOcrSuccess = isOcrSuccess
                    };
                case true:
                    return new GetPassportQueryResult();
                default:
                    return new GetPassportQueryResult
                    {
                        DateOfBirth = application.Passport?.DateOfBirth,
                        PassportNumber = application.Passport?.PassportNumber,
                        DateOfExpiry = application.Passport?.ExpiryDate,
                        LastName = application.Passport?.LastName,
                        ImageUrl = imageUrl,
                        FirstName = application.Passport?.FirstName,
                        MiddleName = application.Passport?.MiddleName,
                        ThaiTaxId = application.Passport?.ThaiTaxId,
                        TitleId = application.Passport?.Title?.Id,
                        TitleDescription = application.Passport?.Title?.Description,
                        IsMatiSuccess = isMatiSuccess,
                        IsOcrSuccess = isOcrSuccess
                    };
            }
        }
    }
}
