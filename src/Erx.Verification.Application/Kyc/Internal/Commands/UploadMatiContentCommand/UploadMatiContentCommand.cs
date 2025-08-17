using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Exceptions;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using Serilog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UploadMatiContentCommand
{
    public class UploadMatiContentCommand : KycApplicationRequest, IRequest<UploadMatiContentCommandResult>
    {
        public Stream Stream { get; set; }
        public string ContentType { get; set; }
        public string FileName { get; set; }
        public FileType FileType { get; set; }
        public bool IsRetake { get; set; }
        public bool AcceptThrow { get; set; }
    }

    internal class UploadMatiContentCommandHandler : IRequestHandler<UploadMatiContentCommand, UploadMatiContentCommandResult>
    {
        private readonly IMatiService _matiService;
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IBlobService _blobService;
        private readonly ILogger _logger;

        public UploadMatiContentCommandHandler(
            IMatiService matiService,
            IVerificationRepository<KycApplication> repository,
            IDateTimeProvider dateTimeProvider,
            IBlobService blobService,
            ILogger logger)
        {
            _matiService = matiService;
            _repository = repository;
            _dateTimeProvider = dateTimeProvider;
            _blobService = blobService;
            _logger = logger;
        }

        public async Task<UploadMatiContentCommandResult> Handle(UploadMatiContentCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var application = await _repository.GetEntityByIdAsync(request.ApplicationId, skipCache: true);
                application.MatiVerification ??= new MatiVerification { References = new List<MatiReference>() };
                application.MatiVerification.References ??= new List<MatiReference>();

                if (request.IsRetake)
                {
                    foreach (var matiReference in application.MatiVerification.References.Where(e => e.IsActive))
                    {
                        matiReference.IsActive = false;
                    }
                }

                var reference = application.MatiVerification.References
                    .OrderByDescending(e => e.LastUpdateDateTime)
                    .FirstOrDefault(e => e.IsActive);
                if (reference is null)
                {
                    var matiReferenceId = Guid.NewGuid().ToString("N");
                    reference = new MatiReference
                    {
                        LastUpdateDateTime = _dateTimeProvider.UtcNow,
                        CreateDateTime = _dateTimeProvider.UtcNow,
                        IsActive = true,
                        Id = await _matiService.CreateVerificationAsync(application.InvestorId, application.Id, matiReferenceId, request.IsRetake),
                        MatiReferenceId = matiReferenceId,
                        UploadedContents = new List<UploadedContent>()
                    };

                    application.MatiVerification.References.Add(reference);
                }

                if (reference.UploadedContents.Any(e => e.FileType == request.FileType && e.IsSucceeded))
                {
                    return new UploadMatiContentCommandResult();
                }

                var result = await _matiService.UploadDocument(reference.Id, new MatiVerificationContent
                {
                    ContentType = request.ContentType,
                    FileName = request.FileType.ToString(),
                    FileType = request.FileType,
                    Stream = request.Stream,
                    CountryCode = application.Nationality.Iso2
                }, request.IsRetake);

                reference.UploadedContents.Add(new UploadedContent
                {
                    FileType = request.FileType,
                    UploadedDateTime = _dateTimeProvider.UtcNow,
                    IsSucceeded = result.IsSucceeded,
                    Code = result.Code,
                    Details = result.Details is null ? default : string.Join(",", result.Details),
                    ContentType = request.ContentType,
                    FileName = request.FileName
                });

                if (result.IsSucceeded && application.IsRenewKyc && request.FileType is FileType.NationalIdBack or FileType.Passport)
                {
                    var video = await _blobService.GetBlobAsync($"{application.Investor.Id}/{application.Investor.SelfieFileReferenceId}");
                    if (video is null)
                    {
                        throw new GenericException("Selfie video not found");
                    }

                    var videoResult = await _matiService.UploadDocument(reference.Id, new MatiVerificationContent
                    {
                        ContentType = video.ContentType,
                        FileName = FileType.SelfieVideo.ToString(),
                        FileType = FileType.SelfieVideo,
                        Stream = video.Stream
                    });

                    reference.UploadedContents.Add(new UploadedContent
                    {
                        FileType = FileType.SelfieVideo,
                        UploadedDateTime = _dateTimeProvider.UtcNow,
                        IsSucceeded = videoResult.IsSucceeded,
                        Code = videoResult.Code,
                        Details = videoResult.Details is null ? default : string.Join(",", videoResult.Details),
                        ContentType = video.ContentType,
                        FileName = video.FileName
                    });
                }

                await _repository.UpdateEntityAsync(application);
                if (!result.IsSucceeded)
                {
                    throw new MatiContentException(result.Code)
                    {
                        Details = result.Details
                    };
                }
                return new UploadMatiContentCommandResult() { IsUploadSuccess = true };
            }
            catch (Exception e)
            {
                _logger.Error(e, "UploadMatiContent error");
                if (request.AcceptThrow)
                {
                    throw;
                }
                return new UploadMatiContentCommandResult() { IsUploadSuccess = false };
            }
        }
    }
}
