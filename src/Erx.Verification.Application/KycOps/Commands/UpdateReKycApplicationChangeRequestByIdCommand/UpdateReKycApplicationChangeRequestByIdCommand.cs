using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.KycOps.Commands.CreateKycApplicationChangeRequestCommand;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using Erx.Verification.Domain.QueueObjects;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.UpdateReKycApplicationChangeRequestByIdCommand
{
    public class UpdateReKycApplicationChangeRequestByIdCommand : AzureAdHttpContextRequest, IRequest<UpdateReKycApplicationChangeRequestByIdCommandResult>
    {
        public string Id { get; set; }
        public string TitleId { get; set; }
        public string TitleDescription { get; set; }
        public string FirstNameEnglish { get; set; }
        public string MiddleNameEnglish { get; set; }
        public string LastNameEnglish { get; set; }
        public string FirstNameThai { get; set; }
        public string MiddleNameThai { get; set; }
        public string LastNameThai { get; set; }
        public string ThailandIdCardNumber { get; set; }
        public string LaserId { get; set; }
        public string DateOfExpiry { get; set; }
        public string PassportNumber { get; set; }
        public bool IsMarried { get; set; }
        public bool? IsHr02 { get; set; }
        public bool? IsHr08 { get; set; }
        public bool? IsSpouseHr02 { get; set; }
        public bool? IsSpouseHr08 { get; set; }
        public SpouseChangeRequest Spouse { get; set; }
        public FatcaChangeRequest Fatca { get; set; }
        public PepChangeRequest Pep { get; set; }
        public AmlChangeRequest Aml { get; set; }
        public OccupationChangeRequest Occupation { get; set; }
        public AddressChangeRequest CurrentAddress { get; set; }
        public AddressChangeRequest WorkAddress { get; set; }
        public AddressChangeRequest HouseRegisteredAddress { get; set; }
        public IdentityStatus Mati { get; set; }
        public IdentityStatus Led { get; set; }
        public IdentityStatus Dopa { get; set; }
        public IdentityStatus ComplyAdvantage { get; set; }
    }

    internal class UpdateReKycApplicationChangeRequestByIdCommandHandler :
        IRequestHandler<UpdateReKycApplicationChangeRequestByIdCommand, UpdateReKycApplicationChangeRequestByIdCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _kycRepository;
        private readonly IExchangeRepository<InvestorV2> _exchangeRepository;
        private readonly IMasterDataRepository<TitleMasterData> _titleRepository;
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _masterDataRepository;
        private readonly IBackgroundQueueService<IdentityCheckModel> _identityCheckService;
        private readonly IMasterDataRepository<CountryMasterData> _countryRepository;
        private readonly IMasterDataRepository<SubDistrictMasterData> _subDistrictRepository;
        private readonly IDateTimeProvider _dateTimeProvider;

        public UpdateReKycApplicationChangeRequestByIdCommandHandler(
            IVerificationRepository<KycApplication> kycRepository,
            IExchangeRepository<InvestorV2> exchangeRepository,
            IMasterDataRepository<TitleMasterData> titleRepository,
            IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> masterDataRepository,
            IBackgroundQueueService<IdentityCheckModel> identityCheckService,
            IMasterDataRepository<CountryMasterData> countryRepository,
            IMasterDataRepository<SubDistrictMasterData> subDistrictRepository,
            IDateTimeProvider dateTimeProvider)
        {
            _kycRepository = kycRepository;
            _titleRepository = titleRepository;
            _exchangeRepository = exchangeRepository;
            _masterDataRepository = masterDataRepository;
            _identityCheckService = identityCheckService;
            _countryRepository = countryRepository;
            _subDistrictRepository = subDistrictRepository;
            _dateTimeProvider = dateTimeProvider;
        }

        public async Task<UpdateReKycApplicationChangeRequestByIdCommandResult> Handle(UpdateReKycApplicationChangeRequestByIdCommand request, CancellationToken cancellationToken)
        {
            var app = await _kycRepository.GetEntityByIdAsync(request.Id, skipCache: true);
            var investor = (await _exchangeRepository.QueryAsync(x => x.OktaId == app?.OktaId)).FirstOrDefault();
            app.Title = await _titleRepository.GetEntityWithDescriptionAsync(request.TitleId, MasterDataType.Title, request.TitleDescription);
            app.FirstNameEnglish = request.FirstNameEnglish;
            app.MiddleNameEnglish = request.MiddleNameEnglish;
            app.LastNameEnglish = request.LastNameEnglish;
            app.FirstNameThai = request.FirstNameThai;
            app.MiddleNameThai = request.MiddleNameThai;
            app.LastNameThai = request.LastNameThai;

            switch (app.Nationality.IsThai)
            {
                case true when app.NationalIdCard is not null:
                    app.NationalIdCard.IdCardNumber = request.ThailandIdCardNumber;
                    app.NationalIdCard.LaserId = request.LaserId;
                    app.NationalIdCard.ExpiryDate = _dateTimeProvider.Parse(request.DateOfExpiry);
                    break;
                case true:
                    app.NationalIdCard = new NationalIdCard
                    {
                        IdCardNumber = request.ThailandIdCardNumber,
                        LaserId = request.LaserId,
                        ExpiryDate = _dateTimeProvider.Parse(request.DateOfExpiry)
                    };
                    break;
                case false when app.Passport is not null:
                    app.Passport.PassportNumber = request.PassportNumber;
                    app.Passport.ExpiryDate = _dateTimeProvider.Parse(request.DateOfExpiry);
                    break;
                case false:
                    app.Passport = new Passport
                    {
                        PassportNumber = request.PassportNumber,
                        ExpiryDate = _dateTimeProvider.Parse(request.DateOfExpiry)
                    };
                    break;
            }

            app.Family ??= new FamilyInformation();
            app.Family.IsMarried = request.IsMarried;
            if (!request.IsMarried)
            {
                app.Family.Spouse = null;
            }

            if (request.Spouse is not null)
            {
                app.Family.Spouse ??= new Spouse();
                app.Family.Spouse.FirstName = request.Spouse.FirstName;
                app.Family.Spouse.MiddleName = request.Spouse.MiddleName;
                app.Family.Spouse.LastName = request.Spouse.LastName;
                app.Family.Spouse.IsRisk3Occupation = request.Spouse.IsRisk3Occupation;
                app.Family.Spouse.CompanyName = request.Spouse.CompanyName;
                if (request.Spouse.IsRisk3Occupation)
                {
                    app.Family.Spouse.Occupation = await _masterDataRepository.GetEntityWithDescriptionAsync(
                        request.Spouse.OccupationId,
                        MasterDataType.Occupation,
                        request.Spouse.OccupationDescription);

                    app.Family.Spouse.BusinessType = await _masterDataRepository.GetEntityWithDescriptionAsync(
                        request.Spouse.BusinessTypeId,
                        MasterDataType.BusinessType,
                        request.Spouse.BusinessTypeDescription);

                    app.Family.Spouse.JobTitle = await _masterDataRepository.GetEntityWithDescriptionAsync(
                        request.Spouse.JobTitleId,
                        MasterDataType.JobTitle,
                        request.Spouse.JobTitleDescription);
                }
            }

            if (request.Occupation is not null)
            {
                app.Occupation ??= new OccupationInformation();
                app.Occupation.Occupation = await _masterDataRepository.GetEntityWithDescriptionAsync(
                    request.Occupation.OccupationId,
                    MasterDataType.Occupation,
                    request.Occupation.OccupationDescription);

                app.Occupation.BusinessType = await _masterDataRepository.GetEntityWithDescriptionAsync(
                    request.Occupation.BusinessTypeId,
                    MasterDataType.BusinessType,
                    request.Occupation.BusinessTypeDescription);

                app.Occupation.JobTitle = await _masterDataRepository.GetEntityWithDescriptionAsync(
                    request.Occupation.JobTitleId,
                    MasterDataType.JobTitle,
                    request.Occupation.JobTitleDescription);

                app.Occupation.CompanyName = request.Occupation.CompanyName;
            }

            if (request.WorkAddress is not null)
            {
                app.Occupation ??= new OccupationInformation();
                app.Occupation.CompanyAddress = await MapAddressInformationAsync(request.WorkAddress);
            }

            if (request.CurrentAddress is not null)
            {
                app.Address ??= new Address();
                app.Address.Current = await MapAddressInformationAsync(request.CurrentAddress);
            }

            if (request.HouseRegisteredAddress is not null)
            {
                app.Address ??= new Address();
                app.Address.HouseRegisteredAddress = await MapAddressInformationAsync(request.HouseRegisteredAddress);
            }
            /*
            if (request.Fatca is not null)
            {
                app.Fatca ??= new Fatca();
                app.Fatca.IsPermanentResident = request.Fatca.IsPermanentResident;
                app.Fatca.IsSurrenderedCitizenship = request.Fatca.IsSurrenderedCitizenship;
                app.Fatca.IsUsCitizen = request.Fatca.IsUsCitizen;
                app.Fatca.IsUsTaxPayer = request.Fatca.IsUsTaxPayer;
                app.Fatca.IsW9Verified = request.Fatca.IsW9Verified;
                app.Fatca.IsW8Verified = request.Fatca.IsW8Verified;
                app.Fatca.IsSurrenderCitizenshipVerified = request.Fatca.IsSurrenderCitizenshipVerified;
            }
            */
            if (request.Pep is not null)
            {
                app.Family.Pep ??= new Pep();
                app.Family.Pep.IsPep = request.Pep.IsPep;
                app.Family.Pep.Name = request.Pep.Name;
                app.Family.Pep.Relationship = await _masterDataRepository.GetEntityWithDescriptionAsync(
                    request.Pep.RelationshipId,
                    MasterDataType.PepRelationship,
                    request.Pep.RelationshipDescription);
            }

            if (request.Aml is not null)
            {
                app.Family.Aml ??= new Aml();
                app.Family.Aml.IsAml = request.Aml.IsAml;
                app.Family.Aml.Year = request.Aml.Year;
                app.Family.Aml.Description = request.Aml.Description;
            }

            app.MatiVerification ??= new MatiVerification();
            app.MatiVerification.Status = request.Mati;

            app.Led ??= new IdentityVerification();
            app.Led.Status = request.Led;

            app.Dopa ??= new IdentityVerification();
            app.Dopa.Status = request.Dopa;

            app.ComplyAdvantage ??= new IdentityVerification();
            app.ComplyAdvantage.Status = request.ComplyAdvantage;
            app.LastUpdatedBy = request.Name;

            app.Hr02 = request.IsHr02;
            app.Hr08 = request.IsHr08;
            app.SpouseHr02 = request.IsSpouseHr02;
            app.SpouseHr08 = request.IsSpouseHr08;

            if (investor is not null)
            {
                if (app.CurrentVerificationLevel is not null)
                {
                    investor.ApexPrimaryAccountVerificationLevel = app.CurrentVerificationLevel;
                }
                if (app?.KnowledgeTest != null)
                {
                    investor.KnowledgeTest = app.KnowledgeTest;
                }
                await _exchangeRepository.UpdateEntityAsync(investor);
            }

            //else
            //{
            //    KnowledgeTest knowledgeTest = new KnowledgeTest
            //    {
            //        Status = KnowledgeTestStatus.Completed,
            //        LastUpdateDateTime = _dateTimeProvider.UtcNow,
            //        IsKnowledgeTestCompleted = true,
            //    };
            //    investor.KnowledgeTest = knowledgeTest;
            //    app.KnowledgeTest = knowledgeTest;
            //}
            await _kycRepository.UpdateEntityAsync(app);
            await _identityCheckService.EnqueueAsync(
                new IdentityCheckModel
                {
                    ApplicationId = app.Id
                },
                cancellationToken);

            return new UpdateReKycApplicationChangeRequestByIdCommandResult();
        }

        private async Task<AddressInformation> MapAddressInformationAsync(AddressChangeRequest request)
        {
            if (request is null) return default;
            var result = new AddressInformation
            {
                Country = await _countryRepository.GetEntityByIdAsync(request.CountryId, nameof(MasterDataType.Country))
            };

            if (result.Country.IsThailand)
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
    }
}
