using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.ApexObjects;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Erx.Verification.Infrastructure.Apex
{
    internal class ApexCacheService : IApexService
    {
        private readonly IApexService _apexService;
        private readonly ICache _cache;

        public ApexCacheService(IApexService apexService, ICache cache)
        {
            _apexService = apexService;
            _cache = cache;
        }

        public Task LoyaltyEnable(int accountId, string accountName, bool isEnable) =>
            _apexService.LoyaltyEnable(accountId, accountName, isEnable);

        public async Task<ApexGetLevel1> GetLevel1Async(int instrumentId)
        {
            var key = $"{nameof(ApexCacheService)}.{nameof(GetLevel1Async)}.{instrumentId}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<ApexGetLevel1>(key);
                return cached;
            }

            var value = await _apexService.GetLevel1Async(instrumentId);
            if (value is null) return default;

            await _cache.SetRecordAsync(key, value, TimeSpan.FromMinutes(10));
            return value;
        }

        public Task<List<ApexAccountPosition>> GetAccountPositionsAsync(int accountId) =>
            _apexService.GetAccountPositionsAsync(accountId);

        public Task<List<ApexAccountInfo>> GetAccountInfosAsync(string oktaId, bool throwIfNotSuccess = true) =>
            _apexService.GetAccountInfosAsync(oktaId, throwIfNotSuccess);

        public Task UpdateAccountInfoAsync(ApexAccountInfo account) =>
            _apexService.UpdateAccountInfoAsync(account);

        public Task SetUserInfoAsync(ApexUserInfoResponse user) =>
            _apexService.SetUserInfoAsync(user);

        public Task<ApexUserInfoResponse> GetUserInfoAsync(string oktaId, string email = null) =>
            _apexService.GetUserInfoAsync(oktaId, email);

        public Task<ApexUserInfoResponse> RegisterUserAsync(string oktaId, string email) =>
            _apexService.RegisterUserAsync(oktaId, email);

        public Task<bool> CancelAllOrdersAsync(int accountId) =>
            _apexService.CancelAllOrdersAsync(accountId);
    }
}
