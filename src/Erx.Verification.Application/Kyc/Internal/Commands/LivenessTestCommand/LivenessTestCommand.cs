using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.LivenessTestCommand
{
    public class LivenessTestCommand : UpdateKycApplicationRequest, IRequest<LivenessTestCommandResult>
    {
        public IFormFile File { get; set; }
    }

    internal class LivenessTestCommandHandler : IRequestHandler<LivenessTestCommand, LivenessTestCommandResult>
    {
        private readonly IBlobService _blobService;
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IMediator _mediator;

        public LivenessTestCommandHandler(
            IBlobService blobService,
            IVerificationRepository<KycApplication> repository,
            IMediator mediator)
        {
            _blobService = blobService;
            _repository = repository;
            _mediator = mediator;
        }

        public async Task<LivenessTestCommandResult> Handle(LivenessTestCommand request, CancellationToken cancellationToken)
        {
            await using var stream = new MemoryStream();
            await request.File.OpenReadStream().CopyToAsync(stream, cancellationToken);
            var file = new UploadFileRequest
            {
                Content = stream,
                ContentType = request.File.ContentType,
                Filename = request.File.FileName,
                InvestorId = request.InvestorId,
                MetaData = new Dictionary<string, string>
                {
                    { "docType", "Selfie Video" }
                }
            };
            var result = await _blobService.UploadAsync(file);
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);
            application.SelfieReferenceId = result.FileName;

            await _mediator.Send(new UpdateKycApplicationCommand.UpdateKycApplicationCommand
            {
                Application = application,
                NextState = application.State.ToString()
            }, cancellationToken);
            return new LivenessTestCommandResult();
        }
    }
}
