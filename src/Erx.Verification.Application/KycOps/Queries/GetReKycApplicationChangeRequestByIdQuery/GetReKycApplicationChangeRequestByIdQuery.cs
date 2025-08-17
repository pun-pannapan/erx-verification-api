using AutoMapper;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.KycOps.Queries.GetKycApplicationByIdQuery;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using ERX;
using ERX.Axis.Data;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Address = Erx.Verification.Application.KycOps.Queries.GetKycApplicationByIdQuery.Address;
using OccupationInformation = Erx.Verification.Application.KycOps.Queries.GetKycApplicationByIdQuery.OccupationInformation;
using Spouse = Erx.Verification.Application.KycOps.Queries.GetKycApplicationByIdQuery.Spouse;

namespace Erx.Verification.Application.KycOps.Queries.GetReKycApplicationChangeRequestByIdQuery
{
    public class GetReKycApplicationChangeRequestByIdQuery : AzureAdHttpContextRequest, IRequest<GetReKycApplicationChangeRequestByIdQueryResult>
    {
        public string Id { get; set; }
    }

    internal class GetReKycApplicationChangeRequestByIdQueryHandler : IRequestHandler<GetReKycApplicationChangeRequestByIdQuery, GetReKycApplicationChangeRequestByIdQueryResult>
    {
        private readonly IMapper _mapper;
        private readonly IVerificationRepository<KycApplication> _kycRepository;
        private readonly IMasterDataRepository<SubDistrictMasterData> _subDistrictRepository;
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _masterDataRepository;
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IBlobService _blobService;

        public GetReKycApplicationChangeRequestByIdQueryHandler(
            IMapper mapper,
            IVerificationRepository<KycApplication> kycRepository,
            IExchangeRepository<Investor> investorRepository,
            IMasterDataRepository<SubDistrictMasterData> subDistrictRepository,
            IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> masterDataRepository,
            IBlobService blobService)
        {
            _mapper = mapper;
            _kycRepository = kycRepository;
            _subDistrictRepository = subDistrictRepository;
            _masterDataRepository = masterDataRepository;
            _investorRepository = investorRepository;
            _blobService = blobService;
        }

        public async Task<GetReKycApplicationChangeRequestByIdQueryResult> Handle(GetReKycApplicationChangeRequestByIdQuery request, CancellationToken cancellationToken)
        {
            var application = await _kycRepository.GetEntityByIdAsync(request.Id, skipCache: true);
            if (application?.Investor is null) return default;
            var investor = await _investorRepository.GetEntityByIdAsync(application.Investor.Id, skipCache: true);
            return new GetReKycApplicationChangeRequestByIdQueryResult
            {
                Before = MapInvestor(application, investor),
                After = await MapAsync(application)
            };
        }

