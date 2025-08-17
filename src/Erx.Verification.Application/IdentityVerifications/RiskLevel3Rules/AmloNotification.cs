using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.DataTransferObjects;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.IdentityVerifications.RiskLevel3Rules
{
    internal class AmloNotification : INotificationHandler<RiskLevel3Notification>
    {
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IExternalVerificationService _service;

        public AmloNotification(IDateTimeProvider dateTimeProvider, IExternalVerificationService service)
        {
            _dateTimeProvider = dateTimeProvider;
            _service = service;
        }

        public async Task Handle(RiskLevel3Notification notification, CancellationToken cancellationToken)
        {
            if (notification.Application.Hr02.HasValue ||
                notification.Application.Hr08.HasValue ||
                notification.Application.SpouseHr02.HasValue ||
                notification.Application.SpouseHr08.HasValue)
                return;

            var investorRequest = new ExternalVerificationRequest
            {
                FirstName = notification.Application.FirstNameThai ?? notification.Application.FirstNameEnglish,
                LastName = notification.Application.LastNameThai ?? notification.Application.LastNameEnglish,
                MiddleName = notification.Application.MiddleNameThai ?? notification.Application.MiddleNameEnglish,
                PassportNo = notification.Application.Passport?.PassportNumber,
                NationalIdCardNumber = notification.Application.NationalIdCard?.IdCardNumber
            };
            var investorResult = await _service.AmloAsync(investorRequest);

            if (!investorResult.IsError && !investorResult.IsValid)
            {
                notification.Reasons.Add(new Reason
                {
                    DateTime = _dateTimeProvider.UtcNow,
                    Message = $"AMLO Report - {investorResult.Description}"
                });
            }

            notification.Application.Hr02 = investorResult.Description.ToUpperInvariant().Contains("HR02");
            notification.Application.Hr08 = investorResult.Description.ToUpperInvariant().Contains("HR08");

            if (notification.Application?.Family?.Spouse is null) return;

            var spouse = notification.Application.Family.Spouse;
            var spouseRequest = new ExternalVerificationRequest
            {
                FirstName = spouse.FirstName,
                LastName = spouse.LastName,
                MiddleName = spouse.MiddleName
            };

            var spouseResult = await _service.AmloAsync(spouseRequest);

            if (!spouseResult.IsError && !spouseResult.IsValid)
            {
                notification.Reasons.Add(new Reason
                {
                    DateTime = _dateTimeProvider.UtcNow,
                    Message = $"AMLO Report Spouse - {spouseResult.Description}"
                });
            }

            notification.Application.SpouseHr02 = spouseResult.Description.ToUpperInvariant().Contains("HR02");
            notification.Application.SpouseHr08 = spouseResult.Description.ToUpperInvariant().Contains("HR08");
        }
    }
}
