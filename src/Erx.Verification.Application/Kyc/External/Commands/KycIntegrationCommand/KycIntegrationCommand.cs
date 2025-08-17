using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Kyc.External.Commands.KycIntegrationCommand
{
    public class KycIntegrationCommand : IRequest<KycIntegrationCommandResult>
    {
        public GeneralInformation GeneralInformation { get; set; }
        public Address Address { get; set; }
        public Passport Passport { get; set; }
        public NationalIdCard NationalIdCard { get; set; }
        public Fatca Fatca { get; set; }
        public Occupation Occupation { get; set; }
        public FamilyInformation Family { get; set; }
        public SuitabilityTest SuitabilityTest { get; set; }
    }

    internal class KycIntegrationCommandHandler : IRequestHandler<KycIntegrationCommand, KycIntegrationCommandResult>
    {
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMasterDataRepository<NationalityMasterData> _nationalityRepository;
        private readonly IMasterDataRepository<CountryMasterData> _countryRepository;
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _masterDataRepository;
        private readonly IMasterDataRepository<SubDistrictMasterData> _subDistrictRepository;
        private readonly IVerificationRepository<KycApplication> _kycRepository;

        public KycIntegrationCommandHandler(
            IDateTimeProvider dateTimeProvider,
            IMasterDataRepository<NationalityMasterData> nationalityRepository,
            IMasterDataRepository<CountryMasterData> countryRepository,
            IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> masterDataRepository,
            IMasterDataRepository<SubDistrictMasterData> subDistrictRepository,
            IVerificationRepository<KycApplication> kycRepository)
        {
            _dateTimeProvider = dateTimeProvider;
            _nationalityRepository = nationalityRepository;
            _countryRepository = countryRepository;
            _masterDataRepository = masterDataRepository;
            _subDistrictRepository = subDistrictRepository;
            _kycRepository = kycRepository;
        }

        public async Task<KycIntegrationCommandResult> Handle(KycIntegrationCommand request, CancellationToken cancellationToken)
        {
            var model = new KycApplication
            {
                Id = Guid.NewGuid().ToString("N"),
                InvestorId = Guid.NewGuid().ToString("N"),
                AccreditedInvestorType = null,
                LastUpdateDateTime = _dateTimeProvider.UtcNow,
                Nationality = await _nationalityRepository.GetEntityByCodeAsync(
                    request.GeneralInformation.NationalityCode,
                    MasterDataType.Nationality,
                    token: cancellationToken),
                DateOfBirth = _dateTimeProvider.Parse(request.GeneralInformation.DateOfBirth),
                Title = await _masterDataRepository.GetEntityWithDescriptionAsync(
                    request.GeneralInformation.TitleCode,
                    MasterDataType.Title,
                    request.GeneralInformation.TitleDescription),
                FirstNameEnglish = request.GeneralInformation.FirstNameEnglish,
                FirstNameThai = request.GeneralInformation.FirstNameThai,
                MiddleNameEnglish = request.GeneralInformation.MiddleNameEnglish,
                MiddleNameThai = request.GeneralInformation.MiddleNameThai,
                LastNameEnglish = request.GeneralInformation.LastNameEnglish,
                LastNameThai = request.GeneralInformation.LastNameThai,
                EmailAddress = request.GeneralInformation.EmailAddress,
                Address = new Domain.Models.Verification.Kyc.Address
                {
                    Current = await CreateAddressInformation(request.Address.Current, cancellationToken),
                    HouseRegisteredAddress = await CreateAddressInformation(request.Address.HouseRegistered, cancellationToken)
                },
                Family = await CreateFamilyInformationAsync(request.Family),
                /*
                Fatca = new Domain.Models.Verification.Kyc.Fatca
                {
                    AcceptedTermsAndConditionDateTime = _dateTimeProvider.UtcNow,
                    IsAcceptedTermsAndConditions = request.Fatca.IsAcceptedTermsAndConditions,
                    IsPermanentResident = request.Fatca.IsPermanentResident,
                    IsSurrenderedCitizenship = request.Fatca.IsSurrenderedCitizenship,
                    IsUsCitizen = request.Fatca.IsUsCitizen,
                    IsUsTaxPayer = request.Fatca.IsUsTaxPayer
                },
                */
                Fatca = null,
                Occupation = await CreateOccupationInformationAsync(request.Occupation, cancellationToken),
                SuitabilityTest = new Domain.Models.Verification.Kyc.SuitabilityTest
                {
                    IsAcceptedRisk = request.SuitabilityTest.IsAcceptedRisk,
                    LastUpdateDateTime = _dateTimeProvider.UtcNow,
                    Questions = request.SuitabilityTest.SuitabilityQuestions.Select(e => new SuitabilityTestQuestion
                    {
                        Answer = e.Answer,
                        Question = e.Question,
                        Number = e.Number,
                        Score = e.Score
                    }).ToList()
                },
                NationalIdCard = request.NationalIdCard is null
                    ? default
                    : new Domain.Models.Verification.Kyc.NationalIdCard
                    {
                        DateOfBirth = _dateTimeProvider.Parse(request.GeneralInformation.DateOfBirth),
                        ExpiryDate = string.IsNullOrWhiteSpace(request.NationalIdCard.ExpiryDate) ? null : _dateTimeProvider.Parse(request.NationalIdCard.ExpiryDate),
                        IdCardNumber = request.NationalIdCard.IdCardNumber,
                        LaserId = request.NationalIdCard.LaserId,
                        FirstNameEnglish = request.GeneralInformation.FirstNameEnglish,
                        LastNameEnglish = request.GeneralInformation.LastNameEnglish,
                        FirstNameThai = request.GeneralInformation.FirstNameThai,
                        LastNameThai = request.GeneralInformation.LastNameThai
                    },
                Passport = request.Passport is null
                    ? default
                    : new Domain.Models.Verification.Kyc.Passport
                    {
                        DateOfBirth = _dateTimeProvider.Parse(request.Passport.DateOfBirth),
                        ExpiryDate = _dateTimeProvider.Parse(request.Passport.ExpiryDate),
                        FirstName = request.GeneralInformation.FirstNameEnglish,
                        LastName = request.GeneralInformation.LastNameEnglish,
                        PassportNumber = request.Passport.PassportNumber,
                        Country = await _countryRepository.GetEntityByCodeAsync(
                            request.Passport.CountryCode,
                            MasterDataType.Country,
                            token: cancellationToken)
                    }
            };

            await _kycRepository.CreateEntityAsync(model);

            return new KycIntegrationCommandResult
            {
                ReferenceId = model.Id
            };
        }

        private async Task<Domain.Models.Verification.Kyc.FamilyInformation> CreateFamilyInformationAsync(FamilyInformation family)
        {
            return new Domain.Models.Verification.Kyc.FamilyInformation
            {
                IsMarried = family.IsMarried,
                Aml = new Domain.Models.Verification.Kyc.Aml
                {
                    Description = family.Aml.Description,
                    IsAml = family.Aml.IsAml,
                    Year = family.Aml.Year
                },
                Pep = new Pep
                {
                    IsPep = family.IsPep
                },
                Spouse = family.Spouse is null
                    ? null
                    : new Domain.Models.Verification.Kyc.Spouse
                    {
                        CompanyName = family.Spouse.CompanyName,
                        FirstName = family.Spouse.FirstName,
                        MiddleName = family.Spouse.MiddleName,
                        LastName = family.Spouse.LastName,
                        Title = await _masterDataRepository.GetEntityWithDescriptionAsync(
                            family.Spouse.TitleCode,
                            MasterDataType.Title,
                            family.Spouse.TitleDescription),
                        IsRisk3Occupation = family.Spouse.IsRisk3Occupation
                    },
                IsUltimateBeneficialOwner = family.IsConfirmedUltimateBeneficialOwner
            };
        }

        private async Task<OccupationInformation> CreateOccupationInformationAsync(Occupation occupation, CancellationToken cancellationToken)
        {
            return new OccupationInformation
            {
                CompanyAddress = await CreateAddressInformation(occupation.CompanyAddress, cancellationToken),
                Occupation = await _masterDataRepository.GetEntityWithDescriptionAsync(
                    occupation.OccupationId,
                    MasterDataType.Occupation,
                    occupation.OccupationDescription),
                BusinessType = await _masterDataRepository.GetEntityWithDescriptionAsync(
                    occupation.BusinessTypeId,
                    MasterDataType.BusinessType,
                    occupation.BusinessTypeDescription),
                JobTitle = await _masterDataRepository.GetEntityWithDescriptionAsync(
                    occupation.JobTitleId,
                    MasterDataType.JobTitle,
                    occupation.JobTitleDescription),
                CompanyName = occupation.CompanyName,
                EducationLevel = await _masterDataRepository.GetEntityByCodeAsync(occupation.EducationLevelCode, MasterDataType.EducationLevel, token: cancellationToken),
                IncomeInformation = new IncomeInformation
                {
                    Country = await _countryRepository.GetEntityByCodeAsync(
                        occupation.Income.CountryCode,
                        MasterDataType.Country,
                        token: cancellationToken),
                    IncomeRange = await _masterDataRepository.GetEntityByIdAsync(occupation.Income.IncomeRangeId, MasterDataType.IncomeRange.ToString()),
                    SourceOfIncome = await _masterDataRepository.GetEntityWithDescriptionAsync(
                        occupation.Income.SourceOfIncomeId,
                        MasterDataType.SourceOfIncome,
                        occupation.Income.SourceOfIncomeDescription)
                }
            };
        }

        private static bool IsThaiInvestor(Domain.Models.Verification.MasterData.MasterData model) =>
            string.Equals(model.English, "Thailand", StringComparison.InvariantCultureIgnoreCase) ||
            string.Equals(model.English, "Thai", StringComparison.InvariantCultureIgnoreCase);

        private async Task<Domain.Models.Verification.Kyc.AddressInformation> CreateAddressInformation(AddressInformation address, CancellationToken cancellationToken)
        {
            if (address is null) return default;
            var result = new Domain.Models.Verification.Kyc.AddressInformation
            {
                Country = await _countryRepository.GetEntityByCodeAsync(
                    address.CountryCode,
                    MasterDataType.Country,
                    token: cancellationToken)
            };

            if (IsThaiInvestor(result.Country))
            {
                result.ThailandAddress = new Domain.Models.Verification.Kyc.ThailandAddress
                {
                    Address2 = address.ThailandAddress.Address2,
                    Address1 = address.ThailandAddress.Address1,
                    AddressNumber = address.ThailandAddress.AddressNumber,
                    Province = await _masterDataRepository.GetEntityByCodeAsync(address.ThailandAddress.ProvinceCode, MasterDataType.Province, token: cancellationToken),
                    District = await _masterDataRepository.GetEntityByCodeAsync(address.ThailandAddress.DistrictCode, MasterDataType.District, token: cancellationToken),
                    SubDistrict = await _subDistrictRepository.GetEntityByCodeAsync(address.ThailandAddress.SubDistrictCode, MasterDataType.SubDistrict, token: cancellationToken)
                };
                return result;
            }

            result.ForeignAddress = new Domain.Models.Verification.Kyc.ForeignAddress
            {
                AddressNumber = address.ForeignAddress.Address1,
                Address2 = address.ForeignAddress.Address2,
                PostalCode = address.ForeignAddress.PostalCode,
            };
            return result;
        }
    }
}
