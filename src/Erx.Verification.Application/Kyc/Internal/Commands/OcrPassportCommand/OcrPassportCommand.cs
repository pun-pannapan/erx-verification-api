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

namespace Erx.Verification.Application.Kyc.Internal.Commands.OcrPassportCommand
{
    public class OcrPassportCommand : UpdateKycApplicationRequest, IRequest<OcrPassportCommandResult>
    {
        public IFormFile File { get; set; }
    }

    internal class OcrPassportCommandHandler : IRequestHandler<OcrPassportCommand, OcrPassportCommandResult>
    {
        private readonly IBlobService _blobService;
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IOcrService _ocrService;
        private readonly IDateTimeProvider _dateTimeProvider;

        public OcrPassportCommandHandler(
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

        public async Task<OcrPassportCommandResult> Handle(OcrPassportCommand request, CancellationToken cancellationToken)
        {
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);

            await using var stream = new MemoryStream();
            await request.File.OpenReadStream().CopyToAsync(stream, cancellationToken);
            var ocr = await _ocrService.ReadPassportAsync(stream);
            if (ocr is null || string.IsNullOrWhiteSpace(ocr.PassportNumber))
            {
                throw new GenericException("Invalid image");
            }

            if (ocr.CountryCode is "THA" or "TH")
            {
                throw new GenericException("We do not accept Thai passport.");
            }

            var file = new UploadFileRequest
            {
                Content = stream,
                ContentType = request.File.ContentType,
                Filename = request.File.FileName,
                InvestorId = request.InvestorId,
                MetaData = new Dictionary<string, string>
                {
                    { "docType", "Passport" }
                }
            };
            var result = await _blobService.UploadAsync(file);
            application.Passport ??= new Passport();
            if (!string.IsNullOrWhiteSpace(application.Passport.ImageReferenceId))
            {
                await _blobService.DeleteAsync(application.Passport.ImageReferenceId, cancellationToken);
            }
            application.Passport.ImageReferenceId = $"{request.InvestorId}/{result.FileId}";
            application.Passport.Ocr = ocr;
            application.LastUpdateDateTime = _dateTimeProvider.UtcNow;
            await _repository.UpdateEntityAsync(application);
            return GetResult(ocr, application.Passport.ImageReferenceId);
        }

        private OcrPassportCommandResult GetResult(OcrPassportResult ocr, string imageReferenceId)
        {
            return new OcrPassportCommandResult
            {
                PassportNumber = ocr.PassportNumber,
                FirstName = ocr.GivenName,
                LastName = ocr.Surname,
                DateOfBirth = _dateTimeProvider.TryParse(ocr.DateOfBirth, out var d) ? d : null,
                DateOfExpiry = _dateTimeProvider.TryParse(ocr.DateOfExpiry, out var e) ? e : null,
                ImageUrl = string.IsNullOrWhiteSpace(imageReferenceId)
                    ? default
                    : _blobService.GetDocumentUri($"{imageReferenceId}", 30).AbsoluteUri
            };
        }
    }
}
