using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.ChangeRequest;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using Serilog;

namespace Erx.Verification.Application.KycOps.Commands.CreateKycApplicationChangeRequestCommand
{
    public class CreateKycApplicationChangeRequestCommand : AzureAdHttpContextRequest, IRequest<CreateKycApplicationChangeRequestCommandResult>
    {
        public string Id { get; set; }
        public GeneralInformationChangeRequest GeneralInformation { get; set; }
        public IdentificationChangeRequest Identification { get; set; }
        public AddressChangeRequest CurrentAddress { get; set; }
        public AddressChangeRequest WorkAddress { get; set; }
        public AddressChangeRequest HouseRegisteredAddress { get; set; }
        public OccupationChangeRequest Occupation { get; set; }
        public FamilyChangeRequest Family { get; set; }
        public FatcaChangeRequest Fatca { get; set; }
        public string MatiVerification { get; set; }
        public string Dopa { get; set; }
        public string Led { get; set; }
        public string ComplyAdvantage { get; set; }
        public IdentityStatus AccreditedInvestorStatus { get; set; }
        public string AccreditedInvestorType { get; set; }
        public bool? Hr02 { get; set; }
        public bool? Hr08 { get; set; }
        public bool? SpouseHr02 { get; set; }
        public bool? SpouseHr08 { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        [Newtonsoft.Json.JsonConverter(typeof(Newtonsoft.Json.Converters.StringEnumConverter))]
        public ForeignerDocumentVerificationStatus? DocumentVerificationStatus { get; set; }
    }

    internal class CreateKycApplicationChangeRequestCommandHandler : IRequestHandler<CreateKycApplicationChangeRequestCommand, CreateKycApplicationChangeRequestCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _applicationRepository;
        private readonly IVerificationRepository<KycApplicationChangeRequest> _changeRequestRepository;
        private readonly IMasterDataRepository<TitleMasterData> _titleRepository;
        private readonly IMasterDataRepository<NationalityMasterData> _nationalityRepository;
        private readonly IMasterDataRepository<CountryMasterData> _countryRepository;
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _masterDataRepository;
        private readonly IMasterDataRepository<SubDistrictMasterData> _subDistrictRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly ILogger _logger;

        public CreateKycApplicationChangeRequestCommandHandler(
            IVerificationRepository<KycApplication> applicationRepository,
            IVerificationRepository<KycApplicationChangeRequest> changeRequestRepository,
            IMasterDataRepository<TitleMasterData> titleRepository,
            IDateTimeProvider dateTimeProvider,
            IMasterDataRepository<NationalityMasterData> nationalityRepository,
            IMasterDataRepository<CountryMasterData> countryRepository,
            IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> masterDataRepository,
            IMasterDataRepository<SubDistrictMasterData> subDistrictRepository,
            ILogger logger)
        {
            _applicationRepository = applicationRepository;
            _changeRequestRepository = changeRequestRepository;
            _dateTimeProvider = dateTimeProvider;
            _nationalityRepository = nationalityRepository;
            _countryRepository = countryRepository;
            _masterDataRepository = masterDataRepository;
            _subDistrictRepository = subDistrictRepository;
            _titleRepository = titleRepository;
            _logger = logger;
        }

        public async Task<CreateKycApplicationChangeRequestCommandResult> Handle(CreateKycApplicationChangeRequestCommand request, CancellationToken cancellationToken)
        {
            var datetime = _dateTimeProvider.UtcNow;
            var before = await _applicationRepository.GetEntityByIdAsync(request.Id, skipCache: true);
            var after = await _applicationRepository.GetEntityByIdAsync(request.Id, skipCache: true);

            after = await MapGeneralInformationAsync(after, request.GeneralInformation);
            after = MapIdentification(after, request.Identification);

            after.Address ??= new Address();
            after.Address.Current = await MapAddressInformationAsync(request.CurrentAddress);
            after.Address.HouseRegisteredAddress = await MapAddressInformationAsync(request.HouseRegisteredAddress);

            after.Occupation ??= new OccupationInformation();
            after.Occupation.CompanyAddress = await MapAddressInformationAsync(request.WorkAddress);
            after.Occupation = await MapOccupationAsync(after.Occupation, request.Occupation);

            after.Family ??= new FamilyInformation();
            after.Family = await UpdateFamilyInformationAsync(after.Family, request.Family);

            //after.Fatca = UpdateFatca(after.Fatca, request.Fatca);

            after.Hr02 = request.Hr02;
            after.Hr08 = request.Hr08;
            after.SpouseHr02 = request.SpouseHr02;
            after.SpouseHr08 = request.SpouseHr08;

            if (!string.IsNullOrWhiteSpace(request.MatiVerification))
            {
                after.MatiVerification ??= new MatiVerification();
                after.MatiVerification.LastUpdateDateTime = datetime;
                after.MatiVerification.Status = Enum.Parse<IdentityStatus>(request.MatiVerification, true);
            }

            if (!string.IsNullOrWhiteSpace(request.Dopa))
            {
                after.Dopa = UpdateVerificationStatus(after.Dopa, request.Dopa, request.Name);
            }

            if (!string.IsNullOrWhiteSpace(request.Led))
            {
                after.Led = UpdateVerificationStatus(after.Led, request.Led, request.Name);
            }

            if (!string.IsNullOrWhiteSpace(request.ComplyAdvantage))
            {
                after.ComplyAdvantage = UpdateVerificationStatus(after.ComplyAdvantage, request.ComplyAdvantage, request.Name);
            }

            if(request.DocumentVerificationStatus != null && after.NewForeignerRegister != null)
            {
                after.NewForeignerRegister.DocumentVerificationStatus = request.DocumentVerificationStatus.Value; 
            }

            after.AccreditedInvestorStatus = request.AccreditedInvestorStatus;
            after.AccreditedInvestorType = request.AccreditedInvestorType;

            var id = Guid.NewGuid().ToString("N");
            var changeRequest = new KycApplicationChangeRequest
            {
                Status = ChangeRequestStatus.Pending,
                CreatedDateTime = datetime,
                Id = id,
                LastUpdatedDateTime = datetime,
                UpdatedStatusBy = request.Name,
                RequestedBy = request.Name,
                PartitionKey = id,
                Before = before,
                After = after
            };

            await _changeRequestRepository.CreateEntityAsync(changeRequest);
            return new CreateKycApplicationChangeRequestCommandResult();
        }

