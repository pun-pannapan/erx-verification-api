using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using ERX;
using ERX.Axis.Data;
using MediatR;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.KycOps.Commands.MapInvestorToKycApplicationCommand
{
    public class MapInvestorToKycApplicationCommand : IRequest<MapInvestorToKycApplicationCommandResult>
    {
        public List<Investor> Investors { get; set; }
    }

    internal class MapInvestorToKycApplicationCommandHandler : IRequestHandler<MapInvestorToKycApplicationCommand, MapInvestorToKycApplicationCommandResult>
    {
        private readonly ILogger _logger;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMasterDataRepository<TitleMasterData> _titleRepository;
        private readonly IMasterDataRepository<CountryMasterData> _countryRepository;
        private readonly IMasterDataRepository<NationalityMasterData> _nationalityRepository;
        private readonly IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> _masterDataRepository;
        private readonly IMasterDataRepository<SubDistrictMasterData> _subDistrictRepository;
        private readonly IReadOnlyDictionary<string, string> _nationalMapping = new Dictionary<string, string>
        {
            {"Martinique","Martiniquais"},
            {"Greece","Greek"},
            {"Cambodia","Cambodian"},
            {"Guatemala","Guatemalan"},
            {"Qatar","Qatari"},
            {"Ghana","Ghanaian"},
            {"Gabon","Gabones"},
            {"Guyana","Guyanese"},
            {"Guinea","Guinean"},
            {"Guinea-Bissau","Guinea-Bissau"},
            {"Grenada","Gresnadian"},
            {"South Korea","South Korean"},
            {"North Korea","North Korean"},
            {"Guernsey","Guernsey"},
            {"Gambia","Gambian"},
            {"Cote D’ Ivoire","Ivorian"},
            {"Democratic Republic of the Congo","Congolese"},
            {"Comoros","Comoran"},
            {"Costa Rica","Costa Rican"},
            {"Kazakhstan","Kazakhstani"},
            {"Kiribati","I-Kirbati"},
            {"Cuba","Cuban"},
            {"Kyrgyzstan","Kyrgyz"},
            {"Kuwait","Kuwaiti"},
            {"Kenya","Kenyan"},
            {"Cape Verde","Cabo Verdean"},
            {"Canada","Canadian"},
            {"Cameroon","Cameroonian"},
            {"Croatia","Croatian"},
            {"Colombia","Colombian"},
            {"Georgia","Georgian"},
            {"Jordan","Jordanian"},
            {"Jamaica","Jamaican"},
            {"Djibouti","Djiboutian"},
            {"China","Chinese"},
            {"Chad","Chadian"},
            {"Chile","Chilean"},
            {"Czech Republic","Czech"},
            {"San Marino","Sammarinese"},
            {"Samoa","Samoan"},
            {"Saudi Arabia","Saudi Arabian"},
            {"Zimbabwe","Zimbabwean"},
            {"Syria","Syrian"},
            {"Sudan","Sudanese"},
            {"Suriname","Surinamer"},
            {"Seychelles","Seychelles"},
            {"Saint Kitts And Nevis","Of Saint Kitts And Nevis"},
            {"Saint Lucia","Saint Lucian"},
            {"Saint Vincent And The Grenadines","Of Saint Vincent And The Grenadines"},
            {"Senegal","Senegalese"},
            {"Serbia","Serbia"},
            {"Sao Tome And Principe","Of Sao Tome And Principe"},
            {"Sierra Leone","Sierra Leonean"},
            {"Zambia","Zambian"},
            {"Somalia","Somali"},
            {"Cyprus","Cypriot"},
            {"Japan","Japanese"},
            {"Netherlands","Dutch"},
            {"Netherlands Antilles","Dutch Antillian"},
            {"Denmark","Danish/Dane"},
            {"Dominica","Dominican"},
            {"Trinidad And Tobago","Trinidadian"},
            {"Tonga","Tongan"},
            {"Timor-Leste","Timorese"},
            {"Turkey","Turkish"},
            {"Tunisia","Tunisian"},
            {"Tuvalu","Tuvaluan"},
            {"Turkmenistan","Turkmen"},
            {"Togo","Togolese"},
            {"Taiwan","Chinese Taipei"},
            {"Tajikistan","Tajikistani"},
            {"Tanzania","Tanzanian"},
            {"Thailand","Thai"},
            {"Vatican City","Vatican"},
            {"Norway","Norwegian"},
            {"Namibia","Namibian"},
            {"Nauru","Nauruan"},
            {"Nicaragua","Nicaraguan"},
            {"New Zealand","New Zealand(Er)"},
            {"Nepal","Nepalese"},
            {"Nigeria","Nigerian"},
            {"Niger","Nigerien"},
            {"Brazil","Brazilian"},
            {"Virgin Islands (British)","British Vergin Islander"},
            {"Brunei Darussalam","Bruneian"},
            {"Botswana","Botswana"},
            {"Bosnia And Herzegovina","Bosnian"},
            {"Bangladesh","Bangladeshi"},
            {"Bulgaria","Bulgarian"},
            {"Barbados","Barbadian"},
            {"Bahrain","Bahraini"},
            {"Bahamas","Bahamas"},
            {"Burundi","Burundian"},
            {"Burkina Faso","Burkinabe"},
            {"Benin","Beninese"},
            {"Belgium","Belgian"},
            {"Belarus","Belarusian"},
            {"Belize","Belize"},
            {"Bermuda","Bermudan"},
            {"Bolivia","Bolivian"},
            {"Pakistan","Pakistani"},
            {"Panama","Panamanian"},
            {"Papua New Guinea","Papua New Guinean"},
            {"Paraguay","Paraguayan"},
            {"Palau","Of Palau"},
            {"Peru","Peruvian"},
            {"Portugal","Portuguese"},
            {"Poland","Polish/Pole"},
            {"Myanmar","Burmese"},
            {"Fiji","Fijian"},
            {"Finland","Finnish"},
            {"Philippines","Philippine"},
            {"France","French"},
            {"Bhutan","Bhutanese"},
            {"Mongolia","Mongolian"},
            {"Montenegro","Montenegro"},
            {"Mauritius","Mauritian"},
            {"Mauritania","Mauritanian"},
            {"Moldova","Moldavian"},
            {"Malta","Maltese"},
            {"Maldives","Maldivian"},
            {"Republic of North Macedonia","Of The Former Yugoslav Republic Of Macedonia"},
            {"Madagascar","Malagasy"},
            {"Malawi","Malawian"},
            {"Mali","Malian"},
            {"Malaysia","Malaysian"},
            {"Mexico","Mexican"},
            {"Mozambique","Mozambican"},
            {"Monaco","Monacan"},
            {"Morocco","Moroccan"},
            {"Micronesia (Federated States Of)","Of The Federated States Of Micronesia"},
            {"Yugoslavia","Yugoslav"},
            {"Ukraine","Ukrainian"},
            {"Yemen","Yemeni"},
            {"Germany","German"},
            {"Rwanda","Rwandan"},
            {"Russian Federation","Russian"},
            {"Romania","Romanian"},
            {"Luxembourg","Luxembourgish"},
            {"Latvia","Latvian"},
            {"Lao People’S Democratic Republic","Laotian"},
            {"Liechtenstein","Liechtensteiner"},
            {"Lithuania","Lithuanian"},
            {"Libyan Arab Jamahiriya","Libyan"},
            {"Lesotho","Bosotho"},
            {"Lebanon","Lebanese"},
            {"Liberia","Liberian"},
            {"Vanuatu","Ni-Vanuatu"},
            {"Venezuela","Venezuelan"},
            {"Viet Nam","Vietnamese"},
            {"Sri Lanka","Sri Lankan"},
            {"Spain","Spanish/Spaniard"},
            {"Slovakia","Slovak"},
            {"Slovenia","Slovene"},
            {"Swaziland","Swazi"},
            {"Switzerland","Swiss"},
            {"Sweden","Swedish"},
            {"United Arab Emirates","Arab Emirates"},
            {"United Kingdom","British"},
            {"Singapore","Singaporean"},
            {"Cayman Islands","Christmas Island"},
            {"Solomon Islands","Of Solomon Islands"},
            {"Marshall Islands","Of The Marshall Islands"},
            {"United States","American"},
            {"Australia","Australian"},
            {"Austria","Austrian"},
            {"Andorra","Andorran"},
            {"Afghanistan","Afghan"},
            {"Azerbaijan","Azerbaijani"},
            {"Argentina","Argentine"},
            {"Armenia","Armenian"},
            {"Equatorial Guinea","Equatorial Guinean"},
            {"Italy","Italian"},
            {"India","Indian"},
            {"Indonesia","Indonesian"},
            {"Iraq","Iraqi"},
            {"Israel","Israeli"},
            {"Iran","Iranian"},
            {"Egypt","Egyptian"},
            {"Uzbekistan","Uzbek"},
            {"Uruguay","Uruguayan"},
            {"Uganda","Ugandan"},
            {"Ecuador","Ecuadorian"},
            {"Ethiopia","Ethiopian"},
            {"Eritrea","Eritrean"},
            {"El Salvador","Salvadoran"},
            {"Estonia","Estoneans"},
            {"Angola","Angolan"},
            {"Antigua And Barbuda","Of Antigua And Barbuda"},
            {"Central African Republic","Central African"},
            {"South Africa","South African"},
            {"Algeria","Algerian"},
            {"Albania","Albanian"},
            {"Oman","Omani"},
            {"Iceland","Icelander"},
            {"Ireland","Irish"},
            {"Hong Kong","Hong Kongese"},
            {"Honduras","Honduran"},
            {"Hungary","Hungarian"},
            {"Haiti","Haitian"},
            {"Antarctica","Antarctica"},
            {"Palestinian Territory, Occupied","Palestinian Territory, Occupied"},
            {"Panama Canal Zone","Panama Canal Zone"},
            {"East Timor","East Timor"},
            {"United States Minor Outlying Islands","United States Minor Outlying Islands"},
            {"Unclassified","Unclassified"},
            {"Saint Pierre And Miquelon","Saint-Pierrais Or Miquelonnais"},
            {"Wallis And Futuna Islands","Wallis And Futuna"},
            {"Faeroe Islands","Faroese"},
            {"New Caledonia","New Caledonian"},
            {"Saint-Martin","Saint-Martinoise"},
            {"Svalbard And Jan Mayen Islands","Svalbard"},
            {"American Samoa","American Samoan"},
            {"Northern Mariana Islands","Northern Marianan"},
            {"Reunion","Runionnais"},
            {"Cook Islands","Cook Island"},
            {"French Guiana","French Guianese"},
            {"French Polynesia","French Polynesian"},
            {"Mayotte","Mahoran"},
            {"Saint Helena","Saint Helenian"},
            {"Macau","Macanese"},
            {"Niue","Niuean"},
            {"South Georgia And South Sandwich Islands","South Georgia Or South Sandwich Islands"},
            {"French Southern Territories","French Southern Territories"},
            {"Guadeloupe","Guadeloupe"},
            {"Gibraltar","Gibraltar"},
            {"Norfolk Island","Norfolk Island"},
            {"Bonaire, Saint Eustatius And Saba","Bonaire"},
            {"Falkland Islands(Malvinas)","Falkland Island"},
            {"Aruba","Aruban"},
            {"Greenland","Greenlandic"},
            {"Puerto Rico","Puerto Rican"},
            {"Saint-Barthelemy","Barthlemois"},
            {"Heard And Mcdonald Islands","Heard Island Or Mcdonald Islands"},
            {"South Sudan","South Sudanese"},
            {"Virgin Islands (U.S.)","U.S. Virgin Island"},
            {"Montserrat","Montserratian"},
            {"Cocos (Keeling) Islands","Cocos Island"},
            {"Jersey","Channel Island"},
            {"Bouvet Island","Bouvet Island"},
            {"Tokelau","Tokelauan"},
            {"Pitcairn","Pitcairn Island"},
            {"Anguilla","Anguillan"},
            {"Turks And Caicos Islands","Turks And Caicos Island"}
        };

        private IReadOnlyDictionary<string, CountryMasterData> _countries;
        private IReadOnlyDictionary<string, NationalityMasterData> _nationalities;

        public MapInvestorToKycApplicationCommandHandler(
            ILogger logger,
            IDateTimeProvider dateTimeProvider,
            IMasterDataRepository<TitleMasterData> titleRepository,
            IMasterDataRepository<CountryMasterData> countryRepository,
            IMasterDataRepository<NationalityMasterData> nationalityRepository,
            IMasterDataRepository<Domain.Models.Verification.MasterData.MasterData> masterDataRepository,
            IMasterDataRepository<SubDistrictMasterData> subDistrictRepository)
        {
            _logger = logger;
            _dateTimeProvider = dateTimeProvider;
            _titleRepository = titleRepository;
            _countryRepository = countryRepository;
            _nationalityRepository = nationalityRepository;
            _masterDataRepository = masterDataRepository;
            _subDistrictRepository = subDistrictRepository;
        }

        public async Task<MapInvestorToKycApplicationCommandResult> Handle(MapInvestorToKycApplicationCommand request, CancellationToken cancellationToken)
        {
            if (!request.Investors.Any())
                return new MapInvestorToKycApplicationCommandResult
                {
                    Applications = new List<KycApplication>()
                };

            _countries = await InitializeMasterDataAsync(_countryRepository, e => e.Type == MasterDataType.Country && e.IsAllowed);
            _nationalities = await InitializeMasterDataAsync(_nationalityRepository, e => e.Type == MasterDataType.Nationality);
            var incomeRanges = await InitializeMasterDataAsync(_masterDataRepository, e => e.Type == MasterDataType.IncomeRange);
            var educationLevel = await InitializeMasterDataAsync(_masterDataRepository, e => e.Type == MasterDataType.EducationLevel);
            var titles = await GetTitlesAsync();
            var datetime = _dateTimeProvider.UtcNow;
            var applications =
                (from i in request.Investors
                 let phone = i.PhoneNumbers?.FirstOrDefault()
                 let email = i.EmailAddresses.FirstOrDefault(e => e.IsPrimary)?.Address ??
                             i.EmailAddresses.FirstOrDefault()?.Address
                 let title = string.IsNullOrWhiteSpace(i.NamePrefix)
                     ? default
                     : titles.TryGetValue(i.NamePrefix.Replace(".", string.Empty), out var t)
                         ? t
                         : default
                 let isThaiInvestor =
                     string.Equals(i.Nationality, "Thailand", StringComparison.InvariantCultureIgnoreCase)
                 let sourceOfIncomeCountry = string.IsNullOrWhiteSpace(i.CountrySourceOfIncome.CountryName)
                     ? default
                     : _countries.TryGetValue(i.CountrySourceOfIncome.CountryName.Trim().ToLowerInvariant(),
                         out var s)
                         ? s
                         : default
                 let incomeRange = string.IsNullOrWhiteSpace(i.IncomePerMonth)
                     ? default
                     : incomeRanges.TryGetValue(i.IncomePerMonth.Trim().ToLowerInvariant(), out var r)
                         ? r
                         : default
                 let education = string.IsNullOrWhiteSpace(i.Education)
                     ? default
                     : educationLevel.TryGetValue(i.Education.Trim().ToLowerInvariant(), out var e)
                         ? e
                         : default
                 select new
                 {
                     isThaiInvestor,
                     CurrentAddress = i.HomeAddress,
                     HouseRegisteredAddress = i.OtherAddress,
                     WorkAddress = i.BusinessAddress,
                     i.SourceOfIncome,
                     SourceOfIncomeDescription = i.SourceOfIncomeDesc,
                     i.InvestmentObjective,
                     i.InvestmentObjectiveDescription,
                     PepRelationship = i.PoliticalExposedPerson?.Relationship,
                     PepRelationshipDescription = i.PoliticalExposedPerson?.RelationshipDescription,
                     i.Occupation,
                     i.OccupationDescription,
                     i.BusinessType,
                     i.BusinessTypeDescription,
                     i.JobTitle,
                     i.JobTitleDescription,
                     SpouseOccupation = i.SpouseContact?.Occupation,
                     SpouseOccupationDescription = i.SpouseContact?.OccupationDescription,
                     SpouseBusinessType = i.SpouseContact?.BusinessType,
                     SpouseBusinessTypeDescription = i.SpouseContact?.BusinessTypeDescription,
                     SpouseJobTitle = i.SpouseContact?.JobTitle,
                     SpouseJobTitleDescription = i.SpouseContact?.JobTitleDescription,
                     Application = new KycApplication
                     {
                         Investor = i,
                         IsRenewKyc = true,

                         // post process
                         // Renew KYC Mati and CA are not required, set Completed as a default value
                         RiskLevel3 = null,
                         MatiVerification = new MatiVerification
                         {
                             Status = IdentityStatus.Completed,
                             LastUpdateDateTime = datetime,
                             References = new List<MatiReference>()
                         },
                         Dopa = null,
                         Led = null,
                         ComplyAdvantage = new IdentityVerification
                         {
                             Status = IdentityStatus.Completed,
                             LastUpdateDateTime = datetime,
                             Reasons = new List<Reason> { new() { DateTime = datetime, Message = "Renew KYC - CA not required" } }
                         },
                         RejectReason = null,
                         Address = null,

                         // to be updated
                         NationalIdCard = null,
                         Passport = null,
                         SubmittedDateTime = null,
                         SuitabilityTest = null,

                         Id = Guid.NewGuid().ToString("N"),
                         EmailAddress = email,
                         InvestorId = Uuid.Parse(i.Id).ToGuid().ToString("N"),
                         MobilePhone = phone?.Text,
                         LastUpdateDateTime = datetime,
                         CreatedDateTime = datetime,
                         State = KycState.NotStarted,
                         OktaId = i.OktaId,
                         FirstNameEnglish = i.GivenName,
                         MiddleNameEnglish = i.AdditionalName,
                         LastNameEnglish = i.FamilyName,
                         FirstNameThai = i.ThailandIdCardName,
                         MiddleNameThai = null,
                         LastNameThai = i.ThailandIdCardLastName,
                         IsXdInvestor = i.IsSedInvestor,
                         SelfieReferenceId = $"{i.Id}/{i.SelfieFileReferenceId}",
                         DateOfBirth = i.DateOfBirth!.Value.UtcDateTime,
                         Fatca = null,
                         /*
                         Fatca = new Fatca
                         {
                             IsPermanentResident = i.FatcaQuestions.IsHolderOfUsPermanentResidence,
                             IsUsCitizen = i.FatcaQuestions.IsUsCitizen,
                             IsUsTaxPayer = i.FatcaQuestions.HasToPayUsTax,
                             IsSurrenderedCitizenship = i.FatcaQuestions.WasBornInUsa,
                             IsW9Verified = i.FatcaQuestions.IsW9FormVerified,
                             IsW8Verified = i.FatcaQuestions.IsW8FormVerified,
                             IsSurrenderCitizenshipVerified = i.FatcaQuestions.IsFatcaFormDS4083Verified,
                             W8BenReferenceId = string.IsNullOrWhiteSpace(i.FatcaQuestions?.W8Form?.Uri)
                                 ? default
                                 : $"{i.Id}/{i.FatcaQuestions.W8Form.Uri}",
                             W9ReferenceId = string.IsNullOrWhiteSpace(i.FatcaQuestions?.W9Form?.Uri)
                                 ? default
                                 : $"{i.Id}/{i.FatcaQuestions.W9Form.Uri}",
                             SurrenderCitizenshipReferenceId =
                                 string.IsNullOrWhiteSpace(i.FatcaQuestions?.FatcaFormDs4083?.Uri)
                                     ? default
                                     : $"{i.Id}/{i.FatcaQuestions.FatcaFormDs4083.Uri}"
                         },
                         */
                         Title = title,
                         InvestorType = i.InvestorType.ToString(),
                         Nationality = GetNationalityByCountry(i.Nationality),
                         Family = new FamilyInformation
                         {
                             Pep = new Pep
                             {
                                 IsPep = i.IsPoliticallyExposed ?? false,
                                 Name = i.PoliticalExposedPerson?.Name,
                                 Relationship = null
                             },
                             Aml = new Aml
                             {
                                 IsAml = i.IsInvolvedInAntiMoneyLaundering ?? false,
                                 Description = i.AntiMoneyLaunderingTitle,
                                 Year = i.AntiMoneyLaunderingYear
                             },
                             IsUltimateBeneficialOwner = i.IsUltimateBeneficialOwner ?? false,
                             IsMarried = i.SpouseContact is not null &&
                                         !string.IsNullOrWhiteSpace(i.SpouseContact.GivenName),
                             Spouse = i.SpouseContact is null || string.IsNullOrWhiteSpace(i.SpouseContact.GivenName)
                                 ? default
                                 : new Spouse
                                 {
                                     FirstName = i.SpouseContact.GivenName,
                                     MiddleName = i.SpouseContact.AdditionalName,
                                     LastName = i.SpouseContact.FamilyName,
                                     IsRisk3Occupation = i.SpouseContact?.IsOccupationInList ?? false,
                                     CompanyName = i.SpouseContact?.CompanyName,
                                     Occupation = null,
                                     BusinessType = null,
                                     JobTitle = null
                                 }
                         },
                         IsAcceptedTermsAndConditions = i.LastAcceptedTermsAndConditions.HasValue,
                         AcceptedTermsAndConditionsDateTime = i.LastAcceptedTermsAndConditions?.UtcDateTime ?? DateTime.MinValue,
                         IsInvestorUpdated = false,
                         AccreditedInvestorType = i.AccreditedInvestorType,
                         AccreditedInvestorStatus = string.IsNullOrEmpty(i.AccreditedInvestorType)
                             ? IdentityStatus.NotRequired
                             : IdentityStatus.Completed,
                         Occupation = new OccupationInformation
                         {
                             CompanyName = i.CompanyName,
                             EducationLevel = education,
                             CompanyAddress = null,
                             InvestmentObjective = null,
                             IncomeInformation = new IncomeInformation
                             {
                                 Country = sourceOfIncomeCountry,
                                 IncomeRange = incomeRange,
                                 SourceOfIncome = null
                             },
                             Occupation = null,
                             BusinessType = null,
                             JobTitle = null
                         }
                     }
                 }).ToList();

            var sourceOfIncomes = await InitializeMasterDataAsync(_masterDataRepository, e => e.Type == MasterDataType.SourceOfIncome);
            var investmentObjectives = await InitializeMasterDataAsync(_masterDataRepository, e => e.Type == MasterDataType.InvestmentObjective);
            var pepRelationship = await InitializeMasterDataAsync(_masterDataRepository, e => e.Type == MasterDataType.PepRelationship);

            foreach (var app in applications)
            {
                app.Application.Address = new Address
                {
                    Current = await MapAddressInformationAsync(app.CurrentAddress),
                    HouseRegisteredAddress = await MapAddressInformationAsync(app.HouseRegisteredAddress)
                };

                app.Application.Occupation.CompanyAddress = await MapAddressInformationAsync(app.WorkAddress);

                if (!string.IsNullOrWhiteSpace(app.PepRelationship) && pepRelationship.TryGetValue(app.PepRelationship.ToLowerInvariant(), out var p))
                {
                    app.Application.Family.Pep.Relationship =
                        await _masterDataRepository.GetEntityWithDescriptionAsync(p.Id, MasterDataType.PepRelationship,
                            app.PepRelationshipDescription);
                }

                if (!string.IsNullOrWhiteSpace(app.SourceOfIncome) && sourceOfIncomes.TryGetValue(app.SourceOfIncome.ToLowerInvariant(), out var s))
                {
                    app.Application.Occupation.IncomeInformation.SourceOfIncome =
                        await _masterDataRepository.GetEntityWithDescriptionAsync(s.Id, MasterDataType.SourceOfIncome,
                            app.SourceOfIncomeDescription);
                }

                if (!string.IsNullOrWhiteSpace(app.InvestmentObjective) && investmentObjectives.TryGetValue(app.InvestmentObjective.ToLowerInvariant(), out var i))
                {
                    app.Application.Occupation.InvestmentObjective =
                        await _masterDataRepository.GetEntityWithDescriptionAsync(i.Id, MasterDataType.InvestmentObjective,
                            app.InvestmentObjectiveDescription);
                }

                if (app.Application.Family.Spouse is not null)
                {
                    app.Application.Family.Spouse.Occupation = await MapOccupationAsync(app.SpouseOccupation, app.SpouseOccupationDescription);
                    app.Application.Family.Spouse.BusinessType = await MapOccupationAsync(
                        app.Application.Family.Spouse.Occupation?.Id,
                        app.SpouseBusinessType,
                        app.SpouseBusinessTypeDescription,
                        MasterDataType.BusinessType);
                    app.Application.Family.Spouse.JobTitle = await MapOccupationAsync(
                        app.Application.Family.Spouse.BusinessType?.Id,
                        app.SpouseJobTitle,
                        app.SpouseJobTitleDescription,
                        MasterDataType.JobTitle);
                }

                app.Application.Occupation.Occupation = await MapOccupationAsync(app.Occupation, app.OccupationDescription);
                app.Application.Occupation.BusinessType = await MapOccupationAsync(
                    app.Application.Occupation.Occupation?.Id,
                    app.BusinessType,
                    app.BusinessTypeDescription,
                    MasterDataType.BusinessType);
                app.Application.Occupation.JobTitle = await MapOccupationAsync(
                    app.Application.Occupation.BusinessType?.Id,
                    app.JobTitle,
                    app.JobTitleDescription,
                    MasterDataType.JobTitle);
            }

            return new MapInvestorToKycApplicationCommandResult
            {
                Applications = applications.Select(e => e.Application).ToList()
            };
        }

        private async Task<Dictionary<string, MasterDataWithDescription>> GetTitlesAsync()
        {
            var results = new Dictionary<string, MasterDataWithDescription>();
            var titles = await _titleRepository.QueryDefinitionAsync(e =>
                e.Where(f => f.Type == MasterDataType.Title && !f.IsDeleted && f.TitleType == TitleType.Person));
            foreach (var title in titles)
            {
                var t = await _titleRepository.GetEntityWithDescriptionAsync(title.Id, MasterDataType.Title, string.Empty);
                results.Add(title.Thai, t);
                results.Add(title.English, t);
            }

            return results;
        }

        private async Task<Dictionary<string, T>> InitializeMasterDataAsync<T>(IRepository<T> repository, Expression<Func<T, bool>> predicate) where T : Domain.Models.Verification.MasterData.MasterData
        {
            var results = new Dictionary<string, T>();
            var data = await repository.QueryDefinitionAsync(e => e.Where(predicate));
            foreach (var d in data)
            {
                if (!results.TryAdd(d.Thai, d))
                {
                    _logger.Warning("{Key} already existed", d.Thai);
                }

                if (!results.TryAdd(d.English.ToLowerInvariant(), d))
                {
                    _logger.Warning("{Key} already existed", d.Thai);
                }
            }

            return results;
        }

        private NationalityMasterData GetNationalityByCountry(string country)
        {
            if (string.IsNullOrWhiteSpace(country)) return default;
            return
                _nationalMapping.TryGetValue(country, out var nationality)
                    ? _nationalities.TryGetValue(nationality.ToLowerInvariant(), out var n)
                        ? n
                        : default
                    : _nationalities.TryGetValue(country.ToLowerInvariant(), out var c)
                        ? c
                        : default;
        }

        private async Task<AddressInformation> MapAddressInformationAsync(PostalAddress address)
        {
            if (address is null) return default;

            var addressInformation = new AddressInformation
            {
                Country = _countries.TryGetValue(address.Country.CountryName.Trim().ToLowerInvariant(), out var c) ? c : default
            };

            if (addressInformation.Country is null) return default;

            if (addressInformation.Country.IsThailand)
            {
                var province = await _masterDataRepository.GetEntityByNameAsync(address.Region.Trim(), MasterDataType.Province);
                Domain.Models.Verification.MasterData.MasterData district = null;
                SubDistrictMasterData subDistrict = null;

                if (province is not null)
                {
                    var districts = await _masterDataRepository.GetChildrenAsync(province.Id, MasterDataType.District);
                    district = districts.FirstOrDefault(e => e.English.ToLowerInvariant().Trim() == address.City.ToLowerInvariant().Trim()) ??
                               districts.FirstOrDefault(e => e.Thai.ToLowerInvariant().Trim() == address.City.ToLowerInvariant().Trim());
                }

                if (district is not null)
                {
                    var subDistricts = await _subDistrictRepository.GetChildrenAsync(district.Id, MasterDataType.SubDistrict);
                    subDistrict = subDistricts.FirstOrDefault(e => e.English.ToLowerInvariant().Trim() == address.Subregion?.ToLowerInvariant().Trim()) ??
                                  subDistricts.FirstOrDefault(e => e.Thai.ToLowerInvariant().Trim() == address.Subregion?.ToLowerInvariant().Trim());
                }

                addressInformation.ThailandAddress = new ThailandAddress
                {
                    AddressNumber = address.Housename,
                    Address1 = address.Street,
                    Address2 = address.Neighborhood,
                    Province = province,
                    District = district,
                    SubDistrict = subDistrict
                };
            }
            else
            {
                addressInformation.ForeignAddress = new ForeignAddress
                {
                    AddressNumber = address.Housename,
                    Address1 = address.Street,
                    Address2 = address.Neighborhood,
                    State = address.Region,
                    City = address.City,
                    PostalCode = address.PostalCode
                };
            }

            return addressInformation;
        }

        private async Task<MasterDataWithDescription> MapOccupationAsync(string occupation, string occupationDescription)
        {
            if (string.IsNullOrWhiteSpace(occupation)) return default;
            var occ = await _masterDataRepository.GetEntityByNameAsync(occupation, MasterDataType.Occupation);
            if (occ is null) return default;
            return await _masterDataRepository.GetEntityWithDescriptionAsync(occ.Id, MasterDataType.Occupation,
                occupationDescription);
        }

        private async Task<MasterDataWithDescription> MapOccupationAsync(string parentId, string type, string description, MasterDataType dataType)
        {
            if (string.IsNullOrWhiteSpace(parentId) || string.IsNullOrWhiteSpace(type)) return default;
            var businessTypes = await _masterDataRepository.GetChildrenAsync(parentId, dataType);

            var bs = businessTypes?.FirstOrDefault(e =>
                string.Equals(e.English.ToLowerInvariant(), type, StringComparison.InvariantCultureIgnoreCase) ||
                string.Equals(e.Thai, type));

            if (bs is null) return default;
            return await _masterDataRepository.GetEntityWithDescriptionAsync(bs.Id, dataType, description);
        }
    }
}
