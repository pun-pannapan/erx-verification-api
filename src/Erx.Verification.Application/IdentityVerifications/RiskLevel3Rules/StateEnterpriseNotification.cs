using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.IdentityVerifications.RiskLevel3Rules
{
    internal class StateEnterpriseNotification : INotificationHandler<RiskLevel3Notification>
    {
        private readonly IDateTimeProvider _dateTimeProvider;

        private static readonly HashSet<string> Occupations = new()
        {
            "6e9abbd9edcd4e1b9927dbb49fae06f9", // State Enterprise Employee
        };

        private static readonly HashSet<string> ExceptJobTitles = new()
        {
            "9cbfe8434fe247019683fabfd993c76b", // Other
        };

        public StateEnterpriseNotification(IDateTimeProvider dateTimeProvider)
        {
            _dateTimeProvider = dateTimeProvider;
        }

        public Task Handle(RiskLevel3Notification notification, CancellationToken cancellationToken)
        {
            if (notification.Application?.Occupation?.Occupation is null ||
                notification.Application?.Occupation?.JobTitle is null)
                return Task.CompletedTask;

            var occupation = notification.Application.Occupation.Occupation;
            var jobTitle = notification.Application.Occupation.JobTitle;

            if (Occupations.Contains(occupation.Id) && !ExceptJobTitles.Contains(jobTitle.Id))
            {
                notification.Reasons.Add(new Reason
                {
                    DateTime = _dateTimeProvider.UtcNow,
                    Message = $"State Enterprise Employee, job title ({jobTitle.English})"
                });
            }

            return Task.CompletedTask;
        }
    }
}
