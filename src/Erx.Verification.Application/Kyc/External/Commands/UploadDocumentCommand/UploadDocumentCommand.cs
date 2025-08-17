using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ERX;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Erx.Verification.Application.Kyc.External.Commands.UploadDocumentCommand
{
    public class UploadDocumentCommand : IRequest<UploadDocumentCommandResult>
    {
        public string ReferenceId { get; set; }
        public IFormFile File { get; set; }
        public string Type { get; set; }
    }

    internal class UploadDocumentCommandHandler : IRequestHandler<UploadDocumentCommand, UploadDocumentCommandResult>
    {
        private readonly IBlobService _blobService;
        private readonly IVerificationRepository<KycApplication> _kycRepository;

        public UploadDocumentCommandHandler(IBlobService blobService, IVerificationRepository<KycApplication> kycRepository)
        {
            _blobService = blobService;
            _kycRepository = kycRepository;
        }

        public async Task<UploadDocumentCommandResult> Handle(UploadDocumentCommand request, CancellationToken cancellationToken)
        {
            var kyc = await _kycRepository.GetEntityByIdAsync(request.ReferenceId);
            var investorId = Guid.Parse(kyc.InvestorId);
            var fileType = Enum.Parse<FileType>(request.Type, true);
            var docType = fileType switch
            {
                FileType.NationalIdFront => "Thailand National ID (Front)",
                FileType.NationalIdBack => "Thailand National ID (Back)",
                FileType.Passport => "Passport",
                FileType.BankBook => "Bank Book",
                FileType.W8 => "W8",
                FileType.W9 => "W9",
                FileType.SelfieVideo => "Selfie Video",
                _ => null
            };

            var file = new UploadFileRequest
            {
                Content = request.File.OpenReadStream(),
                ContentType = request.File.ContentType,
                Filename = request.File.FileName,
                InvestorId = Uuid.Parse(investorId)
            };

            if (!string.IsNullOrWhiteSpace(docType))
            {
                file.MetaData = new Dictionary<string, string>
                {
                    { "docType", docType }
                };
            }

            var result = await _blobService.UploadAsync(file);

            switch (fileType)
            {
                case FileType.NationalIdFront:
                    if (!string.IsNullOrWhiteSpace(kyc.NationalIdCard.FrontImageReferenceId))
                    {
                        await _blobService.DeleteAsync(kyc.NationalIdCard.FrontImageReferenceId, cancellationToken);
                    }
                    kyc.NationalIdCard.FrontImageReferenceId = result.FileId;
                    break;
                case FileType.NationalIdBack:
                    if (!string.IsNullOrWhiteSpace(kyc.NationalIdCard.BackImageReferenceId))
                    {
                        await _blobService.DeleteAsync(kyc.NationalIdCard.BackImageReferenceId, cancellationToken);
                    }
                    kyc.NationalIdCard.BackImageReferenceId = result.FileId;
                    break;
                case FileType.Passport:
                    if (!string.IsNullOrWhiteSpace(kyc.Passport.ImageReferenceId))
                    {
                        await _blobService.DeleteAsync(kyc.Passport.ImageReferenceId, cancellationToken);
                    }
                    kyc.Passport.ImageReferenceId = result.FileId;
                    break;
                case FileType.SelfieVideo:
                    if (!string.IsNullOrWhiteSpace(kyc.SelfieReferenceId))
                    {
                        await _blobService.DeleteAsync(kyc.SelfieReferenceId, cancellationToken);
                    }
                    kyc.SelfieReferenceId = result.FileId;
                    break;
                case FileType.W8:
                    break;
                case FileType.W9:
                    break;
                case FileType.BankBook:
                    break;
                case FileType.Others:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            await _kycRepository.UpdateEntityAsync(kyc);

            return new UploadDocumentCommandResult
            {
                FileReferenceId = result.FileId
            };
        }
    }
}
