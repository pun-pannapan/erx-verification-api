using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models.Verification.Kyc;
using MediatR;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.IdentityVerifications.RiskLevel3Rules
{
    internal class OccupationNotification : INotificationHandler<RiskLevel3Notification>
    {
        private readonly IDateTimeProvider _dateTimeProvider;

        private static readonly HashSet<string> Occupations = new()
        {
            "5943921ce8da4fb081d1df43b85f9135", // Business Owner / Commerce
            "9b917ca1a2ea4b7d914eda054fc83e53", // Family Business
        };

        private static readonly HashSet<string> BusinessTypes = new()
        {
            "811190b5d28b47c9ad3d0517c5d98eab", // Jewelry / Gold Trading
            "7b2c0843f66c4592aaa891987fdfabc2", // Jewelry / Gold Trading
            "8340e041e6fd4fe89c5927bc2917802e", // Antique Trading
            "9cd6a3500d46497ca6e33365ad690eb6", // Antique Trading
            "056f17942dad48408f7bc1fca471819b", // Foreign Currency Exchange
            "492d0d1ff7df4a15bfcb8611e5b15bdc", // Foreign Currency Exchange
            "d332d95655404088a5ff079116215e46", // Domestic or International Money Transfer
            "96e84830747647febb785bca1000ede0", // Domestic or International Money Transfer
            "187165e28c58437dbdc63b85bacdd34c", // Casino / Gambling
            "8031680113014d4a99d1d7e1feee8bef", // Casino / Gambling
            "0f62e4141f4c4f42829a00ea27274d78", // Entertainment Business
            "55ad78b0125a444386f725868b9e90c0", // Entertainment Business
            "3774e0f29f714ec9bc0e4d86bc91fb0e", // Armament
            "dbf0b844ed9d44e38407dd0bb320e1f1", // Armament
            "90971e93fce446c1b631a2bd02b2d827", // Recruitment Agency
            "4a4369ae49cf493fb50b41021e697de5", // Recruitment Agency
            "769fceb8c75c44528c14746a1dc2ccb7", // Travel Industry/ Travel Agency
            "e8bc48778e4c421990aa9be976598b6c", // Travel Industry/ Travel Agency
            "c066d8550c8c4c7ca20d1d5fc2a0118b", // Digital Asset
            "3c202e0fa6d047f5ab7f08783433238f", // Digital Asset
        };

        public OccupationNotification(IDateTimeProvider dateTimeProvider)
        {
            _dateTimeProvider = dateTimeProvider;
        }

        public Task Handle(RiskLevel3Notification notification, CancellationToken cancellationToken)
        {
            if (notification.Application?.Occupation?.Occupation is null ||
                notification.Application?.Occupation?.BusinessType is null)
                return Task.CompletedTask;

            var occupation = notification.Application.Occupation.Occupation;
            var businessType = notification.Application.Occupation.BusinessType;
            if (Occupations.Contains(occupation.Id) && BusinessTypes.Contains(businessType.Id))
            {
                notification.Reasons.Add(new Reason
                {
                    DateTime = _dateTimeProvider.UtcNow,
                    Message = $"Investor occupation ({occupation.English}), business type ({businessType.English})"
                });
            }

            return Task.CompletedTask;
        }
    }
}
