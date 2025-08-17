using AutoMapper;
using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PipelineBehaviors;
using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Exceptions;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Verification;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using ERX;
using ERX.Axis.Data;
using MediatR;
using Serilog;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using IdentityThirdParty = Erx.Verification.Domain.Models.Verification.Kyc.IdentityThirdParty;
using VerificationStatus = Erx.Verification.Domain.Enums.VerificationStatus;

namespace Erx.Verification.Application.Verifications.Commands.UpdateDocumentStatusCommand
{
    public class UpdateDocumentStatusCommand : AzureAdHttpContextRequest, IRequest<bool>
    {
        [JsonIgnore]
        public string DocumentId { get; set; }
        public string InvestorId { get; set; }
        public string RejectReason { get; set; }

        [JsonIgnore]
        public VerificationStatus Status { get; set; }
        public ApproveUpgradeModel ApproveUpgradeModel { get; set; }
    }

    internal class UpdateDocumentStatusCommandCommandHandler : IRequestHandler<UpdateDocumentStatusCommand, bool>
    {
        private readonly IExchangeRepository<VerificationModel> _verificationRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IEmailService _emailService;
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IExchangeRepository<InvestorV2> _investorV2Repository;
        private readonly IVerificationRepository<KycApplication> _kycApplicationRepository;
        private readonly IMasterDataRepository<CountryMasterData> _countryRepository;
        private readonly ICache _cache;
        private readonly IApexService _apexService;
        private readonly ILogger _logger;
        private readonly IJsonSerializer _jsonSerializer;
        private readonly IMapper _mapper;
        private readonly int _maxRetries = 5;

