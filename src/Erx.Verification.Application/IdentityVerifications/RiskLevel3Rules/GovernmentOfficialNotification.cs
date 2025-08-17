using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.IdentityVerifications.RiskLevel3Rules
{
    internal class GovernmentOfficialNotification : INotificationHandler<RiskLevel3Notification>
    {
        private readonly IDateTimeProvider _dateTimeProvider;

        private static readonly HashSet<string> Occupations = new()
        {
            "67079881ef1f48ffba97c8446e5aab47", // Government Official
        };

        private static readonly HashSet<string> BusinessTypes = new()
        {
            "66a462e757854749a36cc03974322f4f", // Judge / Prosecutor
            "a27512d962804f368db78892ed87b178", // Civil Service
            "b6a55071336145889d05e4fcf6560187", // Police / Military Officials
        };

        private static readonly HashSet<string> ExceptJobTitles = new()
        {
            "9cbfe8434fe247019683fabfd993c76b", // Other
        };

        public GovernmentOfficialNotification(IDateTimeProvider dateTimeProvider)
        {
            _dateTimeProvider = dateTimeProvider;
        }

        public Task Handle(RiskLevel3Notification notification, CancellationToken cancellationToken)
        {
            if (notification.Application?.Occupation?.Occupation is null ||
                notification.Application?.Occupation?.BusinessType is null ||
                notification.Application?.Occupation?.JobTitle is null)
                return Task.CompletedTask;

            var occupation = notification.Application.Occupation.Occupation;
            var businessType = notification.Application.Occupation.BusinessType;
            var jobTitle = notification.Application.Occupation.JobTitle;

            if (Occupations.Contains(occupation.Id) &&
                BusinessTypes.Contains(businessType.Id) &&
                !ExceptJobTitles.Contains(jobTitle.Id))
            {
                notification.Reasons.Add(new Reason
                {
                    DateTime = _dateTimeProvider.UtcNow,
                    Message = $"Government official, business type ({businessType.English}), job title ({jobTitle.English})"
                });
            }

            return Task.CompletedTask;
        }
    }
}
