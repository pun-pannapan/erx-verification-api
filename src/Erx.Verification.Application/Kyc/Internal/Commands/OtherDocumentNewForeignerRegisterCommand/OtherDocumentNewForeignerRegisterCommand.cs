using AutoMapper;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Investors.Commands.UploadInvestorFileCommand;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Exceptions;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification;
using Erx.Verification.Domain.Models.Verification.Kyc;
using ERX;
using MediatR;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Document = Erx.Verification.Domain.Models.Verification.Document;

namespace Erx.Verification.Application.Kyc.Internal.Commands.OtherDocumentNewForeignerRegisterCommand
{
    public class OtherDocumentNewForeignerRegisterCommand : OktaHttpContextRequest, IRequest<bool>
    {
        public string Token { get; set; }
        public List<IFormFile> File { get; set; }
        public List<string> Type { get; set; }
        public List<string> FileDelete { get; set; }
        public string ApplicationId { get; set; }
        public string NextState { get; set; }
    }

    internal class OtherDocumentNewForeignerRegisterCommandHandler : IRequestHandler<OtherDocumentNewForeignerRegisterCommand, bool>
    {
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IExchangeRepository<VerificationModel> _repository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMediator _mediator;
        private readonly ICache _cache;
        private readonly IVerificationRepository<KycApplication> _kycRepository;
        private readonly IMapper _mapper;
        private readonly IJsonSerializer _jsonSerializer;
        private readonly IBlobService _blobService;

        public OtherDocumentNewForeignerRegisterCommandHandler(
            IExchangeRepository<VerificationModel> repository,
            IMediator mediator,
            ICache cache,
            IDateTimeProvider dateTimeProvider,
            IExchangeRepository<Investor> investorRepository,
            IVerificationRepository<KycApplication> kycRepository,
            IMapper mapper,
            IJsonSerializer jsonSerializer,
            IBlobService blobService)
        {
            _repository = repository;
            _mediator = mediator;
            _cache = cache;
            _dateTimeProvider = dateTimeProvider;
            _investorRepository = investorRepository;
            _kycRepository = kycRepository;
            _mapper = mapper;
            _jsonSerializer = jsonSerializer;
            _blobService = blobService;
        }

        public async Task<bool> Handle(OtherDocumentNewForeignerRegisterCommand request, CancellationToken cancellationToken)
        {
            var investor = await _investorRepository.GetEntityByIdAsync(request.InvestorId, skipCache: true);
            //Should be Foreigner only
            //if (investor is null || string.Equals(investor.Nationality, "Thailand", StringComparison.InvariantCultureIgnoreCase))
            if (investor is null)
            {
                throw new InvestorNotFoundException();
            }

            if (!request.File.Any() || !request.Type.Any())
            {
                throw new GenericException("File or Type is empty");
            }

            if (request.File.Count() != request.Type.Count())
            {
                throw new GenericException("File list and Type list is not equal");
            }

            foreach (var type in request.Type)
            {

                if (string.IsNullOrWhiteSpace(type))
                {
                    throw new GenericException("Type is empty");
                }

                var typeValue = type.Trim();

                if (!(typeValue == "WorkPermit" ||
                    typeValue == "NonImmigrantVisaSmartVisa" ||
                    typeValue == "DocumentIssuebyTheOriginGovernment" ||
                    typeValue == "DocumentIssuebyThaiGovernment"))
                {
                    throw new GenericException("Invalid document type");
                }
            }

            var applicationTemp = (await _kycRepository.QueryDefinitionAsync(e => e.Where(
                    f => f.Id == request.ApplicationId),
                cancellationToken)).OrderByDescending(o => o.CreatedDateTime).FirstOrDefault();

            var application = (await _kycRepository.GetEntityByIdAsync(applicationTemp.Id, skipCache: true));

            if (application is null)
            {
                throw new GenericException("Can not found application");
            }

            if (application.NewForeignerRegister == null)
            {
                application.NewForeignerRegister = new NewForeignerRegister();
            }
            else
            {
                if (request.FileDelete != null && request.FileDelete.Any())
                {
                    var newForeignerDocuments = application.NewForeignerRegister.Documents
                                                .Select(e => _jsonSerializer.Deserialize<NewForeignerDocument>(e.ToString()))
                                                .ToList();

                    List<VerificationDocumentType?> deleteType = request.FileDelete.ConvertAll(delegate (string? x)
                    {
                        return x == null ? null : (VerificationDocumentType?)Enum.Parse(typeof(VerificationDocumentType), x, true);
                    });

                    var deleteFile = newForeignerDocuments.Where(d => deleteType.Contains(d.Type)).ToList();
                    foreach (var file in deleteFile)
                    {
                        if (!string.IsNullOrWhiteSpace(file.FileUrl))
                        {
                            await _blobService.DeleteAsync(file.FileUrl, cancellationToken);
                        }
                    }

                    var documentAfterDelete = newForeignerDocuments.Where(d => !deleteType.Contains(d.Type)).ToList();
                    var remainDocuments = new List<object>();
                    foreach (var document in documentAfterDelete)
                    {
                        if (document.Type == VerificationDocumentType.PassportNfc)
                        {
                            remainDocuments.Add(document);
                        }
                        else
                        {
                            var remainDocument = _mapper.Map<Document>(document);
                            remainDocuments.Add(remainDocument);
                        }
                    }
                    application.NewForeignerRegister.Documents = remainDocuments;
                }
            }
            application.NewForeignerRegister.Status = NfcReaderStatus.NotStart;

            //foreach upload the image
            //foreach create object
            var appId = request.ApplicationId;
            var documents = new List<object>();
            var index = 0;
            foreach (var file in request.File)
            {
                var imageFileUrl = await _mediator.Send(new UploadInvestorFileCommand
                {
                    InvestorId = request.InvestorId,
                    DocType = $"Other document for {appId}",
                    File = file,
                    MetaData = new Dictionary<string, string>
                {
                    {"applicationid", appId}
                }
                }, cancellationToken);

                var documentType = request.Type[index] == null ? null : (VerificationDocumentType?)Enum.Parse(typeof(VerificationDocumentType), request.Type[index], true);

                var document = new Document()
                {
                    CreateDateTime = _dateTimeProvider.UtcNow,
                    FileUrl = imageFileUrl.FileName,
                    Type = documentType,
                    FileName = file.FileName
                };

                documents.Add(document);
                index++;
            }

            //assing update object to application to application
            application.NewForeignerRegister.Status = NfcReaderStatus.Completed;

            if (application.NewForeignerRegister.Documents != null && application.NewForeignerRegister.Documents.Count > 0)
            {
                foreach (var document in application.NewForeignerRegister.Documents)
                {
                    documents.Add(document);
                }
            }
            application.NewForeignerRegister.Documents = documents;
            application.NewForeignerRegister.DocumentVerificationStatus = application.NewForeignerRegister.Documents != null && application.NewForeignerRegister.Documents.Any()
               ? ForeignerDocumentVerificationStatus.Submitted
               : ForeignerDocumentVerificationStatus.NotStarted;

            await _cache.RemoveAsync($"{nameof(CacheKey.VerificationToken)}.{request.InvestorId}");
            investor.HighRiskProductVerificationProgress = new StateOfProgress(StateOfProgressType.PendingReview);
            await _investorRepository.UpdateEntityAsync(investor);

            await _mediator.Send(new UpdateKycApplicationCommand.UpdateKycApplicationCommand
            {
                Application = application,
                NextState = request.NextState
            }, cancellationToken);

            return true;
        }
    }
}