        public UpdateDocumentStatusCommandCommandHandler(
            IExchangeRepository<VerificationModel> verificationRepository,
            IDateTimeProvider dateTimeProvider,
            IEmailService emailService,
            IExchangeRepository<Investor> investorRepository,
            IExchangeRepository<InvestorV2> investorV2Repository,
            IVerificationRepository<KycApplication> kycApplicationRepository,
            IMasterDataRepository<CountryMasterData> countryRepository,
            IApexService apexService,
            ICache cache,
            IJsonSerializer jsonSerializer,
            IMapper mapper,
            ILogger logger)
        {
            _verificationRepository = verificationRepository;
            _dateTimeProvider = dateTimeProvider;
            _emailService = emailService;
            _investorRepository = investorRepository;
            _investorV2Repository = investorV2Repository;
            _kycApplicationRepository = kycApplicationRepository;
            _countryRepository = countryRepository;
            _apexService = apexService;
            _cache = cache;
            _jsonSerializer = jsonSerializer;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<bool> Handle(UpdateDocumentStatusCommand request, CancellationToken cancellationToken)
        {
            try
            {
                if (request.Status == VerificationStatus.Approved)
                {
                    if (request.ApproveUpgradeModel is null)
                    {
                        throw new VerificationNotFoundException();
                    }
                }

                var verificationModel = await _verificationRepository.GetEntityByIdAsync(request.DocumentId, request.InvestorId);
                if (verificationModel is null)
                    throw new VerificationNotFoundException();

                if (verificationModel.Status is VerificationStatus.Approved or VerificationStatus.Rejected)
                    throw new VerificationCompletedException();

                await _cache.RemoveAsync($"{nameof(CacheKey.VerificationToken)}.{verificationModel.InvestorId}");
                var investor = await _investorRepository.GetEntityByIdAsync(verificationModel.InvestorId, skipCache: true);
                if (investor is null)
                    throw new InvestorNotFoundException();

                if (request.Status == VerificationStatus.Rejected)
                {
                    verificationModel.RejectReason = request.RejectReason;
                }


                investor.HighRiskProductVerificationProgress = request.Status == VerificationStatus.Approved
                    ? new StateOfProgress(StateOfProgressType.CompletedApproved)
                    : new StateOfProgress(StateOfProgressType.CompletedRejected);

                //update investor
                if (request.Status == VerificationStatus.Approved)
                {
                    await UpdateInvestor(investor, request.ApproveUpgradeModel);
                    await UpdateApexVerificationLevel(investor.OktaId);
                }

                //update vericationModel
                if (!string.IsNullOrWhiteSpace(request.ApproveUpgradeModel.PassportDateofExpiry) || !string.IsNullOrWhiteSpace(request.ApproveUpgradeModel.PassportNumber) || !string.IsNullOrWhiteSpace(request.ApproveUpgradeModel.IdentifyNumber))
                {
                    UpdateVerificationModel(verificationModel, request.ApproveUpgradeModel.PassportDateofExpiry, request.ApproveUpgradeModel.PassportNumber, request.ApproveUpgradeModel.IdentifyNumber);
                }

                verificationModel.Status = request.Status;
                verificationModel.VerifiedBy = request.Name;
                verificationModel.LastUpdateDateTime = _dateTimeProvider.UtcNow;

                await _verificationRepository.UpdateEntityAsync(verificationModel);

                //update investorv2 cache effect 
                if (request.Status == VerificationStatus.Approved)
                {
                    await UpdateInvestorV2(investor, request.ApproveUpgradeModel);
                }
                await SendVerificationResultEmailAsync(request.Status, investor);
                return true;
            }
            catch (Exception exception)
            {
                _logger.Error(exception, "UpdateDocumentStatusCommand exception document id {DocumentId} investor id {InvestorId}", request.DocumentId, request.InvestorId);
                return false;
            }
        }

        private void UpdateVerificationModel(VerificationModel verificationModel, string passportDateofExpiry, string passportNumber, string identifyNumber)
        {
            var newForeignerDocuments = verificationModel.Documents
                                                .Select(e => _jsonSerializer.Deserialize<NewForeignerDocument>(e.ToString()))
                                                .ToList();

            var newDocuments = new List<object>();
            foreach (var document in newForeignerDocuments)
            {
                if (document.Type == VerificationDocumentType.PassportNfc)
                {
                    if (!string.IsNullOrWhiteSpace(passportDateofExpiry))
                    {
                        DateTime parsedDate = DateTime.ParseExact(passportDateofExpiry, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                        string outputDate = parsedDate.ToString("yyyy-MM-ddT00:00:00");
                        document.DateOfExpiry = outputDate;
                    }

                    if (!string.IsNullOrWhiteSpace(passportNumber))
                    {
                        document.PassportNumber = passportNumber;
                    }

                    if (!string.IsNullOrWhiteSpace(identifyNumber))
                    {
                        document.PersonalNumber = identifyNumber;
                    }

                    newDocuments.Add(document);
                }
                else
                {
                    var remainDocument = _mapper.Map<Document>(document);
                    newDocuments.Add(remainDocument);
                }
            }
            verificationModel.Documents = newDocuments;
        }

        private async Task UpdateInvestorV2(Investor investor, ApproveUpgradeModel approveUpgradeModel)
        {

            var temp_investorV2 = (await _investorV2Repository.QueryDefinitionAsync(inv => inv.Where(v2 => v2.OktaId == investor.OktaId))).FirstOrDefault();
            var investorV2Id = temp_investorV2.Id;
            await _cache.RemoveAsync($"{nameof(CacheKey.VerificationToken)}.{investorV2Id}");
            var investorV2 = await _investorV2Repository.GetEntityByIdAsync(investorV2Id, skipCache: true);

            if (investorV2 == null)
                return;

            var thaiFullName = investorV2.NameTh;
            if (!string.IsNullOrWhiteSpace(approveUpgradeModel.FirstNameTh))
            {
                thaiFullName = string.Format("{0} {1} {2} {3}", approveUpgradeModel.TitleTh, approveUpgradeModel.FirstNameTh, approveUpgradeModel.MiddleNameTh, approveUpgradeModel.SurrNameTh);

                investorV2.NameTh = thaiFullName;
            }

            var fullName = investorV2.NameEn;
            if (!string.IsNullOrWhiteSpace(approveUpgradeModel.FirstName))
            {
                fullName = string.Format("{0} {1} {2} {3}", approveUpgradeModel.Title, approveUpgradeModel.FirstName, approveUpgradeModel.MiddleName, approveUpgradeModel.SurrName);

                investorV2.NameEn = fullName;
            }

            var identityThirdParty = new IdentityThirdParty();
            if (investorV2.IdentityThirdParty == null)
            {
                identityThirdParty = new IdentityThirdParty() { Ndid = new Ndid() };
            }
            else
            {
                identityThirdParty = investorV2.IdentityThirdParty;
            }

            if (identityThirdParty.Ndid.CustomerInfo == null)
            {
                identityThirdParty.Ndid.CustomerInfo = new CustomerInfo();
            }

            identityThirdParty.Ndid.CustomerInfo.CustomerInfoTh = new CustomerInfoTh()
            {
                ThaiTitle = approveUpgradeModel.TitleTh ?? string.Empty,
                ThaiFirstName = approveUpgradeModel.FirstNameTh ?? string.Empty,
                ThaiMiddleName = approveUpgradeModel.MiddleNameTh ?? string.Empty,
                ThaiLastName = approveUpgradeModel.SurrNameTh ?? string.Empty,
                ThaiFullName = string.Format("{0} {1} {2} {3}", approveUpgradeModel.TitleTh, approveUpgradeModel.FirstNameTh, approveUpgradeModel.MiddleNameTh, approveUpgradeModel.SurrNameTh)
            };

            identityThirdParty.Ndid.CustomerInfo.CustomerInfoEn = new CustomerInfoEn()
            {
                EnTitle = approveUpgradeModel.Title ?? string.Empty,
                EnFirstName = approveUpgradeModel.FirstName ?? string.Empty,
                EnMiddleName = approveUpgradeModel.MiddleName ?? string.Empty,
                EnLastName = approveUpgradeModel.SurrName ?? string.Empty,
                EnFullName = string.Format("{0} {1} {2} {3}", approveUpgradeModel.Title, approveUpgradeModel.FirstName, approveUpgradeModel.MiddleName, approveUpgradeModel.SurrName)
            };

            var identifyNumber = (object)null;
            if (!string.IsNullOrWhiteSpace(approveUpgradeModel.IdentifyNumber) || !string.IsNullOrWhiteSpace(approveUpgradeModel.PassportNumber))
            {
                identifyNumber = approveUpgradeModel.PassportNumber ?? approveUpgradeModel.IdentifyNumber;
                identityThirdParty.Ndid.Identifier = approveUpgradeModel.IdentifyNumber;

                if (identityThirdParty.Ndid.CustomerInfo.Identifier == null)
                {
                    identityThirdParty.Ndid.CustomerInfo.Identifier = new Identifier();
                    identityThirdParty.Ndid.CustomerInfo.Identifier.CardNumber = approveUpgradeModel.IdentifyNumber;
                }
                else
                {
                    identityThirdParty.Ndid.CustomerInfo.Identifier.CardNumber = approveUpgradeModel.IdentifyNumber;
                }
            }

            var isPendingHighRiskVerify = false;
            investorV2.Flags.IsPendingHighRiskVerify = isPendingHighRiskVerify;

            //update knowledge test
            var kycApplicationTemp = (await _kycApplicationRepository.QueryAsync(q => q.OktaId == investorV2.OktaId)).OrderByDescending(o => o.LastUpdateDateTime).FirstOrDefault();
            var kycApplication = (await _kycApplicationRepository.GetEntityByIdAsync(kycApplicationTemp.Id, skipCache: true));

            if (kycApplication.KnowledgeTest != null)
            {
                kycApplication.KnowledgeTest.Status = KnowledgeTestStatus.Completed;
                kycApplication.KnowledgeTest.LastUpdateDateTime = _dateTimeProvider.UtcNow;
                kycApplication.KnowledgeTest.IsKnowledgeTestCompleted = true;
                investorV2.KnowledgeTest = kycApplication.KnowledgeTest;
            }
            else
            {
                KnowledgeTest knowledgeTest = new KnowledgeTest
                {
                    Status = KnowledgeTestStatus.Completed,
                    LastUpdateDateTime = _dateTimeProvider.UtcNow,
                    IsKnowledgeTestCompleted = true,
                };
                investorV2.KnowledgeTest = knowledgeTest;
                kycApplication.KnowledgeTest = knowledgeTest;
            }
            kycApplication.CurrentVerificationLevel = 1;
            await _kycApplicationRepository.UpdateEntityAsync(kycApplication);

            investorV2.Flags.IntegrityApexPrimaryAccountVerificationLevel = true;
            investorV2.ApexPrimaryAccountVerificationLevel = 1;
            investorV2.NameTh = thaiFullName;
            investorV2.NameEn = fullName;
            if (!(identifyNumber == null))
            {
                investorV2.PrimaryIdentificationNumber = identifyNumber;
            }
            investorV2.IdentityThirdParty = identityThirdParty;

            _logger.Information("UpdateInvestorV2 investorV2 for id {Id} and verification level {VerificationLevel}", investorV2.Id, investorV2.ApexPrimaryAccountVerificationLevel);
            await _investorV2Repository.UpdateEntityAsync(investorV2);

            int retryCount = 0;
            while (retryCount < _maxRetries)
            {
                var investorV2Retry = await _investorV2Repository.GetEntityByIdAsync(investorV2Id, skipCache: true);
                var currVerLevel = investorV2Retry.ApexPrimaryAccountVerificationLevel as long?;

                if (currVerLevel != null && currVerLevel != 1)
                {
                    if (kycApplication.KnowledgeTest != null)
                    {
                        investorV2Retry.KnowledgeTest = kycApplication.KnowledgeTest;
                    }

                    investorV2Retry.Flags.IntegrityApexPrimaryAccountVerificationLevel = true;
                    investorV2Retry.ApexPrimaryAccountVerificationLevel = 1;
                    investorV2Retry.NameTh = thaiFullName;
                    investorV2Retry.NameEn = fullName;
                    if (!(identifyNumber == null))
                    {
                        investorV2.PrimaryIdentificationNumber = identifyNumber;
                    }
                    investorV2Retry.IdentityThirdParty = identityThirdParty;

                    await _investorV2Repository.UpdateEntityAsync(investorV2Retry);
                    _logger.Information("UpdateInvestorV2 investorV2 for id {Id} and verification level {VerificationLevel} retry count {retry}", investorV2Id, investorV2Retry.ApexPrimaryAccountVerificationLevel, retryCount);
                }
                else
                {
                    break;
                }
                Thread.Sleep(1000);
                retryCount++;
            }
            _logger.Information("End UpdateInvestorV2");
            investorV2 = await _investorV2Repository.GetEntityByIdAsync(investorV2Id, skipCache: true);
            _logger.Information("UpdateInvestorV2 investorV2 for id {Id} after update, The verification level {VerificationLevel}", investorV2.Id, investorV2.ApexPrimaryAccountVerificationLevel);
        }

        private async Task UpdateInvestor(Investor investor, ApproveUpgradeModel approveUpgradeModel)
        {
            var thaiCultureInfo = new CultureInfo("th-TH");
            var engCultureInfo = new CultureInfo("en-US");

            if (investor.identityThirdParty == null)
            {
                investor.identityThirdParty = new IdentityThirdParty() { Ndid = new Ndid() };
            }

            if (investor.identityThirdParty.Ndid.CustomerInfo == null)
            {
                investor.identityThirdParty.Ndid.CustomerInfo = new CustomerInfo();
            }

            investor.identityThirdParty.Ndid.CustomerInfo.CustomerInfoTh = new CustomerInfoTh()
            {
                ThaiTitle = approveUpgradeModel.TitleTh ?? string.Empty,
                ThaiFirstName = approveUpgradeModel.FirstNameTh ?? string.Empty,
                ThaiMiddleName = approveUpgradeModel.MiddleNameTh ?? string.Empty,
                ThaiLastName = approveUpgradeModel.SurrNameTh ?? string.Empty,
                ThaiFullName = string.Format("{0} {1} {2} {3}", approveUpgradeModel.TitleTh, approveUpgradeModel.FirstNameTh, approveUpgradeModel.MiddleNameTh, approveUpgradeModel.SurrNameTh)
            };

            investor.ThailandIdCardName = approveUpgradeModel.FirstNameTh;
            investor.ThailandIdCardLastName = approveUpgradeModel.SurrNameTh;


            var englishFullName = string.Format("{0} {1} {2}", approveUpgradeModel.FirstName, approveUpgradeModel.MiddleName, approveUpgradeModel.SurrName);

            investor.GivenName = approveUpgradeModel.FirstName;
            investor.FamilyName = approveUpgradeModel.SurrName;
            investor.AdditionalName = approveUpgradeModel.MiddleName;
            investor.FullName = englishFullName;

            if (!string.IsNullOrWhiteSpace(approveUpgradeModel.Nationality))
            {
                investor.Nationality = approveUpgradeModel.Nationality;
            }

            var country = await GetCountryByApproveUpgradeModel(approveUpgradeModel);

            if (country != null)
            {
                investor.ResidenceCountry = new Country() { CountryCode = country.CountryShortName, CountryName = country.English };
            }

            if (investor.Passport != null && !string.IsNullOrWhiteSpace(approveUpgradeModel.PassportDateofExpiry))
            {
                investor.Passport.DateOfExpiry = approveUpgradeModel.PassportDateofExpiry;
            }

            if (investor.Passport != null && !string.IsNullOrWhiteSpace(approveUpgradeModel.PassportNumber))
            {
                investor.Passport.PassportNumber = approveUpgradeModel.PassportNumber;
            }

            if (investor.Passport != null && (!string.IsNullOrWhiteSpace(approveUpgradeModel.FirstName) || !string.IsNullOrWhiteSpace(approveUpgradeModel.SurrName)))
            {
                investor.Passport.GivenName = approveUpgradeModel.FirstName;
                investor.Passport.Surname = approveUpgradeModel.SurrName;
            }

            if (!string.IsNullOrWhiteSpace(approveUpgradeModel.IdentifyNumber))
            {
                investor.identityThirdParty.Ndid.Identifier = approveUpgradeModel.IdentifyNumber;

                if (investor.identityThirdParty.Ndid.CustomerInfo.Identifier == null)
                {
                    investor.identityThirdParty.Ndid.CustomerInfo.Identifier = new Identifier();
                    investor.identityThirdParty.Ndid.CustomerInfo.Identifier.CardNumber = approveUpgradeModel.IdentifyNumber;
                }
                else
                {
                    investor.identityThirdParty.Ndid.CustomerInfo.Identifier.CardNumber = approveUpgradeModel.IdentifyNumber;
                }

                var formatIdNumber = FormatCitizenId(approveUpgradeModel.IdentifyNumber);

                if (investor.ThailandIdCardFronts?.FirstOrDefault() != null)
                    investor.ThailandIdCardFronts.FirstOrDefault().IdNumber = formatIdNumber;

                if (investor.ThailandIdCard?.Front != null)
                    investor.ThailandIdCard.Front.IdNumber = formatIdNumber;
            }

            if (!string.IsNullOrWhiteSpace(approveUpgradeModel.LaserId))
            {
                if (investor.ThailandIdCardBacks?.FirstOrDefault().Laser != null)
                    investor.ThailandIdCardBacks.FirstOrDefault().Laser = approveUpgradeModel.LaserId;

                if (investor.ThailandIdCard?.Back?.Laser != null)
                    investor.ThailandIdCard.Back.Laser = approveUpgradeModel.LaserId;
            }

            if (!string.IsNullOrWhiteSpace(approveUpgradeModel.DateOfBirth))
            {
                if (investor.DateOfBirth != null)
                {
                    var date = DateTime.ParseExact(approveUpgradeModel.DateOfBirth, "dd/MM/yyyy", null);
                    investor.DateOfBirth = date;
                }
            }

            if (!string.IsNullOrWhiteSpace(approveUpgradeModel.IdDateofExpiry))
            {
                if (investor.ThailandIdCardFronts.FirstOrDefault() != null)
                {
                    investor.ThailandIdCardFronts.FirstOrDefault().DateOfExpiryEn = approveUpgradeModel.IdDateofExpiry;
                    investor.ThailandIdCardFronts.FirstOrDefault().DateOfExpiryTh = approveUpgradeModel.IdDateofExpiry;
                }

                if (investor.ThailandIdCard?.Front != null)
                {
                    investor.ThailandIdCard.Front.DateOfExpiryEn = approveUpgradeModel.IdDateofExpiry;
                    investor.ThailandIdCard.Front.DateOfExpiryTh = approveUpgradeModel.IdDateofExpiry;
                }
            }

            investor.identityThirdParty.Ndid.CustomerInfo.CustomerInfoEn = new CustomerInfoEn()
            {
                EnTitle = approveUpgradeModel.Title ?? string.Empty,
                EnFirstName = approveUpgradeModel.FirstName ?? string.Empty,
                EnMiddleName = approveUpgradeModel.MiddleName ?? string.Empty,
                EnLastName = approveUpgradeModel.SurrName ?? string.Empty,
                EnFullName = string.Format("{0} {1} {2} {3}", approveUpgradeModel.Title, approveUpgradeModel.FirstName, approveUpgradeModel.MiddleName, approveUpgradeModel.SurrName)
            };

            await _investorRepository.UpdateEntityAsync(investor);
        }

        private string FormatCitizenId(string identifyNumber)
        {
            if (identifyNumber.Length != 13)
            {
                return identifyNumber;
            }

            StringBuilder result = new StringBuilder();
            for (int i = 0; i < identifyNumber.Length; i++)
            {
                result.Append(identifyNumber[i]);
                if (i == 0 || i == 4 || i == 9 || i == 11)
                {
                    result.Append(' ');
                }
            }

            return result.ToString();
        }

        private async Task<CountryMasterData> GetCountryByApproveUpgradeModel(ApproveUpgradeModel approveUpgradeModel)
        {
            var data = (await _countryRepository.QueryDefinitionAsync(e => e.Where(f => f.Type == MasterDataType.Country))).ToList();
            var country = data.FirstOrDefault(c => c.English == approveUpgradeModel.Country || c.Thai == approveUpgradeModel.Country);
            return country;
        }

        private async Task UpdateApexVerificationLevel(string oktaId)
        {
            var accounts = await _apexService.GetAccountInfosAsync(oktaId);
            foreach (var account in accounts)
            {
                if (account != null && account.VerificationLevel != 1)
                {
                    account.VerificationLevel = 1;
                    await _apexService.UpdateAccountInfoAsync(account);
                }
            }
        }

        private async Task SendVerificationResultEmailAsync(VerificationStatus status, Investor investor)
        {
            var email = investor.EmailAddresses.FirstOrDefault(e => e.IsPrimary)?.Address ??
                        investor.EmailAddresses.FirstOrDefault()?.Address;
            if (string.IsNullOrWhiteSpace(email)) return;
            var data = new
            {
                emailAddress = email
            };

            var templateId = status switch
            {
                VerificationStatus.Approved => "d-c4a5af589bda472494caf1c26d228e80",
                VerificationStatus.Rejected => "d-49dc2cf513674fb8845ea21381ce9a06",
                VerificationStatus.NotStart => string.Empty,
                VerificationStatus.Incomplete => string.Empty,
                VerificationStatus.Pending => string.Empty,
                _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
            };

            if (string.IsNullOrWhiteSpace(templateId)) return;

            await _emailService.SendTemplateEmailAsync("ERX Notification", "do-not-reply@er-x.io", templateId, data, email);
        }
    }
}
