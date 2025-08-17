using Erx.Verification.Application.Interfaces;
using StackExchange.Redis;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace Erx.Verification.Infrastructure.Persistence
{
    internal class CacheDatabase : ICache
    {
        private readonly IDatabase _database;

        public CacheDatabase(IDatabase database)
        {
            _database = database;
        }

        public async Task SetRecordAsync<T>(string key, T value, TimeSpan? expiry = null)
        {
            var trans = _database.CreateTransaction();
            var json = JsonSerializer.Serialize(value);
            await _database.StringSetAsync(key, json, expiry);
            await trans.ExecuteAsync();
        }

        public async Task<T> GetRecordAsync<T>(string key)
        {
            var json = await _database.StringGetAsync(key);
            return string.IsNullOrWhiteSpace(json) ? default : JsonSerializer.Deserialize<T>(json);
        }

        public async Task<T> GetRecordAsync<T>(string key, TimeSpan? expiry)
        {
            var model = await GetRecordAsync<T>(key);
            if (model is null)
            {
                return default;
            }

            expiry ??= TimeSpan.FromMinutes(60);
            await SetRecordAsync(key, model, expiry);
            return model;
        }

        public async Task RemoveAsync(string key)
        {
            var trans = _database.CreateTransaction();
            await _database.KeyDeleteAsync(key);
            await trans.ExecuteAsync();
        }

        public Task<bool> KeyExistsAsync(string key)
        {
            return _database.KeyExistsAsync(key);
        }
    }
}
