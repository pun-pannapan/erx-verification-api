using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.IdentityVerifications.RiskLevel3Rules
{
    internal class PoliticallyExposedPersonNotification : INotificationHandler<RiskLevel3Notification>
    {
        private readonly IDateTimeProvider _dateTimeProvider;

        public PoliticallyExposedPersonNotification(IDateTimeProvider dateTimeProvider)
        {
            _dateTimeProvider = dateTimeProvider;
        }

        public Task Handle(RiskLevel3Notification notification, CancellationToken cancellationToken)
        {
            if (notification.Application?.Family?.Pep?.IsPep ?? false)
            {
                notification.Reasons.Add(new Reason
                {
                    DateTime = _dateTimeProvider.UtcNow,
                    Message = $"PEP - {notification.Application?.Family?.Pep?.Name} : {notification.Application?.Family?.Pep?.Relationship?.English}"
                });
            }

            return Task.CompletedTask;
        }
    }
}
