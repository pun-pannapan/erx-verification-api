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
    internal class AreaNotification : INotificationHandler<RiskLevel3Notification>
    {
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IMasterDataRepository<SubDistrictMasterData> _repository;

        public AreaNotification(IDateTimeProvider dateTimeProvider, IMasterDataRepository<SubDistrictMasterData> repository)
        {
            _dateTimeProvider = dateTimeProvider;
            _repository = repository;
        }

        public async Task Handle(RiskLevel3Notification notification, CancellationToken cancellationToken)
        {
            await CheckAsync(notification.Reasons, notification.Application?.Address?.Current?.ThailandAddress?.SubDistrict, "current address");
            await CheckAsync(notification.Reasons, notification.Application?.Address?.HouseRegisteredAddress?.ThailandAddress?.SubDistrict, "house registered");
            await CheckAsync(notification.Reasons, notification.Application?.Occupation?.CompanyAddress?.ThailandAddress?.SubDistrict, "work address");
        }

        private async Task CheckAsync(ICollection<Reason> reasons, SubDistrictMasterData subDistrict, string address)
        {
            if (subDistrict is null) return;
            var s = await _repository.GetEntityByIdAsync(subDistrict.Id, MasterDataType.SubDistrict);
            if (!s.IsRiskLevel3) return;
            reasons.Add(new Reason
            {
                Message = $"High risk area ({address}) sub-district ({subDistrict.English}) postal code ({subDistrict.PostalCode})",
                DateTime = _dateTimeProvider.UtcNow
            });
        }
    }
}
