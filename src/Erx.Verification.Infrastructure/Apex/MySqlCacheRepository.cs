using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.MySqlObjects;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Erx.Verification.Infrastructure.Apex
{
    internal class MySqlCacheRepository : IMySqlRepository
    {
        private readonly ICache _cache;
        private readonly IMySqlRepository _mySqlRepository;

        public MySqlCacheRepository(IMySqlRepository mySqlRepository, ICache cache)
        {
            _mySqlRepository = mySqlRepository;
            _cache = cache;
        }

        public async Task<Dictionary<string, int>> GetAccountIdsDictionaryAsync()
        {
            var key = $"{nameof(MySqlCacheRepository)}.{nameof(GetAccountIdsDictionaryAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<Dictionary<string, int>>(key);
                return cached;
            }

            var value = await _mySqlRepository.GetAccountIdsDictionaryAsync();
            if (value is null) return default;

            await _cache.SetRecordAsync(key, value, TimeSpan.FromMinutes(10));
            return value;
        }

        public async Task<Dictionary<int, string>> GetUsernamesDictionaryAsync()
        {
            var key = $"{nameof(MySqlCacheRepository)}.{nameof(GetUsernamesDictionaryAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<Dictionary<int, string>>(key);
                return cached;
            }

            var value = await _mySqlRepository.GetUsernamesDictionaryAsync();
            if (value is null) return default;

            await _cache.SetRecordAsync(key, value, TimeSpan.FromMinutes(10));
            return value;
        }

        public async Task<AccountInformation> GetAccountInformationAsync(string oktaId, bool isCache = true)
        {
            var key = $"{nameof(MySqlCacheRepository)}.{nameof(GetAccountInformationAsync)}.{oktaId}";
            if (isCache && await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<AccountInformation>(key);
                return cached;
            }

            var value = await _mySqlRepository.GetAccountInformationAsync(oktaId);
            if (value is null) return default;

            await _cache.SetRecordAsync(key, value, TimeSpan.FromMinutes(10));
            return value;
        }

        public async Task<LoyaltyProductInformation> GetLoyaltyTokenInformationAsync()
        {
            var key = $"{nameof(MySqlCacheRepository)}.{nameof(GetLoyaltyTokenInformationAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<LoyaltyProductInformation>(key);
                return cached;
            }

            var value = await _mySqlRepository.GetLoyaltyTokenInformationAsync();
            if (value is null) return default;

            await _cache.SetRecordAsync(key, value, TimeSpan.FromMinutes(30));
            return value;
        }

        public Task<List<Position>> GetAccountPositionsAsync(int accountId) =>
            _mySqlRepository.GetAccountPositionsAsync(accountId);

        public async Task<List<Instrument>> GetInstrumentsAsync()
        {
            var key = $"{nameof(MySqlCacheRepository)}.{nameof(GetInstrumentsAsync)}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<List<Instrument>>(key);
                return cached;
            }

            var value = await _mySqlRepository.GetInstrumentsAsync();
            if (value is null) return default;

            await _cache.SetRecordAsync(key, value, TimeSpan.FromMinutes(30));
            return value;
        }
    }
}
