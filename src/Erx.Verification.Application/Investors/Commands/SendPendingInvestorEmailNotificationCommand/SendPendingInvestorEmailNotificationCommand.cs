using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Exchange;
using ERX.Axis.Data;
using MediatR;
using Microsoft.Extensions.Configuration;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Investors.Commands.SendPendingInvestorEmailNotificationCommand
{
    public class SendPendingInvestorEmailNotificationCommand : IRequest<bool>
    {
    }

    internal class SendPendingInvestorEmailNotificationCommandHandler : IRequestHandler<SendPendingInvestorEmailNotificationCommand, bool>
    {
        private readonly IExchangeRepository<Investor> _repo;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;
        private readonly ILogger _logger;

        public SendPendingInvestorEmailNotificationCommandHandler(
            IExchangeRepository<Investor> repo,
            IDateTimeProvider dateTimeProvider,
            IEmailService emailService,
            IConfiguration configuration,
            ILogger logger)
        {
            _repo = repo;
            _dateTimeProvider = dateTimeProvider;
            _emailService = emailService;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<bool> Handle(SendPendingInvestorEmailNotificationCommand request, CancellationToken cancellationToken)
        {
            var numberOfPendingDaysSettings = _configuration["PendingInvestorEmailNotification:NoOfPendingDays"]?.Split(',');
            if (numberOfPendingDaysSettings is null || !numberOfPendingDaysSettings.Any())
                throw new Exception("PendingInvestorEmailNotification:NoOfPendingDays setting is missing or invalid.");

            var dayToSendEmail = new List<int>();
            foreach (var day in numberOfPendingDaysSettings)
            {
                if (string.IsNullOrWhiteSpace(day))
                    continue;

                if (int.TryParse(day, out var result))
                    dayToSendEmail.Add(result);
                else
                    throw new Exception("PendingInvestorEmailNotification:NoOfPendingDays setting is invalid.");
            }

            var templateId = _configuration["SendGrid:PendingInvestorNotificationTemplateId"];
            if (string.IsNullOrWhiteSpace(templateId))
                throw new Exception("Email template Id is null.");

            var currentDateTime = _dateTimeProvider.UtcNow;
            var investors = await _repo.QueryDefinitionAsync(e => e.Where(i =>
                                        i.AccountClosedDate == null
                                        && i.RejectReason == null
                                        && !i.IsRejectEmailSent
                                        && (i.Approve2 == null || i.Approve2.ApproveStatus != ApproveStatus.Rejected)
                                        && !i.IsRiskLevel3
                                        && !i.IsSubmitConfirmed),
                                        cancellationToken);

            var matchedInvestors = investors?.Where(i => dayToSendEmail.Contains((currentDateTime - i.CreatedDate).Days));
            if (matchedInvestors is null || !matchedInvestors.Any())
            {
                _logger.Information("There is no pending investors matching the conditions.");
                return true;
            }

            foreach (var investor in matchedInvestors)
            {
                var toEmail = investor.EmailAddresses.FirstOrDefault(e => e.IsPrimary)?.Address;
                if (string.IsNullOrWhiteSpace(toEmail))
                    continue;

                var emailResult = await _emailService.SendTemplateEmailAsync(
                                "ERX Notification",
                                "do-not-reply@er-x.io",
                                templateId,
                                null,
                                toEmail);
                _logger.Information($"Sent email to {toEmail} result is {true}. No. of pending days is {(currentDateTime - investor.CreatedDate).Days}");
            }
            return true;
        }
    }
}
