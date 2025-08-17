using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.IdentityVerifications.RiskLevel3Rules
{
    internal class CountryRuleNotification : INotificationHandler<RiskLevel3Notification>
    {
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMasterDataRepository<CountryMasterData> _repository;

        public CountryRuleNotification(IDateTimeProvider dateTimeProvider, IMasterDataRepository<CountryMasterData> repository)
        {
            _dateTimeProvider = dateTimeProvider;
            _repository = repository;
        }

        public async Task Handle(RiskLevel3Notification notification, CancellationToken cancellationToken)
        {
            await CheckAsync(notification.Reasons, notification.Application?.Address?.Current?.Country, "current address");
            await CheckAsync(notification.Reasons, notification.Application?.Address?.HouseRegisteredAddress?.Country, "house registered");
        }

        private async Task CheckAsync(ICollection<Reason> reasons, CountryMasterData country, string address)
        {
            if (country is null) return;
            var c = await _repository.GetEntityByIdAsync(country.Id, MasterDataType.Country);
            if (!c.IsRiskLevel3) return;
            reasons.Add(new Reason
            {
                Message = $"High risk country ({address}) - {country.CountryShortName}",
                DateTime = _dateTimeProvider.UtcNow
            });
        }
    }
}
