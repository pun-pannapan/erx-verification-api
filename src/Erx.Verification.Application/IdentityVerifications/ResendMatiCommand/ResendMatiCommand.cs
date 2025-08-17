using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Kyc.Internal.Commands.UploadMatiContentCommand;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.IdentityVerifications.ResendMatiCommand
{
    public class ResendMatiCommand : AzureAdHttpContextRequest, IRequest<ResendMatiCommandResult>
    {
        public string ApplicationId { get; set; }
        public bool IgnoreRekycCheck { get; set; }
        public bool AcceptThrow { get; set; }
    }

    internal class ResendMatiCommandHandler : IRequestHandler<ResendMatiCommand, ResendMatiCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IMediator _mediator;
        private readonly IBlobService _blobService;

        public ResendMatiCommandHandler(IVerificationRepository<KycApplication> repository, IMediator mediator, IBlobService blobService)
        {
            _repository = repository;
            _mediator = mediator;
            _blobService = blobService;
        }

        public async Task<ResendMatiCommandResult> Handle(ResendMatiCommand request, CancellationToken cancellationToken)
        {
            var app = await _repository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);

            var task = app.Nationality.IsThai
                ? UploadThaiDocumentsAsync(app, request, cancellationToken)
                : UploadPassportAsync(app, request, cancellationToken);

            await task;

            return new ResendMatiCommandResult();
        }

        private async Task UploadThaiDocumentsAsync(KycApplication app, ResendMatiCommand request, CancellationToken cancellationToken)
        {
            var front = await _blobService.GetBlobAsync(app.NationalIdCard.FrontImageReferenceId);
            await UploadAsync(app, FileType.NationalIdFront, front, request.AcceptThrow, cancellationToken, true);

            var back = await _blobService.GetBlobAsync(app.NationalIdCard.BackImageReferenceId);
            await UploadAsync(app, FileType.NationalIdBack, back, request.AcceptThrow, cancellationToken);

            if (!app.IsRenewKyc || request.IgnoreRekycCheck)
            {
                var video = await _blobService.GetBlobAsync(app.SelfieReferenceId);
                await UploadAsync(app, FileType.SelfieVideo, video, request.AcceptThrow, cancellationToken);
            }
        }

        private async Task UploadPassportAsync(KycApplication app, ResendMatiCommand request, CancellationToken cancellationToken)
        {
            var passport = await _blobService.GetBlobAsync(app.Passport.ImageReferenceId);
            await UploadAsync(app, FileType.Passport, passport, request.AcceptThrow, cancellationToken, true);

            if (!app.IsRenewKyc || request.IgnoreRekycCheck)
            {
                var video = await _blobService.GetBlobAsync(app.SelfieReferenceId);
                await UploadAsync(app, FileType.SelfieVideo, video, request.AcceptThrow, cancellationToken);
            }
        }

        private async Task UploadAsync(KycApplication app, FileType type, Blob blob, bool acceptThrow, CancellationToken cancellationToken, bool isRetake = false)
        {
            await _mediator.Send(new UploadMatiContentCommand
            {
                ApplicationId = app.Id,
                ContentType = blob.ContentType,
                FileName = blob.FileDisplayName,
                FileType = type,
                Stream = blob.Stream,
                IsRetake = isRetake,
                OktaId = app.OktaId,
                AcceptThrow = acceptThrow
            }, cancellationToken);
        }
    }
}
