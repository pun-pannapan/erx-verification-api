using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.IdentityVerifications.RiskLevel3Rules
{
    internal class PriestMonkNotification : INotificationHandler<RiskLevel3Notification>
    {
        private readonly IDateTimeProvider _dateTimeProvider;

        private static readonly HashSet<string> Occupations = new()
        {
            "de06be8759434e5fbb8e861ad4636524", // Buddhist Monk / Priest
        };

        public PriestMonkNotification(IDateTimeProvider dateTimeProvider)
        {
            _dateTimeProvider = dateTimeProvider;
        }

        public Task Handle(RiskLevel3Notification notification, CancellationToken cancellationToken)
        {
            if (notification.Application?.Occupation?.Occupation is null)
                return Task.CompletedTask;

            var occupation = notification.Application.Occupation.Occupation;

            if (Occupations.Contains(occupation.Id))
            {
                notification.Reasons.Add(new Reason
                {
                    DateTime = _dateTimeProvider.UtcNow,
                    Message = "Buddhist Monk / Priest"
                });
            }

            return Task.CompletedTask;
        }
    }
}
