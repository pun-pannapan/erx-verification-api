using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.IdentityVerifications.RiskLevel3Rules
{
    internal class SpouseOccupationNotification : INotificationHandler<RiskLevel3Notification>
    {
        private readonly IDateTimeProvider _dateTimeProvider;

        public SpouseOccupationNotification(IDateTimeProvider dateTimeProvider)
        {
            _dateTimeProvider = dateTimeProvider;
        }

        public Task Handle(RiskLevel3Notification notification, CancellationToken cancellationToken)
        {
            if (notification.Application?.Family?.Spouse?.IsRisk3Occupation ?? false)
            {
                notification.Reasons.Add(new Reason
                {
                    DateTime = _dateTimeProvider.UtcNow,
                    Message = "Spouse occupation"
                });
            }

            return Task.CompletedTask;
        }
    }
}
