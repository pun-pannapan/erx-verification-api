using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using ERX;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.IdentityVerifications.ResetMatiCommand
{
    public class ResetMatiCommand : AzureAdHttpContextRequest, IRequest<ResetMatiCommandResult>
    {
        public string ApplicationId { get; set; }
        public ResetMatiFileContent FileUpload { get; set; }
    }

    internal class ResetMatiCommandHandler : IRequestHandler<ResetMatiCommand, ResetMatiCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IMediator _mediator;
        private readonly IBlobService _blobService;

        public ResetMatiCommandHandler(IVerificationRepository<KycApplication> repository, IMediator mediator, IBlobService blobService)
        {
            _repository = repository;
            _mediator = mediator;
            _blobService = blobService;
        }

        public async Task<ResetMatiCommandResult> Handle(ResetMatiCommand request, CancellationToken cancellationToken)
        {
            var app = await _repository.GetEntityByIdAsync(request.ApplicationId);

            var task = app.Nationality.IsThai
                ? UploadThaiDocumentsAsync(app, request.FileUpload, cancellationToken)
                : UploadPassportAsync(app, request.FileUpload, cancellationToken);

            await task;

            await _mediator.Send(new ResendMatiCommand.ResendMatiCommand
            {
                ApplicationId = request.ApplicationId,
                IgnoreRekycCheck = true,
                AcceptThrow = true
            }, cancellationToken);

            return new ResetMatiCommandResult();
        }

        private async Task UploadThaiDocumentsAsync(KycApplication app, ResetMatiFileContent resetMatiFile, CancellationToken cancellationToken)
        {
            app.NationalIdCard ??= new NationalIdCard();

            var investerId = Uuid.Parse(Guid.Parse(app.InvestorId)).ToString();

            var nationalFrontIdResult = await UploadFileAsync(investerId, app.NationalIdCard.FrontImageReferenceId, resetMatiFile.IdCardFrontFile, FileType.NationalIdFront, cancellationToken);
            if (nationalFrontIdResult is not null)
            {
                app.NationalIdCard.FrontImageReferenceId = $"{investerId}/{nationalFrontIdResult.FileId}";
            }

            var nationalBackIdResult = await UploadFileAsync(investerId, app.NationalIdCard.BackImageReferenceId, resetMatiFile.IdCardBackFile, FileType.NationalIdBack, cancellationToken);
            if (nationalBackIdResult is not null)
            {
                app.NationalIdCard.BackImageReferenceId = $"{investerId}/{nationalBackIdResult.FileId}";
            }

            var selfieResult = await UploadFileAsync(investerId, app.SelfieReferenceId, resetMatiFile.VideoSelfieFile, FileType.SelfieVideo, cancellationToken);
            if (selfieResult is not null)
            {
                app.SelfieReferenceId = $"{investerId}/{selfieResult.FileId}";
            }

            await _repository.UpdateEntityAsync(app);
        }

        private async Task UploadPassportAsync(KycApplication app, ResetMatiFileContent resetMatiFile, CancellationToken cancellationToken)
        {
            app.Passport ??= new Passport();

            var investerId = Uuid.Parse(Guid.Parse(app.InvestorId)).ToString();

            var passportResult = await UploadFileAsync(investerId, app.Passport.ImageReferenceId, resetMatiFile.PasspordFile, FileType.Passport, cancellationToken);
            if (passportResult is not null)
            {
                app.Passport.ImageReferenceId = $"{investerId}/{passportResult.FileId}";
            }

            var selfieResult = await UploadFileAsync(investerId, app.SelfieReferenceId, resetMatiFile.VideoSelfieFile, FileType.SelfieVideo, cancellationToken);
            if (selfieResult is not null)
            {
                app.SelfieReferenceId = $"{investerId}/{selfieResult.FileId}";
            }

            await _repository.UpdateEntityAsync(app);
        }

        private async Task<FileResponse> UploadFileAsync(string investorId, string referenceId, IFormFile file, FileType fileType, CancellationToken cancellationToken)
        {
            if (file is null) return default;

            if (!string.IsNullOrWhiteSpace(referenceId))
            {
                await _blobService.DeleteAsync(referenceId, cancellationToken);
            }

            var docType = ToFileTypeString(fileType);
            var fileUpload = new UploadFileRequest
            {
                InvestorId = investorId,
                Content = file.OpenReadStream(),
                ContentType = file.ContentType,
                Filename = file.FileName,
                MetaData = new System.Collections.Generic.Dictionary<string, string>
                    {
                        { "docType", docType }
                    }
            };
            return await _blobService.UploadAsync(fileUpload);
        }

        private string ToFileTypeString(FileType fileType) => fileType switch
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
    }
}
