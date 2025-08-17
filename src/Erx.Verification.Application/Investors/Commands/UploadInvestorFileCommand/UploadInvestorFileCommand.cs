using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.DataTransferObjects;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Investors.Commands.UploadInvestorFileCommand
{
    public class UploadInvestorFileCommand : IRequest<UploadInvestorFileCommandResult>
    {
        public string InvestorId { get; set; }
        public IFormFile File { get; set; }
        public Dictionary<string, string> MetaData { get; set; }
        public string DocType { get; set; }
    }

    internal class UploadInvestorFileCommandHandler : IRequestHandler<UploadInvestorFileCommand, UploadInvestorFileCommandResult>
    {
        private readonly IBlobService _blobService;

        public UploadInvestorFileCommandHandler(IBlobService blobService)
        {
            _blobService = blobService;
        }

        public async Task<UploadInvestorFileCommandResult> Handle(UploadInvestorFileCommand request, CancellationToken cancellationToken)
        {
            request.MetaData ??= new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(request.DocType))
            {
                request.MetaData.TryAdd("docType", request.DocType);
            }
            var upload = new UploadFileRequest
            {
                InvestorId = request.InvestorId,
                Content = request.File.OpenReadStream(),
                ContentType = request.File.ContentType,
                Filename = request.File.FileName,
                MetaData = request.MetaData
            };

            var result = await _blobService.UploadAsync(upload);
            return new UploadInvestorFileCommandResult
            {
                FileName = result.FileName
            };
        }
    }
}
