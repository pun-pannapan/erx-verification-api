using AutoMapper;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.KycOps.Queries.GetKycApplicationByIdQuery;
using Erx.Verification.Domain.Exceptions;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Verifications.Queries.GetVerificationDocumentsQuery
{
    public class GetVerificationDocumentsQuery : IRequest<GetVerificationDocumentsQueryResult>
    {
        public string Id { get; set; }
        public string InvestorId { get; set; }
    }

    internal class GetVerificationDocumentsQueryHandler : IRequestHandler<GetVerificationDocumentsQuery, GetVerificationDocumentsQueryResult>
    {
        private readonly IExchangeRepository<VerificationModel> _repository;
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IVerificationRepository<KycApplication> _kycRepository;

        private readonly IJsonSerializer _jsonSerializer;
        private readonly IBlobService _blobService;
        private readonly IMapper _mapper;

        public GetVerificationDocumentsQueryHandler(
            IExchangeRepository<VerificationModel> repository,
            IExchangeRepository<Investor> investorRepository,
            IVerificationRepository<KycApplication> kycRepository,
            IJsonSerializer jsonSerializer,
            IBlobService blobService,
            IMapper mapper)
        {
            _repository = repository;
            _investorRepository = investorRepository;
            _kycRepository = kycRepository;
            _jsonSerializer = jsonSerializer;
            _blobService = blobService;
            _mapper = mapper;
        }

        public async Task<GetVerificationDocumentsQueryResult> Handle(GetVerificationDocumentsQuery request, CancellationToken cancellationToken)
        {
            var investor = await _investorRepository.GetEntityByIdAsync(request.InvestorId);
            if (investor is null)
            {
                throw new InvestorNotFoundException();
            }

            var model = await _repository.GetEntityByIdAsync(request.Id, request.InvestorId);
            if (model is null)
            {
                throw new VerificationNotFoundException();
            }

            var app = (await _kycRepository.QueryDefinitionAsync(app => app.Where(a => a.OktaId == investor.OktaId))).FirstOrDefault();
            if (app is null)
            {
                throw new GenericException("Application not found");
            }

            var verificationDocuments = model.Documents
                .Select(e => new
                {
                    Object = _jsonSerializer.Deserialize<object>(e.ToString()),
                    Document = _jsonSerializer.Deserialize<Document>(e.ToString())
                })
                .Select(e => new VerificationDocument
                {
                    Document = e.Object,
                    ImageUrl = e.Document.FileUrl != null ? _blobService.GetDocumentUri(e.Document.FileUrl).AbsoluteUri : null,
                })
                .ToList();

            var result = new GetVerificationDocumentsQueryResult
            {
                ExistingInformation = new ExistingInformation
                {
                    FullNameEn = investor.IsCorporate
                        ? $"{investor.CorporateNameEn}"
                        : $"{investor.NamePrefix} {investor.GivenName} {investor.FamilyName}",
                    FullNameTh = investor.IsCorporate
                        ? $"{investor.NamePrefix} {investor.CorporateNameTh}"
                        : $"{investor.NamePrefix} {investor.ThailandIdCardName} {investor.ThailandIdCardLastName}",
                    HouseRegistration = investor.HomeAddress?.FormattedAddress,
                    InvestorId = investor.Id,
                    Nationality = investor.Nationality,
                    ImageUrl = investor.Nationality == "Thailand"
                        ? GetImageUrl(investor.Id, investor.ThailandIdCard?.Front?.FileReferenceId)
                        : GetImageUrl(investor.Id, investor.Passport?.FileReferenceId),
                    GovernmentDocument = investor.Nationality switch
                    {
                        "Thailand" when investor.ThailandIdCard?.Front is not null => new GovernmentDocument
                        {
                            Id = investor.ThailandIdCard.Front.IdNumber,
                            NameTh = $"{investor.ThailandIdCardName} {investor.ThailandIdCardLastName}",
                            FirstNameEn = investor.GivenName,
                            LastNameEn = investor.FamilyName,
                            DateOfBirth = investor.DateOfBirth,
                            IssueDate = investor.ThailandIdCard.Front.DateOfIssueEn,
                            ExpiryDate = investor.ThailandIdCard.Front.DateOfExpiryEn,
                            CountryCode = null,
                            Laser = investor.ThailandIdCard.Back.Laser
                        },
                        _ when investor.Passport is not null => new GovernmentDocument
                        {
                            Id = investor.Passport.PassportNumber,
                            NameTh = null,
                            FirstNameEn = investor.GivenName,
                            LastNameEn = investor.FamilyName,
                            DateOfBirth = investor.DateOfBirth,
                            IssueDate = investor.Passport.DateOfIssue,
                            ExpiryDate = investor.Passport.DateOfExpiry,
                            CountryCode = investor.ResidenceCountry?.CountryCode ?? investor.CountrySourceOfIncome?.CountryCode
                        },
                        _ => null
                    }
                },
                VerificationDocuments = verificationDocuments,
                GeneralInformation = _mapper.Map<GeneralInformation>(app),
                Passport = app.Passport,
                NationalIdCard = app.NationalIdCard,
                Nfcpassport = model,
                IdentityThirdParty = app.IdentityThirdParty,
            };
            return result;
        }

        private string GetImageUrl(string investorId, string fileId)
        {
            var url = _blobService.GetDocumentUri($"{investorId}/{fileId}");
            return url.AbsoluteUri;
        }
    }
}
