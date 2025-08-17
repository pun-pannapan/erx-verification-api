using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Queries.GetResetMatiQuery
{
    public class GetResetMatiQuery : AzureAdHttpContextRequest, IRequest<GetResetMatiQueryResult>
    {
        public string ApplicationId { get; set; }
    }

    internal class GetResetMatiQueryHandler : IRequestHandler<GetResetMatiQuery, GetResetMatiQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IBlobService _blobService;

        public GetResetMatiQueryHandler(IVerificationRepository<KycApplication> repository, IBlobService blobService)
        {
            _repository = repository;
            _blobService = blobService;
        }

        public async Task<GetResetMatiQueryResult> Handle(GetResetMatiQuery request, CancellationToken cancellationToken)
        {
            var app = await _repository.GetEntityByIdAsync(request.ApplicationId);

            return app.Nationality.IsThai ?
                await ThaiResetMatiResponse(app) :
                await NationalResetMatiResponse(app);
        }

        private async Task<GetResetMatiQueryResult> ThaiResetMatiResponse(KycApplication app)
        {
            var front = await GetImageUrlAsync(app.NationalIdCard?.FrontImageReferenceId);
            var back = await GetImageUrlAsync(app.NationalIdCard?.BackImageReferenceId);
            var video = await GetImageUrlAsync(app.SelfieReferenceId);

            return new GetResetMatiQueryResult
            {
                ApplicationId = app.Id,
                FrontImageFile = front,
                BackImageFile = back,
                SelfieVideoFile = video,
                PassportFile = null
            };
        }

        private async Task<GetResetMatiQueryResult> NationalResetMatiResponse(KycApplication app)
        {
            var passport = await GetImageUrlAsync(app.Passport?.ImageReferenceId);
            var video = await GetImageUrlAsync(app.SelfieReferenceId);

            return new GetResetMatiQueryResult
            {
                ApplicationId = app.Id,
                FrontImageFile = null,
                BackImageFile = null,
                SelfieVideoFile = video,
                PassportFile = passport
            };
        }

        private async Task<ResetMatiFile> GetImageUrlAsync(string imageReferenceId)
        {
            if (string.IsNullOrEmpty(imageReferenceId))
            {
                return null;
            }
            var file = await _blobService.GetBlobAsync(imageReferenceId);
            var response = file is not null ? _blobService.GetDocumentUri(file.FileName) : null;
            return response?.AbsoluteUri is null ? default : new ResetMatiFile { FileName = file?.FileDisplayName, FileUrl = response.AbsoluteUri };
        }
    }
}