        private async Task<KycApplication> MapGeneralInformationAsync(KycApplication app, GeneralInformationChangeRequest request)
        {
            if (request is null) return app;

            app.Title = await _titleRepository.GetEntityWithDescriptionAsync(request.TitleId, MasterDataType.Title, request.TitleDescription);
            app.FirstNameEnglish = request.FirstNameEnglish;
            app.MiddleNameEnglish = request.MiddleNameEnglish;
            app.LastNameEnglish = request.LastNameEnglish;
            app.FirstNameThai = request.FirstNameThai;
            app.MiddleNameThai = request.MiddleNameThai;
            app.LastNameThai = request.LastNameThai;
            app.EmailAddress = request.EmailAddress;
            app.DateOfBirth = _dateTimeProvider.Parse(request.DateOfBirth);
            app.Nationality = await _nationalityRepository.GetEntityByIdAsync(request.NationalityId, MasterDataType.Nationality);

            return app;
        }

        private KycApplication MapIdentification(KycApplication app, IdentificationChangeRequest request)
        {
            if (request is null) return app;

            var isThai = string.Equals(app.Nationality.English, "Thai", StringComparison.InvariantCultureIgnoreCase);
            if (isThai)
            {
                app.NationalIdCard ??= new NationalIdCard();
                app.NationalIdCard.IdCardNumber = request.Id;
                app.NationalIdCard.LaserId = request.LaserId;
                app.NationalIdCard.ExpiryDate = _dateTimeProvider.TryParse(request.DateOfExpiry, out var date) ? date : null;
            }
            else
            {
                app.Passport ??= new Passport();
                app.Passport.PassportNumber = request.Id;
                app.Passport.ThaiTaxId = request.ThaiTaxId;
                app.Passport.ExpiryDate = _dateTimeProvider.Parse(request.DateOfExpiry);
            }

            return app;
        }

        private static bool IsThaiInvestor(Domain.Models.Verification.MasterData.MasterData model) =>
            string.Equals(model.English, "Thailand", StringComparison.InvariantCultureIgnoreCase) ||
            string.Equals(model.English, "Thai", StringComparison.InvariantCultureIgnoreCase);

        private async Task<AddressInformation> MapAddressInformationAsync(AddressChangeRequest request)
        {
            if (request is null) return default;
            var result = new AddressInformation
            {
                Country = await _countryRepository.GetEntityByIdAsync(request.CountryId, nameof(MasterDataType.Country))
            };

            if (IsThaiInvestor(result.Country))
            {
                result.ThailandAddress = new ThailandAddress
                {
                    AddressNumber = request.AddressNumber,
                    Address1 = request.Address1,
                    Address2 = request.Address2,
                    Province = await _masterDataRepository.GetEntityByIdAsync(request.ProvinceId, MasterDataType.Province),
                    District = await _masterDataRepository.GetEntityByIdAsync(request.DistrictId, MasterDataType.District),
                    SubDistrict = await _subDistrictRepository.GetEntityByIdAsync(request.SubDistrictId, MasterDataType.SubDistrict)
                };
                return result;
            }

            result.ForeignAddress = new ForeignAddress
            {
                AddressNumber = request.AddressNumber,
                Address1 = request.Address1,
                Address2 = request.Address2,
                PostalCode = request.PostalCode,
                City = request.City,
                State = request.StateProvince
            };

            return result;
        }

