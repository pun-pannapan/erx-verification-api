using Erx.Verification.Application.Interfaces;
using Erx.Verification.Application.Options;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using Microsoft.Extensions.Options;
using Serilog;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Investors.Commands.SendPendingKycEmailNotificationCommand
{
    public class SendPendingKycEmailNotificationCommand : IRequest<bool>
    {
    }

    internal class SendPendingKycEmailNotificationCommandHandler : IRequestHandler<SendPendingKycEmailNotificationCommand, bool>
    {
        private readonly ILogger _logger;
        private readonly IVerificationRepository<KycApplication> _kycRepository;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IEmailService _emailService;
        private readonly SendPendingKycEmailOptions _options;

        public SendPendingKycEmailNotificationCommandHandler(
            ILogger logger,
            IVerificationRepository<KycApplication> kycRepository,
            IDateTimeProvider dateTimeProvider,
            IEmailService emailService,
            IOptions<SendPendingKycEmailOptions> options)
        {
            _logger = logger;
            _kycRepository = kycRepository;
            _dateTimeProvider = dateTimeProvider;
            _emailService = emailService;
            _options = options.Value;
        }

        public async Task<bool> Handle(SendPendingKycEmailNotificationCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(_options.TemplateId))
                throw new Exception("Email template Id is null.");

            var currentDateTime = _dateTimeProvider.UtcNow;
            var fromDateTime = currentDateTime.AddDays(-_options.DaysToSend.Max() - 1);
            var toDateTime = currentDateTime.AddDays(-_options.DaysToSend.Min());
            var pendingKycs = await _kycRepository.QueryDefinitionAsync(e => e.Where(a => a.SubmittedDateTime == null
                                                                                         && !a.IsRenewKyc
                                                                                         && a.CreatedDateTime > fromDateTime
                                                                                         && a.CreatedDateTime <= toDateTime),
                                                                                         cancellationToken);

            var emailsToSend = from k in pendingKycs
                               let days = currentDateTime.Subtract(k.CreatedDateTime).Days
                               where _options.DaysToSend.Contains(days) && !string.IsNullOrWhiteSpace(k.EmailAddress)
                               select new { Email = k.EmailAddress, Days = days };

            foreach (var item in emailsToSend)
            {
                var emailResult = await _emailService.SendTemplateEmailAsync(
                                "ERX Notification",
                                "do-not-reply@er-x.io",
                                _options.TemplateId,
                                null,
                                item.Email);
                _logger.Information($"Sent email to {item.Email} result is {emailResult}. No. of pending days is {item.Days}");
            }

            return true;
        }
    }
}
