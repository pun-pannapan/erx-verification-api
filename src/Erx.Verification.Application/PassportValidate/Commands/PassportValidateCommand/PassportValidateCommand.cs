using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Sec;
using Erx.Verification.Domain.Models.Verification;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.PassportValidateList;
using FuzzySharp;
using MediatR;
using Microsoft.Azure.Cosmos.Linq;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.PassportValidate.Commands.PassportValidateCommand
{
    public class PassportValidateCommand : IRequest<PassportValidateCommandResult>
    {
    }

    internal class PassportValidateCommandHandler : IRequestHandler<PassportValidateCommand, PassportValidateCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _kycAppRepository;
        private readonly IVerificationRepository<PassportValidateList> _validateRepository;
        private readonly IExchangeRepository<InvestorV2> _investorV2Repository;
        private readonly ISecRepository<Configuration> _configRepository;
        private readonly IEmailService _emailService;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IJsonSerializer _jsonSerializer;
        private readonly IConfiguration _config;
        private readonly string _subject;
        private string _content;
        private string matchThresholdValue;

        public PassportValidateCommandHandler(IVerificationRepository<KycApplication> kycAppRepository,
                                            IVerificationRepository<PassportValidateList> validateRepository,
                                            IExchangeRepository<InvestorV2> investorV2Repository,
                                          ISecRepository<Configuration> configRepository,
                                          IEmailService emailService,
                                          IMediator mediator,
                                          IConfiguration config,
                                          IDateTimeProvider dateTimeProvider,
                                          IJsonSerializer jsonSerializer)
        {
            _kycAppRepository = kycAppRepository;
            _validateRepository = validateRepository;
            _investorV2Repository = investorV2Repository;
            _configRepository = configRepository;
            _emailService = emailService;
            _dateTimeProvider = dateTimeProvider;
            _jsonSerializer = jsonSerializer;
            _config = config;
            _subject = "Passport Validate Email Notification";
            _content = "";
        }

        public async Task<PassportValidateCommandResult> Handle(PassportValidateCommand request, CancellationToken cancellationToken)
        {
            matchThresholdValue = _config["PassportValidateSchedule:MatchThresholdValue"];
            if (string.IsNullOrEmpty(matchThresholdValue))
            {
                return new PassportValidateCommandResult()
                {
                    Status = "Error",
                    Message = string.Format("In PassportValidateSchedule can not find matchThresholdValue!")
                };
            }
            //1.Select Foreigner register to compare
            var newforeigners = await _kycAppRepository.QueryDefinitionAsync(e => e.Where(t => t.Passport != null
                                                                                    && (!t.PassportValidate.IsDefined() || t.PassportValidate.IsNull())
                                                                                    && t.Nationality.English != "Thai"), cancellationToken);

            var compareForeigners = await _kycAppRepository.QueryDefinitionAsync(e => e.Where(t => t.Nationality.English != "Thai"
                                                                                             && t.Passport != null), cancellationToken);
            //2. loop data to compare
            if (!newforeigners.Any() || !compareForeigners.Any())
            {
                return new PassportValidateCommandResult()
                {
                    Status = "Success",
                    Message = "Do not exists data to compare."
                };
            }
            var compareResult = new List<PassportValidateList>();
            foreach (var foreigner in newforeigners)
            {
                if (foreigner.Passport != null)
                {
                    await CheckDuplicate(compareResult, foreigner, compareForeigners, cancellationToken);
                }
            }

            //3. save compare data
            if (compareResult.Count > 0)
            {
                await _validateRepository.CreateEntityAsync(compareResult.ToArray());
            }

            //4. send notification email and update kyc.PassportValidate
            var emailBody = "";
            var allValidateForeigners = new List<KycApplication>();
            foreach (var foreigner in newforeigners)
            {
                var duplicatCheckResult = "";
                var passportvalidateItem = compareResult.Where(e => e.SourcePassport.ApplicationId == foreigner.Id);
                if (passportvalidateItem.Any())
                {
                    foreach (var item in passportvalidateItem)
                    {
                        duplicatCheckResult += string.Format("Duplicate with {0} in {1}</br>", item.TargetPassport.EmailAddress, item.PassportValidateType.ToString());
                    }
                    emailBody += GetEmailContent(_dateTimeProvider.UtcNow, foreigner, duplicatCheckResult, cancellationToken);
                }
                foreigner.PassportValidate = new Domain.Models.Verification.PassportValidateList.PassportValidate()
                {
                    Status = passportvalidateItem.Any() ? PassportValidateStatus.Pending : PassportValidateStatus.Approve,
                    LastUpdateDateTime = _dateTimeProvider.UtcNow,
                    VerifiedBy = "CronJob",
                    VerifiedMessage = passportvalidateItem.Any() ? duplicatCheckResult : "No Duplicate"
                };
                allValidateForeigners.Add(foreigner);
            }
            //update kyc.passportValidate
            if (allValidateForeigners.Count > 0)
            {
                await _kycAppRepository.UpdateEntityAsync(allValidateForeigners.ToArray());
            }

            if (!string.IsNullOrWhiteSpace(emailBody))
            {
                AddContentHeader();
                _content += emailBody;
                AddContentFooter();
                var emailList = await GetReceiveEmailList(cancellationToken);
                if (emailList.Length > 0)
                {
                    await _emailService.SendEmailAsync(_subject, _content, emailList);
                }
                return new PassportValidateCommandResult()
                {
                    Status = "Success",
                    Message = "Success send notification email"
                };
            }
            return new PassportValidateCommandResult()
            {
                Status = "Success",
                Message = "No need to send notification email"
            };

        }

        private async Task CheckDuplicate(List<PassportValidateList> compareResult, KycApplication sourceApp, IQueryable<KycApplication> kycApplications, CancellationToken cancellationToken)
        {
            var fuzzyRatio = 0;
            var sourceFullName = string.Format("{0} {1} {2}", sourceApp.Passport.FirstName, sourceApp.Passport.MiddleName, sourceApp.Passport.LastName);
            var sourceNfcPassport = FetchNfcpassportInfo(sourceApp);
            var sourceNfcFullName = "";
            if (sourceNfcPassport != null)
            {
                sourceNfcFullName = string.Format("{0} {1} {2}", sourceNfcPassport.FirstName, sourceNfcPassport.MiddleName, sourceNfcPassport.LastName);
            }
            foreach (var targetApp in kycApplications)
            {
                //get ride of the same data
                if (sourceApp.Id == targetApp.Id) continue;

                var targetFullName = string.Format("{0} {1} {2}", targetApp.Passport.FirstName, targetApp.Passport.MiddleName, targetApp.Passport.LastName);
                var targetNfcPassport = FetchNfcpassportInfo(targetApp);

                if (!string.IsNullOrWhiteSpace(sourceFullName) && !string.IsNullOrWhiteSpace(targetFullName))
                {
                    fuzzyRatio = Fuzz.TokenSortRatio(sourceFullName, targetFullName);
                    await AddCompareResult(compareResult, fuzzyRatio, sourceApp, targetApp, sourceNfcPassport, targetNfcPassport, PassportValidateType.OcrFullName, cancellationToken);
                }

                if (!string.IsNullOrEmpty(sourceApp.Passport.PassportNumber) && !string.IsNullOrEmpty(targetApp.Passport.PassportNumber))
                {
                    fuzzyRatio = sourceApp.Passport.PassportNumber.Equals(targetApp.Passport.PassportNumber) ? 100 : 0;
                    await AddCompareResult(compareResult, fuzzyRatio, sourceApp, targetApp, sourceNfcPassport, targetNfcPassport, PassportValidateType.OcrPassportNumber, cancellationToken);
                }
                if (sourceNfcPassport != null && targetNfcPassport != null)
                {
                    var targetNfcFullName = string.Format("{0} {1} {2}", targetNfcPassport.FirstName, targetNfcPassport.MiddleName, targetNfcPassport.LastName);
                    if (!string.IsNullOrWhiteSpace(sourceNfcFullName) && !string.IsNullOrWhiteSpace(targetNfcFullName))
                    {
                        fuzzyRatio = Fuzz.TokenSortRatio(sourceNfcFullName, targetNfcFullName);
                        await AddCompareResult(compareResult, fuzzyRatio, sourceApp, targetApp, sourceNfcPassport, targetNfcPassport, PassportValidateType.NfcFullName, cancellationToken);
                    }
                    if (!string.IsNullOrEmpty(sourceNfcPassport.PassportNumber) && !string.IsNullOrEmpty(targetNfcPassport.PassportNumber))
                    {
                        fuzzyRatio = sourceNfcPassport.PassportNumber.Equals(targetNfcPassport.PassportNumber) ? 100 : 0;
                        await AddCompareResult(compareResult, fuzzyRatio, sourceApp, targetApp, sourceNfcPassport, targetNfcPassport, PassportValidateType.NfcPassportNumber, cancellationToken);
                    }
                }
            }
        }

        private async Task AddCompareResult(List<PassportValidateList> compareResult, int fuzzyRatio, KycApplication sourceApp, KycApplication targetApp,
            Domain.Models.Verification.Passport scourceNfcPassport, Domain.Models.Verification.Passport targetNfcPassport, PassportValidateType type, CancellationToken cancellationToken)
        {
            if (fuzzyRatio >= int.Parse(matchThresholdValue))
            {
                var sourceInvestorV2 = await GetInvestorV2(sourceApp.OktaId, cancellationToken);
                var targetInvestorV2 = await GetInvestorV2(targetApp.OktaId, cancellationToken);
                compareResult.Add(new PassportValidateList()
                {
                    Id = Guid.NewGuid().ToString("N"),
                    CompareDate = _dateTimeProvider.UtcNow,
                    FuzzyRatio = fuzzyRatio,
                    PassportValidateType = type,
                    SourcePassport = new PassportValidateUnit()
                    {
                        ApplicationId = sourceApp.Id,
                        OktaId = sourceApp.OktaId,
                        EmailAddress = sourceApp.EmailAddress,
                        InvestorId = sourceInvestorV2?.Id,
                        Nationality = sourceInvestorV2?.Nationality,
                        PrimaryIdentificationNumber = sourceInvestorV2?.PrimaryIdentificationNumber,
                        AccountStatus = sourceInvestorV2.AccountStatus,
                        Passport = sourceApp.Passport,
                        NfcPassport = scourceNfcPassport,
                        OtherDocuments = FetchOtherDocuments(sourceApp)
                    },
                    TargetPassport = new PassportValidateUnit()
                    {
                        ApplicationId = targetApp.Id,
                        OktaId = targetApp.OktaId,
                        EmailAddress = targetApp.EmailAddress,
                        InvestorId = targetInvestorV2?.Id,
                        Nationality = targetInvestorV2?.Nationality,
                        AccountStatus = targetInvestorV2.AccountStatus,
                        PrimaryIdentificationNumber = targetInvestorV2?.PrimaryIdentificationNumber,
                        Passport = targetApp.Passport,
                        NfcPassport = targetNfcPassport,
                        OtherDocuments = FetchOtherDocuments(targetApp)
                    }
                });
            }
        }



        private Domain.Models.Verification.Passport FetchNfcpassportInfo(KycApplication app)
        {
            Domain.Models.Verification.Passport nfcPassport = null;
            if (app.NewForeignerRegister == null) return nfcPassport;
            foreach (var item in app.NewForeignerRegister.Documents)
            {
                Document document = _jsonSerializer.Deserialize<Document>(item.ToString());
                if (document.Type == VerificationDocumentType.PassportNfc)
                {
                    nfcPassport = _jsonSerializer.Deserialize<Domain.Models.Verification.Passport>(item.ToString());
                    break;
                }
            }
            return nfcPassport;
        }

        private List<Document> FetchOtherDocuments(KycApplication app)
        {
            List<Document> otherDocuments = new List<Document>();
            if (app.NewForeignerRegister == null) return otherDocuments;
            foreach (var item in app.NewForeignerRegister.Documents)
            {
                Document document = _jsonSerializer.Deserialize<Document>(item.ToString());
                if (document.Type != VerificationDocumentType.PassportNfc && document.Type != VerificationDocumentType.PassportImage)
                {
                    otherDocuments.Add(document);
                }
            }
            return otherDocuments;
        }

        private void AddContentHeader()
        {
            _content += "<table border='1'><tbody><tr><td>Report Date</td><td>Okta ID</td><td>Investor Name</td><td>Email Address</td><td>Nationality</td><td>DuplicateCheckResult</td></tr>";
        }

        private void AddContentFooter()
        {
            _content += "</tbody></table>";
        }

        private string GetEmailContent(DateTime utcDateTime, KycApplication app, string duplicateCheckResult, CancellationToken cancellationToken)
        {
            var sourceFullName = string.Format("{0}{1}{2}", app.Passport.FirstName, app.Passport.MiddleName, app.Passport.LastName);
            return string.Format("<tr><td>{0}</td><td>{1}</td><td>{2}</td><td>{3}</td><td>{4}</td><td>{5}</td></tr>", utcDateTime.ToString("dd/MM/yyyy"), app.OktaId, sourceFullName, app.EmailAddress, app.Nationality?.English, duplicateCheckResult);
        }

        private async Task<string[]> GetReceiveEmailList(CancellationToken cancellationToken)
        {
            var receiveEmailList = await _configRepository.QueryDefinitionAsync(a =>
                                                                      a.Where(c =>
                                                                              c.Type == "DuplicateCustomersEmails" && c.IsDeleted == false),
                                                                      cancellationToken);
            return receiveEmailList.Select(c => c.Value).ToArray();
        }

        private async Task<InvestorV2> GetInvestorV2(string oktaId, CancellationToken cancellationToken)
        {
            var investorV2 = (await _investorV2Repository.QueryDefinitionAsync(a =>
                                                                      a.Where(c =>
                                                                              c.OktaId == oktaId),
                                                                      cancellationToken)).FirstOrDefault();
            return investorV2;
        }
    }
}

