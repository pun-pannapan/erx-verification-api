using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.PepList.Queries.GetPepListVerifyByNameQuery;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Exchange;
using Erx.Verification.Domain.Models.Sec;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.PepList.Commands.CheckPepListCommand
{
    public class CheckPepListCommand : IRequest<CheckPepListCommandResult>
    {
        public string Date { get; set; }
    }

    internal class CheckPepListCommandHandler : IRequestHandler<CheckPepListCommand, CheckPepListCommandResult>
    {
        private readonly IVerificationRepository<KycApplication> _kycAppRepository;
        private readonly IExchangeRepository<Investor> _investorRepository;
        private readonly IExchangeRepository<InvestorV2> _investorV2Repository;
        private readonly ISecRepository<Configuration> _configRepository;
        private readonly IEmailService _emailService;
        private readonly IMediator _mediator;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly string _subject;
        private Dictionary<string, string> _sendNotificationEmailPepList;
        private string _content;

        public CheckPepListCommandHandler(IVerificationRepository<KycApplication> kycAppRepository,
                                          IExchangeRepository<Investor> investorRepository,
                                          IExchangeRepository<InvestorV2> investorV2Repository,
                                          ISecRepository<Configuration> configRepository,
                                          IEmailService emailService,
                                          IMediator mediator,
                                          IDateTimeProvider dateTimeProvider)
        {
            _kycAppRepository = kycAppRepository;
            _investorRepository = investorRepository;
            _investorV2Repository = investorV2Repository;
            _configRepository = configRepository;
            _emailService = emailService;
            _mediator = mediator;
            _dateTimeProvider = dateTimeProvider;
            _sendNotificationEmailPepList = new Dictionary<string, string>();
            _subject = "Pep list email notification";
            _content = "";
        }

        public async Task<CheckPepListCommandResult> Handle(CheckPepListCommand request, CancellationToken cancellationToken)
        {
            var utcDateTime = _dateTimeProvider.Parse(request.Date);
            //loop through all kyc app with "rejectReason": null, and not "state": "Rejected"
            var investorList = await _investorRepository.QueryDefinitionAsync(a =>
                                                                      a.Where(c => c.RejectReason == null
                                                                              && c.Nationality == "Thailand"
                                                                              && c.IsThaiIdFrontUploaded == true
                                                                              && c.ThailandIdCardName != null
                                                                              && c.ThailandIdCardLastName != null),
                                                                      cancellationToken);


            var chkPerson = new GetPepListVerificationQueryResult();
            var chkSpouse = new GetPepListVerificationQueryResult();
            var personNameTH = "";
            var spouseName = "";
            var oktaId = "";
            var validStatus = "";
            var content = "";

            //check each investor isValid Peplist or not
            //check spouse in-valid Peplist investor
            foreach (var investor in investorList)
            {
                personNameTH = investor.ThailandIdCardName + " " + investor.ThailandIdCardLastName;
                spouseName = investor.SpouseContact?.GivenName + " " + investor.SpouseContact?.FamilyName;
                oktaId = investor.OktaId;

                if (!string.IsNullOrWhiteSpace(personNameTH))
                {
                    chkPerson = await _mediator.Send(new GetPepListVerificationQuery
                    {
                        Name = personNameTH,
                    }, cancellationToken);
                }
                else
                {
                    chkPerson.IsValid = true;
                }

                if (!string.IsNullOrWhiteSpace(spouseName))
                {
                    chkSpouse = await _mediator.Send(new GetPepListVerificationQuery
                    {
                        Name = spouseName,
                    }, cancellationToken);
                }
                else
                {
                    chkSpouse.IsValid = true;
                }

                //keep all in-valid Peplist investor to templist
                if (!chkPerson.IsValid || !chkSpouse.IsValid)
                {
                    if (!_sendNotificationEmailPepList.ContainsKey(oktaId))
                    {
                        _sendNotificationEmailPepList.Add(oktaId, validStatus);

                        content = await GetEmailContent(utcDateTime, investor, chkPerson.IsValid, chkSpouse.IsValid, cancellationToken);

                        if (string.IsNullOrWhiteSpace(_content))
                        {
                            AddContentHeader();
                        }
                        _content += string.Format("{0}<br />", content);
                    }
                }
            }

            //send email the in-valid list to admin SEC > configuration > type = DailyTradeConfirmationResult
            var emailList = await GetReceiveEmailList(cancellationToken);
            if (_sendNotificationEmailPepList.Any())
            {
                AddContentFooter();
                await _emailService.SendEmailAsync(_subject, _content, emailList);
            }
            else
            {
                //send email if not have any in-valid too.
                _content += "No persons were found in the Pep list.";
                await _emailService.SendEmailAsync(_subject, _content, emailList);
            }

            return new CheckPepListCommandResult() { Status = "success" };
        }

        private void AddContentHeader()
        {
            _content += "<table border='1'><tbody><tr><td>Report Date</td><td>Investor ID</td><td>Investor Name</td><td>Nationality</td><td>Email Address</td><td>Account Opened Date</td><td>Risk Level</td><td>AML Risk Type</td><td>Spouse AML</td></tr>";
        }

        private void AddContentFooter()
        {
            _content += "</tbody></table>";
        }

        private async Task<string> GetEmailContent(DateTime utcDateTime, Investor investor, bool chkPerson, bool chkSpouse, CancellationToken cancellationToken)
        {
            var validPerson = GetValidStatus(chkPerson);
            var validSpouse = GetValidStatus(chkSpouse);
            var investorEmail = investor.EmailAddresses?.FirstOrDefault(e => e.IsPrimary == true).Address ?? "";
            var createDate = investor.CreatedDate;
            var investorV2 = await _investorV2Repository.QueryDefinitionAsync(a =>
                                                                      a.Where(c => c.OktaId == investor.OktaId),
                                                                      cancellationToken);
            var accountRiskLevel = investorV2.FirstOrDefault().AccountRiskLevel;

            return string.Format("<tr><td>{0}</td><td>{1}</td><td>{2}({3} {4})</td><td>{5}</td><td>{6}</td><td>{7}</td><td>{8}</td><td>{9}</td><td>{10}</td></tr>", utcDateTime.ToString("dd/MM/yyyy"), investor.Id, investor.FullName, investor.ThailandIdCardName, investor.ThailandIdCardLastName, investor.Nationality, investorEmail, createDate, accountRiskLevel, validPerson, validSpouse);
        }

        private string GetValidStatus(bool isValid)
        {
            var validStatus = "";
            if (!isValid)
            {
                validStatus += "PEP";
            }
            return validStatus;
        }

        private async Task<string[]> GetReceiveEmailList(CancellationToken cancellationToken)
        {
            var receiveEmailList = await _configRepository.QueryDefinitionAsync(a =>
                                                                      a.Where(c =>
                                                                              c.Type == "DailyTradeConfirmationResult"),
                                                                      cancellationToken);
            return receiveEmailList.Select(c => c.Value).ToArray();
        }
    }
}
