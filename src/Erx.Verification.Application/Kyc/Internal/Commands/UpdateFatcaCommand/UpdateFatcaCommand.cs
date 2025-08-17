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

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateFatcaCommand
{
    public class UpdateFatcaCommand : UpdateKycApplicationRequest, IRequest<UpdateFatcaCommandResult>
    {
        public bool IsUsCitizen { get; set; }
        public bool IsPermanentResident { get; set; }
        public bool IsUsTaxPayer { get; set; }
        public bool IsSurrenderedCitizenship { get; set; }
        public IFormFile W9 { get; set; }
        public IFormFile W8Ben { get; set; }
        public IFormFile SurrenderCitizenship { get; set; }
    }

    internal class UpdateFatcaCommandHandler : IRequestHandler<UpdateFatcaCommand, UpdateFatcaCommandResult>
    {
        private readonly IBlobService _blobService;
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IMediator _mediator;

        public UpdateFatcaCommandHandler(IBlobService blobService, IVerificationRepository<KycApplication> repository, IMediator mediator)
        {
            _blobService = blobService;
            _repository = repository;
            _mediator = mediator;
        }

        public async Task<UpdateFatcaCommandResult> Handle(UpdateFatcaCommand request, CancellationToken cancellationToken)
        {
            var w8BenReferenceId = await UploadAsync(request.InvestorId, request.W8Ben, "W8Ben", cancellationToken);
            var w9ReferenceId = await UploadAsync(request.InvestorId, request.W9, "W9", cancellationToken);
            var surrenderCitizenshipCertificateReferenceId = await UploadAsync(request.InvestorId, request.SurrenderCitizenship, "Surrender Citizenship Certificate", cancellationToken);
            var application = await _repository.GetEntityByIdAsync(request.ApplicationId);
            application.Fatca ??= new Fatca();
            application.Fatca.IsPermanentResident = request.IsPermanentResident;
            application.Fatca.IsSurrenderedCitizenship = request.IsSurrenderedCitizenship;
            application.Fatca.IsUsCitizen = request.IsUsCitizen;
            application.Fatca.IsUsTaxPayer = request.IsUsTaxPayer;
            application.Fatca.SurrenderCitizenshipReferenceId = surrenderCitizenshipCertificateReferenceId ?? application.Fatca.SurrenderCitizenshipReferenceId;
            application.Fatca.W8BenReferenceId = w8BenReferenceId ?? application.Fatca.W8BenReferenceId;
            application.Fatca.W9ReferenceId = w9ReferenceId ?? application.Fatca.W9ReferenceId;

            await _mediator.Send(new UpdateKycApplicationCommand.UpdateKycApplicationCommand
            {
                Application = application,
                NextState = request.NextState
            }, cancellationToken);
            return new UpdateFatcaCommandResult();
        }

        private async Task<string> UploadAsync(string id, IFormFile formFile, string type, CancellationToken cancellationToken)
        {
            if (formFile is null || formFile.Length == 0) return default;

            await using var stream = new MemoryStream();
            await formFile.OpenReadStream().CopyToAsync(stream, cancellationToken);
            var file = new UploadFileRequest
            {
                Content = stream,
                ContentType = formFile.ContentType,
                Filename = formFile.FileName,
                InvestorId = id,
                MetaData = new Dictionary<string, string>
                {
                    { "docType", type }
                }
            };
            var result = await _blobService.UploadAsync(file);
            return $"{id}/{result.FileId}";
        }
    }
}
