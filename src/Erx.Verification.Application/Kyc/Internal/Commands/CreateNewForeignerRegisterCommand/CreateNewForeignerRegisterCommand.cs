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
using Passport = Erx.Verification.Domain.Models.Verification.Passport;

namespace Erx.Verification.Application.Kyc.Internal.Commands.CreateNewForeignerRegisterCommand
{
    public class CreateNewForeignerRegisterCommand : OktaHttpContextRequest, IRequest<bool>
    {
        public string Channel { get; set; }
        public string Token { get; set; }
        public string Title { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Nationality { get; set; }
        public string Country { get; set; }
        public string PersonalNumber { get; set; }
        public string Gender { get; set; }
        public string DateOfBirth { get; set; }
        public string PlaceOfBirth { get; set; }
        public string DocumentCode { get; set; }
        public string PassportNumber { get; set; }
        public string IssuingState { get; set; }
        public string DateOfIssue { get; set; }
        public string DateOfExpiry { get; set; }
        public string Mrz { get; set; }
        public IFormFile PassportImage { get; set; }
        public IFormFile NfcImage { get; set; }
        public string? FileName { get; set; }
        public string ApplicationId { get; set; }
        public string NextState { get; set; }
    }

    internal class CreateNewForeignerRegisterCommandHandler : IRequestHandler<CreateNewForeignerRegisterCommand, bool>
    {
        private readonly IExchangeRepository<VerificationModel> _repository;
        private readonly IVerificationRepository<KycApplication> _kycRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        private readonly ICache _cache;
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IJsonSerializer _jsonSerializer;
        private readonly IBlobService _blobService;

        public CreateNewForeignerRegisterCommandHandler(
            IExchangeRepository<VerificationModel> repository,
            IVerificationRepository<KycApplication> kycRepository,
            IDateTimeProvider dateTimeProvider,
            IMapper mapper,
            IMediator mediator,
            ICache cache,
            IExchangeRepository<Investor> investorRepository,
            IJsonSerializer jsonSerializer,
            IBlobService blobService)
        {
            _repository = repository;
            _dateTimeProvider = dateTimeProvider;
            _mapper = mapper;
            _mediator = mediator;
            _cache = cache;
            _investorRepository = investorRepository;
            _kycRepository = kycRepository;
            _jsonSerializer = jsonSerializer;
            _blobService = blobService;
        }

        public async Task<bool> Handle(CreateNewForeignerRegisterCommand request, CancellationToken cancellationToken)
        {
            var investor = await _investorRepository.GetEntityByIdAsync(request.InvestorId, skipCache: true);
            //Should be Foreigner only
            //if (investor is null || string.Equals(investor.Nationality, "Thailand", StringComparison.InvariantCultureIgnoreCase))
            if (investor is null)
            {
                throw new InvestorNotFoundException();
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
                var newForeignerDocuments = application.NewForeignerRegister.Documents
                                                .Select(e => _jsonSerializer.Deserialize<NewForeignerDocument>(e.ToString()))
                                                .ToList();

                foreach (var document in newForeignerDocuments)
                {
                    if (!string.IsNullOrWhiteSpace(document.FileUrl))
                    {
                        await _blobService.DeleteAsync(document.FileUrl, cancellationToken);
                    }
                }
            }

            application.NewForeignerRegister.Status = NfcReaderStatus.NotStart;

            var id = Guid.NewGuid().ToString("N");
            var imageFileUrl = await _mediator.Send(new UploadInvestorFileCommand
            {
                InvestorId = request.InvestorId,
                DocType = $"Passport image verification for {id}",
                File = request.PassportImage,
                MetaData = new Dictionary<string, string>
                {
                    {"investorverificationid", id}
                }
            }, cancellationToken);

            var nfcPassportFile = await _mediator.Send(new UploadInvestorFileCommand
            {
                InvestorId = request.InvestorId,
                DocType = $"Passport NFC image for {id}",
                File = request.NfcImage,
                MetaData = new Dictionary<string, string>
                {
                    { "investorverificationid", id }
                }
            }, cancellationToken);

            var nfcPassport = _mapper.Map<Passport>(request);
            nfcPassport.CreateDateTime = _dateTimeProvider.UtcNow;
            nfcPassport.FileUrl = nfcPassportFile.FileName;
            nfcPassport.Type = VerificationDocumentType.PassportNfc;
            nfcPassport.FileName = request.NfcImage.FileName;

            var documents = new List<object>
                {
                    new Document
                    {
                        CreateDateTime = _dateTimeProvider.UtcNow,
                        FileUrl = imageFileUrl.FileName,
                        Type = VerificationDocumentType.PassportImage,
                        FileName = request.PassportImage.FileName
                    },
                    nfcPassport
                };

            application.NewForeignerRegister.Status = NfcReaderStatus.Completed;
            application.NewForeignerRegister.Documents = documents;
            application.NewForeignerRegister.DocumentVerificationStatus = application.NewForeignerRegister.Documents != null && application.NewForeignerRegister.Documents.Any()
              ? ForeignerDocumentVerificationStatus.Submitted
              : ForeignerDocumentVerificationStatus.NotStarted;

            await _mediator.Send(new UpdateKycApplicationCommand.UpdateKycApplicationCommand
            {
                Application = application,
                NextState = request.NextState
            }, cancellationToken);

            await _cache.RemoveAsync($"{nameof(CacheKey.VerificationToken)}.{request.InvestorId}");
            investor.HighRiskProductVerificationProgress = investor.Nationality == "Thailand"
                ? new StateOfProgress(StateOfProgressType.PendingReview)
                : new StateOfProgress(StateOfProgressType.InProgressWaitingForUser);
            await _investorRepository.UpdateEntityAsync(investor);

            return true;
        }
    }

}