        private async Task<OccupationInformation> MapOccupationAsync(OccupationInformation occ, OccupationChangeRequest request)
        {
            if (request is null) return occ;

            occ.Occupation = await _masterDataRepository.GetEntityWithDescriptionAsync(
                request.OccupationId,
                MasterDataType.Occupation,
                request.OccupationDescription);

            occ.BusinessType = await _masterDataRepository.GetEntityWithDescriptionAsync(
                request.BusinessTypeId,
                MasterDataType.BusinessType,
                request.BusinessTypeDescription);

            occ.JobTitle = await _masterDataRepository.GetEntityWithDescriptionAsync(
                request.JobTitleId,
                MasterDataType.JobTitle,
                request.JobTitleDescription);

            occ.InvestmentObjective = await _masterDataRepository.GetEntityWithDescriptionAsync(
                request.InvestmentObjectiveId,
                MasterDataType.InvestmentObjective,
                request.InvestmentObjectiveDescription);

            occ.CompanyName = request.CompanyName;

            occ.IncomeInformation ??= new IncomeInformation();
            occ.IncomeInformation.IncomeRange = await _masterDataRepository.GetEntityByIdAsync(request.IncomeRangeId,
                MasterDataType.IncomeRange);
            occ.IncomeInformation.SourceOfIncome = await _masterDataRepository.GetEntityWithDescriptionAsync(
                request.SourceOfIncomeId,
                MasterDataType.SourceOfIncome,
                request.SourceOfIncomeDescription);

            return occ;
        }

        private IdentityVerification UpdateVerificationStatus(IdentityVerification verification, string status, string updatedBy)
        {
            if (string.IsNullOrWhiteSpace(status)) return verification;

            verification ??= new IdentityVerification();
            verification.LastUpdateDateTime = _dateTimeProvider.UtcNow;
            verification.Status = Enum.Parse<IdentityStatus>(status, true);
            verification.Reasons ??= new List<Reason>();
            verification.Reasons.Add(new Reason
            {
                DateTime = _dateTimeProvider.UtcNow,
                Message = $"Manually updated by {updatedBy}"
            });
            return verification;
        }

        private async Task<FamilyInformation> UpdateFamilyInformationAsync(FamilyInformation family, FamilyChangeRequest request)
        {
            if (request is null) return family;

            if (request.Spouse is null)
            {
                family.IsMarried = false;
                family.Spouse = null;
            }
            else
            {
                family.IsMarried = true;
                family.Spouse ??= new Spouse();
                family.Spouse.FirstName = request.Spouse.FirstName;
                family.Spouse.MiddleName = request.Spouse.MiddleName;
                family.Spouse.LastName = request.Spouse.LastName;
                family.Spouse.IsRisk3Occupation = request.Spouse.IsRisk3Occupation;
                family.Spouse.Occupation = await _masterDataRepository.GetEntityWithDescriptionAsync(
                    request.Spouse.OccupationId,
                    MasterDataType.Occupation,
                    request.Spouse.OccupationDescription);

                family.Spouse.BusinessType = await _masterDataRepository.GetEntityWithDescriptionAsync(
                    request.Spouse.BusinessTypeId,
                    MasterDataType.BusinessType,
                    request.Spouse.BusinessTypeDescription);

                family.Spouse.JobTitle = await _masterDataRepository.GetEntityWithDescriptionAsync(
                    request.Spouse.JobTitleId,
                    MasterDataType.JobTitle,
                    request.Spouse.JobTitleDescription);

                family.Spouse.CompanyName = request.Spouse.CompanyName;
            }

            if (request.Pep is not null)
            {
                family.Pep ??= new Pep();
                family.Pep.Name = request.Pep.Name;
                family.Pep.IsPep = request.Pep.IsPep;
                family.Pep.Relationship = await _masterDataRepository.GetEntityWithDescriptionAsync(
                    request.Pep.RelationshipId,
                    MasterDataType.PepRelationship,
                    request.Pep.RelationshipDescription);
            }

            if (request.Aml is not null)
            {
                family.Aml ??= new Aml();
                family.Aml.IsAml = request.Aml.IsAml;
                family.Aml.Description = request.Aml.Description;
                family.Aml.Year = request.Aml.Year;
            }

            return family;
        }

        private static Fatca UpdateFatca(Fatca fatca, FatcaChangeRequest request)
        {
            if (request is null) return fatca;

            fatca ??= new Fatca();
            fatca.IsPermanentResident = request.IsPermanentResident;
            fatca.IsSurrenderedCitizenship = request.IsSurrenderedCitizenship;
            fatca.IsUsCitizen = request.IsUsCitizen;
            fatca.IsUsTaxPayer = request.IsUsTaxPayer;

            fatca.IsSurrenderCitizenshipVerified = request.IsSurrenderCitizenshipVerified;
            fatca.IsW8Verified = request.IsW8Verified;
            fatca.IsW9Verified = request.IsW9Verified;

            return fatca;
        }
    }
}
