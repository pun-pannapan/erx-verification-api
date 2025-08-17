using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Domain.Exceptions;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.OcrThailandIdCardBackCommand
{
    public class OcrThailandIdCardBackCommand : UpdateKycApplicationRequest, IRequest<OcrThailandIdCardBackCommandResult>
    {
        public IFormFile File { get; set; }
    }

    internal class OcrThailandIdCardBackCommandHandler : IRequestHandler<OcrThailandIdCardBackCommand, OcrThailandIdCardBackCommandResult>
    {
        private readonly IBlobService _blobService;
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IOcrService _ocrService;
        private readonly IDateTimeProvider _dateTimeProvider;

        public OcrThailandIdCardBackCommandHandler(
            IBlobService blobService,
            IVerificationRepository<KycApplication> repository,
            IOcrService ocrService,
            IDateTimeProvider dateTimeProvider)
        {
            _blobService = blobService;
            _repository = repository;
            _ocrService = ocrService;
            _dateTimeProvider = dateTimeProvider;
        }
        public async Task<OcrThailandIdCardBackCommandResult> Handle(OcrThailandIdCardBackCommand request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);

            await using var stream = new MemoryStream();
            await request.File.OpenReadStream().CopyToAsync(stream, cancellationToken);
            var ocr = await _ocrService.ReadThailandIdCardBackAsync(stream);
            if (ocr is null || string.IsNullOrWhiteSpace(ocr.LaserNumber))
            {
                throw new GenericException("Cannot read laser ID");
            }
            var file = new UploadFileRequest
            {
                Content = stream,
                ContentType = request.File.ContentType,
                Filename = request.File.FileName,
                InvestorId = request.InvestorId,
                MetaData = new Dictionary<string, string>
                {
                    { "docType", "Thailand National ID (Back)" }
                }
            };
            var result = await _blobService.UploadAsync(file);
            application.NationalIdCard ??= new NationalIdCard();
            if (!string.IsNullOrWhiteSpace(application.NationalIdCard.BackImageReferenceId))
            {
                await _blobService.DeleteAsync(application.NationalIdCard.BackImageReferenceId, cancellationToken);
            }

            application.NationalIdCard.BackImageReferenceId = $"{request.InvestorId}/{result.FileId}";
            application.NationalIdCard.OcrBack = ocr;
            application.LastUpdateDateTime = _dateTimeProvider.UtcNow;
            await _repository.UpdateEntityAsync(application);

            return GetResult(application.NationalIdCard?.OcrBack, application.NationalIdCard?.BackImageReferenceId);
        }

        private OcrThailandIdCardBackCommandResult GetResult(OcrThailandIdCardBackResult ocr, string imageReferenceId)
        {
            if (ocr is null) return default;
            return new OcrThailandIdCardBackCommandResult
            {
                LaserId = ocr.LaserNumber,
                ImageUrl = _blobService.GetDocumentUri($"{imageReferenceId}", 30).AbsoluteUri
            };
        }
    }
}
