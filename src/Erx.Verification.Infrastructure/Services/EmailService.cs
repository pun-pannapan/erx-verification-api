using Erx.Verification.Application.Interfaces;
using Erx.Verification.Infrastructure.Options;
using Microsoft.Extensions.Options;
using SendGrid;
using SendGrid.Helpers.Mail;
using Serilog;
using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Erx.Verification.Infrastructure.Services
{
    internal class EmailService : IEmailService
    {
        private readonly ISendGridClient _client;
        private readonly ILogger _logger;
        private readonly SendGridOptions _options;

        public EmailService(ISendGridClient client, ILogger logger, IOptions<SendGridOptions> options)
        {
            _client = client;
            _logger = logger;
            _options = options.Value;
        }

        public async Task<bool> SendTemplateEmailAsync(string fromName, string fromEmail, string templateId, object parameters, params string[] toEmails)
        {
            if (!toEmails.Any())
            {
                _logger.Warning("No emails was found");
                return false;
            }

            foreach (var email in toEmails)
            {
                await SendTemplateEmailAsync(fromEmail, templateId, email, parameters, fromName);
            }

            return true;
        }

        public async Task<bool> SendEmailAsync(string subject, string content, params string[] toEmails)
        {
            if (!toEmails.Any())
            {
                _logger.Warning("No emails was found");
                return false;
            }

            _logger
                .ForContext("Emails", toEmails, true)
                .Information("Sending email");

            var message = new SendGridMessage
            {
                From = new EmailAddress("do-not-reply@er-x.io", "ERX Notification"),
                Subject = subject,
                HtmlContent = content,
                PlainTextContent = content
            };
            message.AddTos(toEmails.Select(e => new EmailAddress(e)).ToList());
            var response = await _client.SendEmailAsync(message);
            return response.StatusCode == HttpStatusCode.Accepted;
        }

        public async Task<bool> SendRejectEmailAsync(string toEmail, string fullName)
        {
            return await SendTemplateEmailAsync(
                _options.FromEmail,
                _options.RejectEmailTemplateId,
                toEmail,
                new
                {
                    fullName
                },
                _options.FromName);
        }

        public async Task<bool> SendTradeConfirmationAsync(string toEmail, string name, string datetime, Stream stream)
        {
            return await SendTemplateEmailAsync(
                _options.FromEmail,
                _options.TradeConfirmationTemplateId,
                toEmail,
                new
                {
                    fullName = name,
                    yesterdayDate = datetime
                },
                _options.FromName);
        }

        public async Task<bool> SendIdentityVerificationSuccessAsync(string toEmail, string fullName)
        {
            return await SendTemplateEmailAsync(
                _options.FromEmail,
                _options.IdentityVerificationSuccessTemplateId,
                toEmail,
                new { fullName },
                _options.FromName);
        }

        public async Task<bool> SendReKycNotificationEmailAsync(string toEmail, DateTime date)
        {
            return await SendTemplateEmailAsync(
                _options.FromEmail,
                _options.RenewKycTemplateId,
                toEmail,
                new
                {
                    date_thai = date.ToString("dd MMM yyyy", new System.Globalization.CultureInfo("th-TH")),
                    date_eng = date.ToString("dd-MMM-yyyy"),
                    url = _options.RenewKycUrl
                },
                _options.FromName);
        }

        private async Task<bool> SendTemplateEmailAsync(string fromEmail, string templateId, string toEmail, object parameters = null, string fromName = null)
        {
            _logger
                .ForContext("Emails", toEmail, true)
                .Information("Sending email");
            var message = MailHelper.CreateSingleTemplateEmail(
                new EmailAddress(fromEmail, fromName),
                new EmailAddress(toEmail),
                templateId,
                parameters);
            var response = await _client.SendEmailAsync(message);
            if (response.IsSuccessStatusCode) return response.StatusCode == HttpStatusCode.Accepted;

            var m = await response.Body.ReadAsStringAsync();
            _logger.Error("Send email error - {Message}", m);
            return response.StatusCode == HttpStatusCode.Accepted;
        }
    }
}
