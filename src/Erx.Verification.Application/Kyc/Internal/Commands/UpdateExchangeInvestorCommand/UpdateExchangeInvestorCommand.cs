using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using ERX;
using ERX.Axis.Data;
using ERX.Axis.Data.Entities;
using MediatR;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using ApproveStatus = Erx.Verification.Domain.Models.Verification.Kyc.ApproveStatus;
using Investor = Erx.Verification.Domain.Models.Exchange.Investor;
using Passport = ERX.Axis.Data.Passport;
using SuitabilityTest = ERX.Axis.Data.SuitabilityTest;

namespace Erx.Verification.Application.Kyc.Internal.Commands.UpdateExchangeInvestorCommand
{
    public class UpdateExchangeInvestorCommand : IRequest<UpdateExchangeInvestorCommandResult>
    {
        public KycApplication Application { get; set; }
    }

    internal class UpdateExchangeInvestorCommandHandler : IRequestHandler<UpdateExchangeInvestorCommand, UpdateExchangeInvestorCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _applicationRepository;
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly ISecService _secService;
        private readonly IApexService _apexService;
        private readonly IEmailService _emailService;
        private readonly ILogger _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private Dictionary<string, string> _nationalMapping = new Dictionary<string, string>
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

        public UpdateExchangeInvestorCommandHandler(
            IVerificationRepository<KycApplication> applicationRepository,
            IExchangeRepository<Investor> investorRepository,
            IDateTimeProvider dateTimeProvider,
            ISecService secService,
            IApexService apexService,
            IEmailService emailService,
            IHttpClientFactory httpClientFactory,
            ILogger logger
        )
        {
            _applicationRepository = applicationRepository;
            _investorRepository = investorRepository;
            _dateTimeProvider = dateTimeProvider;
            _secService = secService;
            _apexService = apexService;
            _emailService = emailService;
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        public async Task<UpdateExchangeInvestorCommandResult> Handle(UpdateExchangeInvestorCommand request, CancellationToken cancellationToken)
        {
            _logger.Information("start UpdateExchangeInvestorCommandHandler");
            _nationalMapping = _nationalMapping.ToDictionary(k => k.Value, v => v.Key);

            var datetime = _dateTimeProvider.UtcNow;
            request.Application.ApprovedDateTime = GetApproveDateTime(datetime, request.Application);

            if (!await UpdateInvestorAsync(request.Application, datetime))
            {
                return default;
            }

            var id = Uuid.Parse(Guid.Parse(request.Application.InvestorId)).ToString();
            await _secService.UpdateCustomerDataAsync(id);
            await _secService.UpdateIdentityAsync(id);

            //await CreateApexAccountAsync(request.Application.EmailAddress, request.Application.OktaId);
            await CreateApexAccountAsync(request.Application);

            var fullName = $"{request.Application.FirstNameEnglish} {request.Application.MiddleNameEnglish} {request.Application.LastNameEnglish}".Replace("  ", " ");
            if (!request.Application.IsRenewKyc)
            {
                await _emailService.SendIdentityVerificationSuccessAsync(request.Application.EmailAddress, fullName);
            }

            request.Application.State = KycState.Completed;
            request.Application.IsInvestorUpdated = true;

            // Renew KYC
            if (request.Application.IsRenewKyc)
            {
                if (request.Application.RiskUpdateApprove.Approve1 is null &&
                    request.Application.RiskUpdateApprove.Approve2 is null)
                {
                    request.Application.RiskDate = datetime;
                    request.Application.ApprovedDateTime = datetime;
                }
                else if (request.Application.RiskUpdateApprove.Approve2 is not null &&
                         request.Application.RiskUpdateApprove.Approve2.Status == ApproveStatus.Approved)
                {
                    request.Application.RiskDate = request.Application.RiskUpdateApprove.Approve2.DateTime;
                    request.Application.ApprovedDateTime = request.Application.RiskUpdateApprove.Approve2.DateTime;
                }
            }
            // New KYC
            else
            {
                // Risk level 3
                if (request.Application.RiskLevel3.RiskLevel == 3)
                {
                    var riskLevel3Approve2 = request.Application?.RiskLevel3?.Approves.LastOrDefault();
                    if (riskLevel3Approve2 is not null && riskLevel3Approve2.Status == ApproveStatus.Approved)
                    {
                        request.Application.RiskDate = riskLevel3Approve2.DateTime;
                        request.Application.ApprovedDateTime = riskLevel3Approve2.DateTime;
                    }
                }
                // Non Risk 3
                else
                {
                    request.Application.RiskDate = datetime;
                    request.Application.ApprovedDateTime = datetime;
                }
            }

            await _applicationRepository.UpdateEntityAsync(request.Application);

            using var client = _httpClientFactory.CreateClient("ExternalKyc");
            var url = $"kyc/v1/kyc/{request.Application!.Id}/webhook";
            using var response = await client.PostAsync(url, null, cancellationToken);

            return new UpdateExchangeInvestorCommandResult();
        }

        private DateTime GetApproveDateTime(DateTime datetime, KycApplication app)
        {
            switch (app.IsRenewKyc)
            {
                // KYC with risk level 3
                case false when app.RiskLevel3?.Approves is not null && app.RiskLevel3.Approves.Any():
                    return app.RiskLevel3.Approves.LastOrDefault()!.DateTime;

                case true when app.RiskUpdateApprove?.Approve2 is not null:
                    return app.RiskUpdateApprove.Approve2.DateTime;

                default:
                    return datetime;
            }
        }

        private async Task<bool> UpdateInvestorAsync(KycApplication app, DateTime datetime)
        {
            var id = Uuid.Parse(Guid.Parse(app.InvestorId)).ToString();
            var investor = await _investorRepository.GetEntityByIdAsync(id);
            if (investor is null) return false;

            investor.ChannelCode = ChannelCode.NormalTrade;
            investor.IsUltimateBeneficialOwner = app.Family?.IsUltimateBeneficialOwner;
            investor.IsSubmitConfirmed = true;
            investor.IsKycCompleted = true;
            investor.SubmitConfirmedDateTime = app.SubmittedDateTime;
            investor.IsSedInvestor = app.IsXdInvestor;

            if (!app.IsRenewKyc)
            {
                investor.AccountOpenedDate = app.ApprovedDateTime;
            }

            var address = app.Address.Current;
            investor.ResidenceCountry = new Country
            {
                CountryCode = address.Country.CountryShortName,
                CountryName = address.Country.English
            };
            investor.Nationality = _nationalMapping.TryGetValue(app.Nationality.English, out var v) ? v : app.Nationality.English;
            investor.MaritalStatus = app.Family?.IsMarried ?? false ? MaritalStatus.Married : MaritalStatus.Single;
            investor.Education = app.Occupation?.EducationLevel?.English;
            investor.Occupation = app.Occupation?.Occupation?.English;
            investor.OccupationDescription = app.Occupation?.Occupation?.Description;
            investor.IncomePerMonth = app.Occupation?.IncomeInformation?.IncomeRange?.English;
            investor.SourceOfIncome = app.Occupation?.IncomeInformation?.SourceOfIncome?.English;
            investor.SourceOfIncomeDesc = app.Occupation?.IncomeInformation?.SourceOfIncome?.Description;
            investor.CountrySourceOfIncome = new Country
            {
                CountryName = app.Occupation?.IncomeInformation?.Country?.English,
                CountryCode = app.Occupation?.IncomeInformation?.Country?.CountryShortName
            };
            investor.InvestorType = Enum.TryParse<CustomerType>(app.InvestorType, true, out var c) ? c : CustomerType.IndividualInvestorDomestic;
            investor.ThailandIdCardName = app.FirstNameThai;
            investor.ThailandIdCardLastName = app.LastNameThai;
            investor.RevenueSharingMethodActivities ??= new List<RevenueSharingMethodActivity>
            {
                new()
                {
                    DateTime = null,
                    RevenueSharingMethod = RevenueSharingMethod.CashBalance
                }
            };
            var idCard = app.NationalIdCard;
            if (idCard is not null)
            {
                var idCardFront = new ThailandIdCardFront
                {
                    IdNumber = idCard.IdCardNumber,
                    FileReferenceId = idCard.FrontImageReferenceId?.Replace($"{id}/", string.Empty),
                    NameTh = $"{idCard.Title?.Thai} {idCard.FirstNameThai} {idCard.MiddleNameThai} {idCard.LastNameThai}".Replace("  ", " "),
                    CreatedDateTime = datetime,
                    ConfirmedDateTime = datetime,
                    ReferenceId = Uuid.NewUuid()
                };
                investor.ThailandIdCardFronts = new Stack<ThailandIdCardFront>(new[] { idCardFront });

                var idCardBack = new ThailandIdCardBack
                {
                    Laser = idCard.LaserId,
                    FileReferenceId = idCard.BackImageReferenceId?.Replace($"{id}/", string.Empty),
                    CreatedDateTime = datetime,
                    ConfirmedDateTime = datetime,
                    ReferenceId = Uuid.NewUuid()
                };
                investor.ThailandIdCardBacks = new Stack<ThailandIdCardBack>(new[] { idCardBack });
                investor.ThailandIdCard = new ThailandIdCard { Back = idCardBack, Front = idCardFront };
                investor.IsThaiIdBackUploaded = true;
                investor.IsThaiIdFrontUploaded = true;
            }

            var passport = app.Passport;
            if (passport is not null)
            {
                investor.Passport = new Passport
                {
                    PassportNumber = passport.PassportNumber,
                    Surname = passport.LastName,
                    GivenName = $"{passport.FirstName} {passport.MiddleName}".Trim(),
                    FileReferenceId = passport.ImageReferenceId?.Replace($"{id}/", string.Empty),
                    CreatedDateTime = datetime,
                    ConfirmedDateTime = datetime,
                    ReferenceId = Uuid.NewUuid()
                };

                investor.IsPassportUploaded = true;
            }

            /*
            var fatca = app.Fatca;
            if (fatca is not null)
            {
                investor.FatcaQuestions = new FatcaQuestions
                {
                    IsHolderOfUsPermanentResidence = fatca.IsPermanentResident ?? false,
                    IsUsCitizen = fatca.IsUsCitizen ?? false,
                    HasToPayUsTax = fatca.IsUsTaxPayer ?? false,
                    WasBornInUsa = fatca.IsSurrenderedCitizenship ?? false,
                    IsFatcaFormDS4083Verified = fatca.IsSurrenderCitizenshipVerified,
                    IsW9FormVerified = fatca.IsW9Verified,
                    IsW8FormVerified = fatca.IsW8Verified,
                    FatcaFormDs4083 = string.IsNullOrWhiteSpace(fatca.SurrenderCitizenshipReferenceId)
                        ? default
                        : new BlobMetadata
                        {
                            InvestorId = id,
                            Uri = fatca.SurrenderCitizenshipReferenceId.Replace($"{id}/", string.Empty),
                            LastModifiedDate = datetime,
                            UploadedDate = datetime,
                            MediaType = "unsupported"
                        },
                    W8Form = string.IsNullOrWhiteSpace(fatca.W8BenReferenceId)
                        ? default
                        : new BlobMetadata
                        {
                            InvestorId = id,
                            Uri = fatca.W8BenReferenceId.Replace($"{id}/", string.Empty),
                            LastModifiedDate = datetime,
                            UploadedDate = datetime,
                            MediaType = "unsupported"
                        },
                    W9Form = string.IsNullOrWhiteSpace(fatca.W9ReferenceId)
                        ? default
                        : new BlobMetadata
                        {
                            InvestorId = id,
                            Uri = fatca.W9ReferenceId.Replace($"{id}/", string.Empty),
                            LastModifiedDate = datetime,
                            UploadedDate = datetime,
                            MediaType = "unsupported"
                        }
                };
            }
            */

            var suitabilityTest = app.SuitabilityTest;
            if (suitabilityTest?.Questions != null && suitabilityTest.Questions.Any())
            {
                investor.SuitabilityTest = new SuitabilityTest
                {
                    Score = suitabilityTest.Questions.Sum(e => e.Score),
                    AcceptedRiskOfTradingDigitalAssets = suitabilityTest.IsAcceptedRisk,
                    TestDate = suitabilityTest.LastUpdateDateTime,
                    // In case RiskLevel3 has not been assigned, the NextTestDate of KYC will be the same unless it's null, it will be a submitted date.
                    NextTestDate = app.RiskLevel3 != null ?
                    (
                        app.RiskLevel3.RiskLevel switch
                        {
                            1 when app.IsRenewKyc => app.SubmittedDateTime.Value.AddYears(3),
                            1 => investor.AccountOpenedDate.Value.AddYears(3),

                            2 when app.IsRenewKyc => app.SubmittedDateTime.Value.AddYears(2),
                            2 => investor.AccountOpenedDate.Value.AddYears(2),

                            3 when app.IsRenewKyc => app.SubmittedDateTime.Value.AddYears(1),
                            3 => investor.AccountOpenedDate.Value.AddYears(1),

                            _ => app.SubmittedDateTime.Value.AddYears(1)
                        }
                    ) : investor.SuitabilityTest.NextTestDate ?? app.SubmittedDateTime.Value
                };

                foreach (var q in suitabilityTest.Questions)
                {
                    var answer = new Answer { Score = q.Score, Text = q.Question };
                    switch (q.Number)
                    {
                        case 1: investor.SuitabilityTest.Answer1 = answer; break;
                        case 2: investor.SuitabilityTest.Answer2 = answer; break;
                        case 3: investor.SuitabilityTest.Answer3 = answer; break;
                        case 4: investor.SuitabilityTest.Answer4 = answer; break;
                        case 5: investor.SuitabilityTest.Answer5 = answer; break;
                        case 6: investor.SuitabilityTest.Answer6 = answer; break;
                        case 7: investor.SuitabilityTest.Answer7 = answer; break;
                        case 8: investor.SuitabilityTest.Answer8 = answer; break;
                        case 9: investor.SuitabilityTest.Answer9 = answer; break;
                        case 10: investor.SuitabilityTest.Answer10 = answer; break;
                        case 11: investor.SuitabilityTest.Answer11 = answer; break;
                        case 12: investor.SuitabilityTest.Answer12 = answer; break;
                        case 13: investor.SuitabilityTest.Answer13 = answer; break;
                        case 14: investor.SuitabilityTest.Answer14 = answer; break;
                    }
                }
            }

            var mati = app.MatiVerification;
            var matiReference = mati.References?.OrderByDescending(e => e.LastUpdateDateTime).FirstOrDefault(e => e.IsActive);
            if (matiReference is not null)
            {
                investor.MatiIdentityIds = new Dictionary<string, bool>
                {
                    { matiReference.Id, true }
                };
            }
            investor.IsIdentityVerificationStarted = true;
            investor.MatiStatusProgress = new StateOfProgress(StateOfProgressType.CompletedApproved);
            investor.ComplyAdvantageStatusProgress = new StateOfProgress(StateOfProgressType.CompletedApproved);
            investor.DopaStatusProgress = new StateOfProgress(StateOfProgressType.CompletedApproved);
            investor.LedStatusProgress = new StateOfProgress(StateOfProgressType.CompletedApproved);
            investor.InvestmentObjective = app.Occupation?.InvestmentObjective?.English;
            investor.InvestmentObjectiveDescription = app.Occupation?.InvestmentObjective?.Description;

            var isRiskLevel3 = app.RiskLevel3 is not null && app.RiskLevel3.RiskLevel == 3;
            investor.IsRiskLevel3 = isRiskLevel3;
            investor.IsRiskLevel3Checked = true;
            investor.RiskLevel = app.RiskLevel3.RiskLevel;
            _logger.Information($"UpdateExchangeInvestorCommandHandler investor.IsRiskLevel3 {investor.IsRiskLevel3} | investor.RiskLevel {investor.RiskLevel} | investor.OktaId {investor.OktaId}");
            if (isRiskLevel3 && app.RiskLevel3.Approves is not null)
            {
                var count = 0;
                foreach (var approve in app.RiskLevel3.Approves.Select(a => new Level3Approve
                {
                    ApproveStatus = a.Status == ApproveStatus.Approved
                                 ? ERX.Axis.Data.ApproveStatus.Approved
                                 : ERX.Axis.Data.ApproveStatus.Rejected,
                    ApprovedDateTime = a.DateTime,
                    Id = Guid.NewGuid().ToString("N"),
                    Name = a.Name
                }))
                {
                    switch (count)
                    {
                        case 0: investor.Approve1 = approve; break;
                        case 1: investor.Approve2 = approve; break;
                    }
                    count++;
                }
            }
            investor.IsValidDocument = true;
            investor.IsPoliticallyExposed = app.Family?.Pep?.IsPep;
            investor.PoliticalExposedPerson =
                investor.IsPoliticallyExposed.HasValue && investor.IsPoliticallyExposed.Value
                    ? new PoliticalExposedPerson
                    {
                        CreatedDateTime = datetime,
                        Name = app.Family?.Pep?.Name,
                        Relationship = app.Family?.Pep?.Relationship?.English,
                        RelationshipDescription = app.Family?.Pep?.Relationship?.Description
                    }
                    : null;
            investor.IsInvolvedInAntiMoneyLaundering = app.Family?.Aml?.IsAml;
            investor.AntiMoneyLaunderingTitle = app.Family?.Aml?.Description;
            investor.AntiMoneyLaunderingYear = app.Family?.Aml?.Year;
            investor.SelfieFileReferenceId = app.SelfieReferenceId?.Replace($"{id}/", string.Empty);
            investor.CustomerStatus = string.IsNullOrWhiteSpace(app.AccreditedInvestorType)
                ? CustomerStatus.RetailInvestor
                : CustomerStatus.AccreditedInvestor;
            investor.DateOfBirth = app.DateOfBirth;
            investor.GivenName = app.FirstNameEnglish;
            investor.AdditionalName = app.MiddleNameEnglish;
            investor.FamilyName = app.LastNameEnglish;
            investor.NamePrefix = app.Title?.English;
            investor.FullName = $"{app.FirstNameEnglish} {app.LastNameEnglish}";
            investor.EmailAddresses = new List<EmailAddress>
            {
                new()
                {
                    Address = app.EmailAddress,
                    IsPrimary = true
                }
            };

            investor.HomeAddress = CreateAddress(app.Address?.HouseRegisteredAddress);
            investor.OtherAddress = CreateAddress(app.Address?.Current);

            var occupation = app.Occupation;
            if (occupation is not null)
            {
                investor.BusinessType = occupation.BusinessType?.English;
                investor.BusinessTypeDescription = occupation.BusinessType?.Description;
                investor.Occupation = occupation.Occupation?.English;
                investor.OccupationDescription = occupation.Occupation?.Description;
                investor.JobTitle = occupation.JobTitle?.English;
                investor.JobTitleDescription = occupation.JobTitle?.Description;

                investor.CompanyName = occupation.CompanyName;

                investor.BusinessAddress = CreateAddress(occupation?.CompanyAddress);
            }

            var spouse = app.Family?.Spouse;
            var isMarried = app.Family.IsMarried ?? false;
            investor.SpouseContact = isMarried switch
            {
                false => null,
                true when spouse is not null => new SpouseContact
                {
                    GivenName = spouse.FirstName,
                    AdditionalName = spouse.MiddleName,
                    FamilyName = spouse.LastName,
                    LastModifiedDate = datetime
                },
                _ => investor.SpouseContact
            };

            await _investorRepository.UpdateEntityAsync(investor);
            return true;
        }

        private static PostalAddress CreateAddress(AddressInformation address)
        {
            if (address is null) return default;

            var p = new PostalAddress
            {
                Country = new Country
                {
                    CountryCode = address.Country?.CountryShortName,
                    CountryName = address.Country?.English
                },
                Housename = address.ThailandAddress is not null
                    ? address.ThailandAddress.AddressNumber
                    : address.ForeignAddress?.AddressNumber,
                Street = address.ThailandAddress is not null
                    ? address.ThailandAddress.Address1
                    : address.ForeignAddress?.Address1,
                Neighborhood = address.ThailandAddress is not null
                    ? address.ThailandAddress.Address2
                    : address.ForeignAddress?.Address2,
                City = address.ThailandAddress is not null
                    ? address.ThailandAddress?.District?.Thai
                    : address.ForeignAddress?.City,
                Region = address.ThailandAddress is not null
                    ? address.ThailandAddress?.Province?.Thai
                    : address.ForeignAddress?.State,
                PostalCode = address.ThailandAddress is not null
                    ? address.ThailandAddress?.SubDistrict?.PostalCode
                    : address.ForeignAddress?.PostalCode,
                Subregion = address.ThailandAddress?.SubDistrict?.Thai
            };

            p.FormattedAddress = $"{p.Housename} {p.Street} {p.Neighborhood} {p.Subregion} {p.City} {p.Region} {p.PostalCode}";
            return p;
        }

        private async Task CreateApexAccountAsync(KycApplication kycApplication)
        {
            var email = kycApplication.EmailAddress;
            var oktaId = kycApplication.OktaId;
            var thridPartyNdidStatus = kycApplication.IdentityThirdParty?.Ndid?.Status ?? 100;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(oktaId)) return;

            var user = await _apexService.GetUserInfoAsync(oktaId, email) ?? await _apexService.RegisterUserAsync(oktaId, email);
            if (user is null) return;

            var accounts = await _apexService.GetAccountInfosAsync(oktaId);
            var account = accounts.FirstOrDefault();
            if (account is null) return;
            if (!user.EmailVerified)
            {
                user.EmailVerified = true;
                await _apexService.SetUserInfoAsync(user);
            }

            if (account.VerificationLevel == 0)
            {
                kycApplication.CurrentVerificationLevel = 2;
                account.VerificationLevel = 2;
                account.AccountType = "Asset";
                await _apexService.UpdateAccountInfoAsync(account);
            }

            if (thridPartyNdidStatus == 200)
            {
                kycApplication.CurrentVerificationLevel = 1;
                account.VerificationLevel = 1;
                await _apexService.UpdateAccountInfoAsync(account);
            }

            if (!IsThaiInvestor(kycApplication.Nationality))
            {
                if (kycApplication.NewForeignerRegister != null)
                {
                    // Non-Thai New Register
                    kycApplication.CurrentVerificationLevel = 1;
                    account.VerificationLevel = 1;
                    await _apexService.UpdateAccountInfoAsync(account);
                } 
            }
        }

        private bool IsThaiInvestor(Domain.Models.Verification.MasterData.MasterData model) =>
          string.Equals(model.English, "Thailand", StringComparison.InvariantCultureIgnoreCase) ||
          string.Equals(model.English, "Thai", StringComparison.InvariantCultureIgnoreCase);
    }
}
