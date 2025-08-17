using AutoMapper;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Kyc.Internal.Queries.GetNfcPassprotQuery;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification;
using Erx.Verification.Domain.Models.Verification.ChangeRequest;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using ERX;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Queries.GetKycApplicationByIdQuery
{
    public class GetKycApplicationByIdQuery : AzureAdHttpContextRequest, IRequest<GetKycApplicationByIdQueryResult>
    {
        public string Id { get; set; }
    }

    internal class GetKycApplicationByIdQueryHandler : IRequestHandler<GetKycApplicationByIdQuery, GetKycApplicationByIdQueryResult>
    {
        private readonly IVerificationRepository<KycApplication> _repository;
        private readonly IVerificationRepository<KycApplicationChangeRequest> _changeRequestRepository;
        private readonly IMasterDataRepository<SubDistrictMasterData> _subDistrictRepository;
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _masterDataRepository;
        private readonly IExchangeRepository<VerificationModel> _verificationInvestorRepository;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;

        public GetKycApplicationByIdQueryHandler(
            IVerificationRepository<KycApplication> repository,
            IVerificationRepository<KycApplicationChangeRequest> changeRequestRepository,
            IMasterDataRepository<SubDistrictMasterData> subDistrictRepository,
            IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> masterDataRepository,
            IExchangeRepository<VerificationModel> verificationInvestorRepository,
            IMediator mediator,
            IMapper mapper)
        {
            _changeRequestRepository = changeRequestRepository;
            _subDistrictRepository = subDistrictRepository;
            _masterDataRepository = masterDataRepository;
            _repository = repository;
            _verificationInvestorRepository = verificationInvestorRepository;
            _mapper = mapper;
            _mediator = mediator;
        }

        public async Task<GetKycApplicationByIdQueryResult> Handle(GetKycApplicationByIdQuery request, CancellationToken cancellationToken)
        {
            var app = await _repository.GetEntityByIdAsync(request.Id);
            if (app is null) return default;

            var nfcPassportResult = await _mediator.Send(new GetNfcPassportQuery 
            {
                ApplicationId = request.Id,
            }, cancellationToken);

            var result = new GetKycApplicationByIdQueryResult
            {
                Id = app.Id,
                OktaId = app.OktaId,
                InvestorId = Uuid.Parse(Guid.Parse(app.InvestorId)),
                IsEditing = await IsEditingStatus(request.Id, cancellationToken),
                GeneralInformation = _mapper.Map<GeneralInformation>(app),
                AccreditedInvestorType = app.AccreditedInvestorType,
                Hr02 = app.Hr02,
                Hr08 = app.Hr08,
                SpouseHr02 = app.SpouseHr02,
                SpouseHr08 = app.SpouseHr08,
                Identification = new Identification
                {
                    Id = app.NationalIdCard?.IdCardNumber ?? app.Passport?.PassportNumber,
                    LaserId = app.NationalIdCard?.LaserId,
                    DateOfExpiry = app.NationalIdCard?.ExpiryDate ?? app.Passport?.ExpiryDate,
                    ThaiTaxId = app.Passport?.ThaiTaxId
                },
                CurrentAddress = await CreateAddressAsync(app.Address?.Current, _subDistrictRepository, _masterDataRepository),
                HouseRegisteredAddress = await CreateAddressAsync(app.Address?.HouseRegisteredAddress, _subDistrictRepository, _masterDataRepository),
                WorkAddress = await CreateAddressAsync(app.Occupation?.CompanyAddress, _subDistrictRepository, _masterDataRepository),
                Occupation = _mapper.Map<OccupationInformation>(app.Occupation),
                Family = new FamilyInformation
                {
                    IsMarried = app.Family?.IsMarried ?? false,
                    Spouse = app.Family?.Spouse is null ? default : new Spouse
                    {
                        FirstName = app.Family?.Spouse?.FirstName,
                        LastName = app.Family?.Spouse?.LastName,
                        MiddleName = app.Family?.Spouse?.MiddleName,
                        CompanyName = app.Family?.Spouse?.CompanyName,
                        Title = app.Family?.Spouse?.Title,
                        Occupation = app.Family?.Spouse?.Occupation,
                        BusinessType = app.Family?.Spouse?.BusinessType,
                        JobTitle = app.Family?.Spouse?.JobTitle,
                        IsRisk3Occupation = app.Family?.Spouse?.IsRisk3Occupation
                    }
                },
                //Fatca = _mapper.Map<FatcaInformation>(app.Fatca),
                Fatca = null,
                Verification = new Verification
                {
                    ComplyAdvantage = app.ComplyAdvantage?.Status ?? IdentityStatus.NotStarted,
                    Led = app.Led?.Status ?? IdentityStatus.NotStarted,
                    Dopa = app.Dopa?.Status ?? IdentityStatus.NotStarted,
                    Mati = app.MatiVerification?.Status ?? IdentityStatus.NotStarted,
                    AccreditedInvestorStatus = app.AccreditedInvestorStatus
                },
                Risk = new Risk
                {
                    IsPep = app.Family?.Pep?.IsPep ?? false,
                    Name = app.Family?.Pep?.Name,
                    Relationship = app.Family?.Pep?.Relationship,
                    IsAml = app.Family?.Aml?.IsAml ?? false,
                    Description = app.Family?.Aml?.Description,
                    Year = app.Family?.Aml?.Year,
                    RiskLevel = app.RiskLevel3?.RiskLevel ?? 0,
                    RiskLevel3Reasons = app.RiskLevel3?.Reasons?.Select(e => e.Message).ToList()
                },
                SuitabilityScore = app.SuitabilityTest?.Questions?.Sum(e => e.Score) ?? 0,
                IsXdInvestor = app.IsXdInvestor,
                IdentityThirdParty = app.IdentityThirdParty,
                KnowledgeTest = app.KnowledgeTest,
                Passport = app.Passport,
                NationalIdCard = app.NationalIdCard,
                Nfcpassport = nfcPassportResult?.Documents,
                DocumentVerificationStatus = app.NewForeignerRegister?.DocumentVerificationStatus ?? null
            };

            return result;
        }

        private async Task<bool> IsEditingStatus(string investorId, CancellationToken cancellationToken)
        {
            var query = await _changeRequestRepository.QueryDefinitionAsync(e =>
                        e.Where(f => f.Before.Id == investorId),
                        cancellationToken: cancellationToken);

            return query.Any(e => e.Status == ChangeRequestStatus.Pending);
        }

        private static async Task<Address> CreateAddressAsync(
            AddressInformation address,
            IMasterDataRepository<SubDistrictMasterData> subDistrictRepository,
            IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> masterDataRepository)
        {
            if (address is null) return default;

            var districtById = await masterDataRepository.GetEntityByIdAsync(address.ThailandAddress?.District?.Id, MasterDataType.District);
            var subDistrictById = await subDistrictRepository.GetEntityByIdAsync(address.ThailandAddress?.SubDistrict?.Id, MasterDataType.SubDistrict);
            return new Address
            {
                Country = address.Country,
                Province = address.ThailandAddress?.Province,
                District = districtById,
                SubDistrict = subDistrictById,
                Address1 = address.ThailandAddress?.Address1 ?? address.ForeignAddress?.Address1,
                Address2 = address.ThailandAddress?.Address2 ?? address.ForeignAddress?.Address2,
                AddressNumber = address.ThailandAddress?.AddressNumber ?? address.ForeignAddress?.AddressNumber,
                PostalCode = address.ThailandAddress?.SubDistrict?.PostalCode ?? address.ForeignAddress?.PostalCode,
                City = address.ForeignAddress?.City,
                StateProvince = address.ForeignAddress?.State
            };
        }
    }
}
