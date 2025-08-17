using AutoMapper;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.PassportValidateList;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Queries.GetPassportValidateByIdQuery
{
    public class GetPassportValidateByIdQuery : AzureAdHttpContextRequest, IRequest<GetPassportValidateByIdQueryResult>
    {
        public string Id { get; set; }
    }

    internal class GetPassportValidateListQueryHandler : IRequestHandler<GetPassportValidateByIdQuery, GetPassportValidateByIdQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IVerificationRepository<PassportValidateList> _validateRepository;
        private readonly IBlobService _blobService;
        private readonly IMapper _mapper;

        public GetPassportValidateListQueryHandler(
            IVerificationRepository<KycApplication> repository,
            IVerificationRepository<PassportValidateList> validateRepository,
            IBlobService blobService,
            IMapper mapper)
        {
            _validateRepository = validateRepository;
            _repository = repository;
            _blobService = blobService;
            _mapper = mapper;
        }

        public async Task<GetPassportValidateByIdQueryResult> Handle(GetPassportValidateByIdQuery request, CancellationToken cancellationToken)
        {
            var passportValidate = await _validateRepository.GetEntityByIdAsync(request.Id);
            if (passportValidate is null) return default;
            return new GetPassportValidateByIdQueryResult()
            {
                Applicant = new PassportValidateDetail()
                {
                    InvestorId = passportValidate.SourcePassport.InvestorId,
                    Nationality = passportValidate.SourcePassport.Nationality?.ToString(),
                    PrimaryIdentificationNumber = passportValidate.SourcePassport.PrimaryIdentificationNumber?.ToString(),
                    Passport = passportValidate.SourcePassport.Passport,
                    PassportImageUrl = string.IsNullOrWhiteSpace(passportValidate.SourcePassport.Passport?.ImageReferenceId)
                                        ? default
                                        : _blobService.GetDocumentUri($"{passportValidate.SourcePassport.Passport?.ImageReferenceId}", 30).AbsoluteUri,
                    NfcPassport = passportValidate.SourcePassport?.NfcPassport,
                    NfcPassportImageUrl = string.IsNullOrWhiteSpace(passportValidate.SourcePassport?.NfcPassport?.FileUrl)
                                        ? default
                                        : _blobService.GetDocumentUri($"{passportValidate.SourcePassport.NfcPassport?.FileUrl}", 30).AbsoluteUri,
                    OtherDocuments = passportValidate.SourcePassport.OtherDocuments?.Select(e => new OtherDocument()
                    {
                        ImageUrl = _blobService.GetDocumentUri($"{e.FileUrl}", 30).AbsoluteUri,
                        Document = e
                    }).ToList(),
                },
                ExistingAccount = new PassportValidateDetail()
                {
                    InvestorId = passportValidate.TargetPassport.InvestorId,
                    Nationality = passportValidate.TargetPassport.Nationality?.ToString(),
                    PrimaryIdentificationNumber = passportValidate.TargetPassport.PrimaryIdentificationNumber?.ToString(),
                    Passport = passportValidate.TargetPassport.Passport,
                    PassportImageUrl = string.IsNullOrWhiteSpace(passportValidate.TargetPassport.Passport?.ImageReferenceId)
                                        ? default
                                        : _blobService.GetDocumentUri($"{passportValidate.TargetPassport.Passport?.ImageReferenceId}", 30).AbsoluteUri,
                    NfcPassport = passportValidate.TargetPassport?.NfcPassport,
                    NfcPassportImageUrl = string.IsNullOrWhiteSpace(passportValidate.TargetPassport?.NfcPassport?.FileUrl)
                                        ? default
                                        : _blobService.GetDocumentUri($"{passportValidate.TargetPassport.NfcPassport?.FileUrl}", 30).AbsoluteUri,
                    OtherDocuments = passportValidate.TargetPassport.OtherDocuments?.Select(e => new OtherDocument()
                    {
                        ImageUrl = _blobService.GetDocumentUri($"{e.FileUrl}", 30).AbsoluteUri,
                        Document = e
                    }).ToList(),
                }
            };
        }

    }
}