        private GetKycApplicationByIdQueryResult MapInvestor(KycApplication app, Investor investor)
        {
            var id = app.Investor.Id;
            return new GetKycApplicationByIdQueryResult
            {
                Id = app.Id,
                OktaId = app.OktaId,
                InvestorId = Uuid.Parse(Guid.Parse(app.InvestorId)),
                ImageUrls = new List<string>
                {
                    string.IsNullOrWhiteSpace(app.Investor?.ThailandIdCard?.Front?.FileReferenceId)
                        ? default
                        : _blobService.GetDocumentUri($"{id}/{app.Investor?.ThailandIdCard?.Front?.FileReferenceId}")?.AbsoluteUri,
                    string.IsNullOrWhiteSpace(app.Investor?.ThailandIdCard?.Back?.FileReferenceId)
                        ? default
                        : _blobService.GetDocumentUri($"{id}/{app.Investor?.ThailandIdCard?.Back?.FileReferenceId}")?.AbsoluteUri,
                    string.IsNullOrWhiteSpace(app.Investor?.Passport?.FileReferenceId)
                        ? default
                        : _blobService.GetDocumentUri($"{id}/{app.Investor?.Passport?.FileReferenceId}")?.AbsoluteUri
                }.Where(e => !string.IsNullOrWhiteSpace(e)),
                GeneralInformation = new GeneralInformation
                {
                    Title = new MasterDataWithDescription
                    {
                        English = investor.NamePrefix
                    },
                    FirstNameEnglish = investor.GivenName,
                    MiddleNameEnglish = investor.AdditionalName,
                    LastNameEnglish = investor.FamilyName,
                    FirstNameThai = investor.ThailandIdCardName,
                    LastNameThai = investor.ThailandIdCardLastName,
                    MobilePhone = app.MobilePhone,
                    Nationality = new NationalityMasterData
                    {
                        English = investor.Nationality
                    }
                },
                CurrentAddress = MapPostalAddress(investor.HomeAddress),
                HouseRegisteredAddress = MapPostalAddress(investor.OtherAddress),
                WorkAddress = MapPostalAddress(investor.BusinessAddress),
                Occupation = new OccupationInformation
                {
                    Occupation = new MasterDataWithDescription
                    {
                        English = investor.Occupation,
                        Description = investor.OccupationDescription
                    },
                    BusinessType = new MasterDataWithDescription
                    {
                        English = investor.BusinessType,
                        Description = investor.BusinessTypeDescription
                    },
                    JobTitle = new MasterDataWithDescription
                    {
                        English = investor.JobTitle,
                        Description = investor.JobTitleDescription
                    },
                    CompanyName = investor.CompanyName
                },
                Identification = new Identification
                {
                    Id = investor.ThailandIdCard?.Front?.IdNumber ?? investor.Passport?.PassportNumber,
                    LaserId = investor.ThailandIdCard?.Back?.Laser,
                    ThaiTaxId = investor.CorporateTaxId
                },
                Family = new GetKycApplicationByIdQuery.FamilyInformation
                {
                    IsMarried = investor.SpouseContact is not null,
                    Spouse = investor.SpouseContact is null
                        ? default
                        : new Spouse
                        {
                            FirstName = investor.SpouseContact.GivenName,
                            MiddleName = investor.SpouseContact.AdditionalName,
                            LastName = investor.SpouseContact.FamilyName,
                            IsRisk3Occupation = investor.SpouseContact.IsOccupationInList,
                            Occupation = new MasterDataWithDescription
                            {
                                English = investor.SpouseContact.Occupation,
                                Description = investor.SpouseContact.OccupationDescription
                            },
                            BusinessType = new MasterDataWithDescription
                            {
                                English = investor.SpouseContact.BusinessType,
                                Description = investor.SpouseContact.BusinessTypeDescription
                            },
                            JobTitle = new MasterDataWithDescription
                            {
                                English = investor.SpouseContact.JobTitle,
                                Description = investor.SpouseContact.JobTitleDescription
                            }
                        }
                },
                /*
                Fatca = investor.FatcaQuestions is null
                    ? default
                    : new FatcaInformation
                    {
                        IsPermanentResident = investor.FatcaQuestions.IsHolderOfUsPermanentResidence,
                        IsUsCitizen = investor.FatcaQuestions.IsUsCitizen,
                        IsUsTaxPayer = investor.FatcaQuestions.HasToPayUsTax,
                        IsSurrenderedCitizenship = investor.FatcaQuestions.WasBornInUsa
                    },
                */
                Fatca = null,
                IsXdInvestor = investor.IsSedInvestor,
                Risk = new Risk
                {
                    IsPep = investor.IsPoliticallyExposed ?? false,
                    IsAml = investor.IsInvolvedInAntiMoneyLaundering ?? false,
                    Relationship = investor.PoliticalExposedPerson is null
                        ? default
                        : new MasterDataWithDescription
                        {
                            English = investor.PoliticalExposedPerson.Relationship,
                            Description = investor.PoliticalExposedPerson.RelationshipDescription
                        },
                    Name = investor.PoliticalExposedPerson?.Name,
                    Year = investor.AntiMoneyLaunderingYear
                },
                Verification = new GetKycApplicationByIdQuery.Verification
                {
                    ComplyAdvantage = IdentityStatus.Completed,
                    Dopa = IdentityStatus.Completed,
                    Led = IdentityStatus.Completed,
                    Mati = IdentityStatus.Completed
                },
                Hr02 = app.Hr02,
                Hr08 = app.Hr08,
                SpouseHr02 = app.SpouseHr02,
                SpouseHr08 = app.SpouseHr08
            };
        }

        private static Address MapPostalAddress(PostalAddress address)
        {
            return new Address
            {
                Address1 = address.Street,
                Address2 = address.Neighborhood,
                AddressNumber = address.Housename,
                Province = new Domain.Models.Verification.MasterData.MasterData
                {
                    English = address.Region
                },
                District = new Domain.Models.Verification.MasterData.MasterData
                {
                    English = address.City
                },
                City = address.City,
                StateProvince = address.Region,
                Country = new CountryMasterData
                {
                    English = address.Country.CountryName
                },
                PostalCode = address.PostalCode,
                SubDistrict = new SubDistrictMasterData
                {
                    English = address.Subregion
                }
            };
        }

        private async Task<GetKycApplicationByIdQueryResult> MapAsync(KycApplication app)
        {
            return new GetKycApplicationByIdQueryResult
            {
                Id = app.Id,
                OktaId = app.OktaId,
                InvestorId = Uuid.Parse(Guid.Parse(app.InvestorId)),
                GeneralInformation = _mapper.Map<GeneralInformation>(app),
                ImageUrls = new List<string>
                {
                    _blobService.GetDocumentUri(app.NationalIdCard?.FrontImageReferenceId)?.AbsoluteUri,
                    _blobService.GetDocumentUri(app.NationalIdCard?.BackImageReferenceId)?.AbsoluteUri,
                    _blobService.GetDocumentUri(app.Passport?.ImageReferenceId)?.AbsoluteUri
                }.Where(e => !string.IsNullOrWhiteSpace(e)),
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
                Family = new GetKycApplicationByIdQuery.FamilyInformation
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
                Verification = new GetKycApplicationByIdQuery.Verification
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
                Hr02 = app.Hr02,
                Hr08 = app.Hr08,
                SpouseHr02 = app.SpouseHr02,
                SpouseHr08 = app.SpouseHr08
            };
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
