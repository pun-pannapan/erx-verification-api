using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Exceptions;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.OcrThailandIdCardFrontCommand
{
    public class OcrThailandIdCardFrontCommand : UpdateKycApplicationRequest, IRequest<OcrThailandIdCardFrontCommandResult>
    {
        public IFormFile File { get; set; }
    }

    internal class OcrThailandIdCardFrontCommandHandler : IRequestHandler<OcrThailandIdCardFrontCommand, OcrThailandIdCardFrontCommandResult>
    {
        private readonly IBlobService _blobService;
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IOcrService _ocrService;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMasterDataRepository<TitleMasterData> _titleRepository;
        private readonly IValidator<OcrThailandIdCardFrontResult> _ocrValidator;
        private readonly IImageProcessor _imageProcessor;

        public OcrThailandIdCardFrontCommandHandler(
            IBlobService blobService,
            IVerificationRepository<KycApplication> repository,
            IOcrService ocrService,
            IDateTimeProvider dateTimeProvider,
            IMasterDataRepository<TitleMasterData> titleRepository,
            IValidator<OcrThailandIdCardFrontResult> ocrValidator,
            IImageProcessor imageProcessor
        )
        {
            _blobService = blobService;
            _repository = repository;
            _ocrService = ocrService;
            _dateTimeProvider = dateTimeProvider;
            _titleRepository = titleRepository;
            _ocrValidator = ocrValidator;
            _imageProcessor = imageProcessor;
        }

        public async Task<OcrThailandIdCardFrontCommandResult> Handle(OcrThailandIdCardFrontCommand request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);

            await using var stream = new MemoryStream();
            await request.File.OpenReadStream().CopyToAsync(stream, cancellationToken);

            var ocr = await _ocrService.ReadThailandIdCardFrontAsync(stream, request.InvestorGuid, request.InvestorId);

            byte[] bytes = default;
            if (ocr?.TextLocation?.ReligionTh is not null && ocr.TextLocation.ReligionTh.Any())
            {
                var minX = ocr.TextLocation.ReligionTh.Min(e => e[0]);
                var minY = ocr.TextLocation.ReligionTh.Min(e => e[1]);
                var maxX = ocr.TextLocation.ReligionTh.Max(e => e[0]);
                var maxY = ocr.TextLocation.ReligionTh.Max(e => e[1]);

                bytes = _imageProcessor.CensorImage(stream, new Point
                {
                    X = minX,
                    Y = minY
                }, maxX - minX, maxY - minY);
            }
            else
            {
                bytes = stream.ToArray();
            }

            var file = new UploadFileRequest
            {
                Content = bytes is null ? stream : new MemoryStream(bytes),
                ContentType = request.File.ContentType,
                Filename = request.File.FileName,
                InvestorId = request.InvestorId,
                MetaData = new Dictionary<string, string>
                {
                    { "docType", "Thailand National ID (Front)" }
                }
            };

            var result = await _blobService.UploadAsync(file);
            application!.NationalIdCard ??= new NationalIdCard();
            if (!string.IsNullOrWhiteSpace(application.NationalIdCard.FrontImageReferenceId))
            {
                await _blobService.DeleteAsync(application.NationalIdCard.FrontImageReferenceId, cancellationToken);
            }

            application.NationalIdCard.FrontImageReferenceId = $"{request.InvestorId}/{result.FileId}";
            application.NationalIdCard.OcrFront = ocr;
            application.LastUpdateDateTime = _dateTimeProvider.UtcNow;

            application.NationalIdCard.BackImageReferenceId = null;
            application.NationalIdCard.LaserId = null;
            await _repository.UpdateEntityAsync(application);

            if (ocr is null)
            {
                throw new GenericException("Invalid image");
            }
            var failures = await _ocrValidator.ValidateAsync(ocr, cancellationToken);

            if (failures.Errors.Any())
            {
                throw new ValidationException(failures.Errors);
            }

            return await GetResultAsync(ocr, application.NationalIdCard.FrontImageReferenceId, cancellationToken);
        }

        private async Task<OcrThailandIdCardFrontCommandResult> GetResultAsync(OcrThailandIdCardFrontResult ocr, string frontImageReferenceId, CancellationToken cancellationToken)
        {
            var title = string.IsNullOrWhiteSpace(ocr?.FirstNameEn)
                ? null
                : ocr.FirstNameEn[..ocr.FirstNameEn.IndexOf(" ", StringComparison.Ordinal)];
            var query = await _titleRepository.QueryDefinitionAsync(t => t.Where(f =>
                f.AbbreviationEnglish == title && f.Type == MasterDataType.Title), cancellationToken);
            var data = query.FirstOrDefault();
            var names = string.IsNullOrWhiteSpace(ocr?.NameTh) ? null : ocr.NameTh.Split(" ")[1..];
            return new OcrThailandIdCardFrontCommandResult
            {
                IdCardNumber = ocr?.IdNumber,
                ImageUrl = _blobService.GetDocumentUri($"{frontImageReferenceId}", 30).AbsoluteUri,
                DateOfBirth = _dateTimeProvider.TryParse(ocr?.DateOfBirthEn, out var d) ? d : null,
                DateOfExpiry = _dateTimeProvider.TryParse(ocr?.DateOfExpiryEn, out var e) ? e : null,
                FirstNameEnglish = data is null
                    ? ocr?.FirstNameEn
                    : ocr?.FirstNameEn?.Replace(data.AbbreviationEnglish, string.Empty).Trim(),
                LastNameEnglish = ocr?.LastNameEn,
                FirstNameThai = names?.FirstOrDefault(),
                LastNameThai = names is null ? null : string.Join(" ", names[1..]),
                TitleId = data?.Id
            };
        }
    }
}
