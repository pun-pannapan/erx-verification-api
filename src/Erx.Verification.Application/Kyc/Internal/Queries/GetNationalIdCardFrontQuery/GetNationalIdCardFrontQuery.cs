using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Queries.GetNationalIdCardFrontQuery
{
    public class GetNationalIdCardFrontQuery : KycApplicationRequest, IRequest<GetNationalIdCardFrontQueryResult>
    {
    }

    internal class GetNationalIdCardFrontQueryHandler : IRequestHandler<GetNationalIdCardFrontQuery, GetNationalIdCardFrontQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IBlobService _blobService;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMasterDataRepository<TitleMasterData> _titleRepository;

        public GetNationalIdCardFrontQueryHandler(
            IVerificationRepository<KycApplication> repository,
            IBlobService blobService,
            IDateTimeProvider dateTimeProvider,
            IMasterDataRepository<TitleMasterData> titleRepository)
        {
            _repository = repository;
            _blobService = blobService;
            _dateTimeProvider = dateTimeProvider;
            _titleRepository = titleRepository;
        }

        public async Task<GetNationalIdCardFrontQueryResult> Handle(GetNationalIdCardFrontQuery request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId);
            var result = application.IsRenewKyc
                ? RenewKyc(application, cancellationToken)
                : await KycAsync(application, cancellationToken);
            return result;
        }

        private async Task<GetNationalIdCardFrontQueryResult> KycAsync(KycApplication application, CancellationToken cancellationToken)
        {
            var imageUrl = application.NationalIdCard?.FrontImageReferenceId is null
                ? null
                : _blobService.GetDocumentUri(application.NationalIdCard?.FrontImageReferenceId, 30).AbsoluteUri;
            var ocr = application.NationalIdCard?.OcrFront;
            var matiReference = application.MatiVerification?.References?.FirstOrDefault(e => e.IsActive);
            var isMatiSuccess = matiReference is not null && (matiReference.UploadedContents
                            ?.FirstOrDefault(e => e.FileType == FileType.NationalIdFront && e.IsSucceeded)
                            ?.IsSucceeded ?? false);

            var title = string.IsNullOrWhiteSpace(ocr?.FirstNameEn)
                ? null
                : ocr.FirstNameEn[..ocr.FirstNameEn.IndexOf(" ", StringComparison.Ordinal)];
            var query = await _titleRepository.QueryDefinitionAsync(t => t.Where(f =>
                f.AbbreviationEnglish == title && f.Type == MasterDataType.Title), cancellationToken);
            var data = query.FirstOrDefault();
            var names = string.IsNullOrWhiteSpace(ocr?.NameTh) ? null : ocr.NameTh.Split(" ")[1..];

            return new GetNationalIdCardFrontQueryResult
            {
                IsMatiSuccess = isMatiSuccess,
                IsOcrSuccess = ocr is not null,
                DateOfBirth = application.NationalIdCard?.DateOfBirth ?? (_dateTimeProvider.TryParse(ocr?.DateOfBirthEn, out var d) ? d : default),
                DateOfExpiry = application.NationalIdCard?.ExpiryDate ?? (_dateTimeProvider.TryParse(ocr?.DateOfExpiryEn, out var e) ? e : default),
                ImageUrl = imageUrl,
                IdCardNumber = application.NationalIdCard?.IdCardNumber ?? ocr?.IdNumber,
                FirstNameEnglish = application.NationalIdCard?.FirstNameEnglish ?? (data is null
                    ? ocr?.FirstNameEn
                    : ocr?.FirstNameEn?.Replace(data.AbbreviationEnglish, string.Empty).Trim()),
                LastNameEnglish = application.NationalIdCard?.LastNameEnglish ?? ocr?.LastNameEn,
                TitleId = !string.IsNullOrWhiteSpace(ocr?.FirstNameEn) && data is not null ? data?.Id : application.Title?.Id,
                FirstNameThai = application.NationalIdCard?.FirstNameThai ?? names?.FirstOrDefault(),
                LastNameThai = application.NationalIdCard?.LastNameThai ?? (names is null ? null : string.Join(" ", names[1..])),
                MiddleNameEnglish = application.NationalIdCard?.MiddleNameEnglish,
                MiddleNameThai = application.NationalIdCard?.MiddleNameThai,
                TitleDescription = application.NationalIdCard?.Title?.Description
            };
        }

        private GetNationalIdCardFrontQueryResult RenewKyc(KycApplication application, CancellationToken cancellationToken)
        {
            var ocr = application.NationalIdCard?.OcrFront;
            var matiReference = application.MatiVerification?.References?.FirstOrDefault(r => r.IsActive);

            switch (ocr)
            {
                case null:
                    return new GetNationalIdCardFrontQueryResult
                    {
                        DateOfBirth = application.DateOfBirth,
                        FirstNameEnglish = application.FirstNameEnglish,
                        LastNameEnglish = application.LastNameEnglish,
                        FirstNameThai = application.FirstNameThai,
                        LastNameThai = application.LastNameThai,
                        MiddleNameEnglish = application.MiddleNameEnglish,
                        MiddleNameThai = application.MiddleNameThai,
                        TitleId = application.Title?.Id,
                        TitleDescription = application.Title?.Description,
                        IsMatiSuccess = matiReference is not null && (matiReference.UploadedContents
                            ?.OrderByDescending(f => f.UploadedDateTime)
                            .FirstOrDefault(f => f.FileType == FileType.NationalIdFront)?.IsSucceeded ?? false),
                        IsOcrSuccess = false
                    };
                default:
                    var imageUrl = application.NationalIdCard?.FrontImageReferenceId is null
                        ? null
                        : _blobService.GetDocumentUri(application.NationalIdCard?.FrontImageReferenceId, 30).AbsoluteUri;
                    return new GetNationalIdCardFrontQueryResult
                    {
                        DateOfExpiry = application.NationalIdCard?.ExpiryDate ?? (_dateTimeProvider.TryParse(ocr.DateOfExpiryEn, out var e) ? e : null),
                        IdCardNumber = ocr?.IdNumber,
                        ImageUrl = imageUrl,
                        DateOfBirth = application.DateOfBirth,
                        FirstNameEnglish = application.FirstNameEnglish,
                        LastNameEnglish = application.LastNameEnglish,
                        FirstNameThai = application.FirstNameThai,
                        LastNameThai = application.LastNameThai,
                        MiddleNameEnglish = application.MiddleNameEnglish,
                        MiddleNameThai = application.MiddleNameThai,
                        TitleId = application.Title?.Id,
                        TitleDescription = application.Title?.Description,
                        IsMatiSuccess = matiReference is not null && (matiReference.UploadedContents
                            ?.OrderByDescending(f => f.UploadedDateTime)
                            .FirstOrDefault(f => f.FileType == FileType.NationalIdFront)?.IsSucceeded ?? false),
                        IsOcrSuccess = ocr is not null
                    };
            }
        }
    }
}
