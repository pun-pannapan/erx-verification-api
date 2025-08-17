using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Infrastructure.Persistence
{
    internal class MasterDataCacheRepository<TEntity> : IMasterDataRepository<TEntity> where TEntity : MasterData
    {
        private readonly ICache _cache;
        private readonly IMasterDataRepository<TEntity> _repository;

        public MasterDataCacheRepository(ICache cache, IMasterDataRepository<TEntity> repository)
        {
            _cache = cache;
            _repository = repository;
        }

        public async Task<TEntity> GetEntityByIdAsync(string id, TimeSpan? expiry = null, bool skipCache = false)
        {
            if (string.IsNullOrWhiteSpace(id)) return default;
            var key = $"{nameof(MasterDataCacheRepository<TEntity>)}.{nameof(GetEntityByIdAsync)}.{id}";
            if (!skipCache && await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<TEntity>(key);
                return cached;
            }

            var result = await _repository.GetEntityByIdAsync(id, expiry);
            await _cache.SetRecordAsync(key, result, expiry ?? TimeSpan.FromMinutes(10));
            return result;
        }

        public async Task<TEntity> GetEntityByIdAsync(string id, string partitionKey, TimeSpan? expiry = null, bool skipCache = false)
        {
            if (string.IsNullOrWhiteSpace(id)) return default;
            var key = $"{nameof(MasterDataCacheRepository<TEntity>)}.{nameof(GetEntityByIdAsync)}.{partitionKey}.{id}";
            if (!skipCache && await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<TEntity>(key);
                return cached;
            }

            var result = await _repository.GetEntityByIdAsync(id, partitionKey, expiry);
            await _cache.SetRecordAsync(key, result, expiry ?? TimeSpan.FromMinutes(10));
            return result;
        }

        public async Task<TEntity> GetEntityByIdAsync(string id, MasterDataType type, TimeSpan? expiry = null)
        {
            if (string.IsNullOrWhiteSpace(id)) return default;
            var key = $"{nameof(MasterDataCacheRepository<TEntity>)}.{nameof(GetEntityByIdAsync)}.{type}.{id}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<TEntity>(key);
                return cached;
            }

            var result = await _repository.GetEntityByIdAsync(id, type, expiry);
            expiry ??= TimeSpan.FromMinutes(10);
            await _cache.SetRecordAsync(key, result, expiry);
            return result;
        }

        public Task CreateEntityAsync(params TEntity[] entities) => _repository.CreateEntityAsync(entities);

        public Task UpdateEntityAsync(params TEntity[] entities) => _repository.UpdateEntityAsync(entities);

        public Task DeleteAsync(string id, string partitionKey) => _repository.DeleteAsync(id, partitionKey);

        public Task<IQueryable<TEntity>> QueryAsync(Func<TEntity, bool> predicate = null) => _repository.QueryAsync(predicate);

        public IAsyncEnumerable<List<TEntity>> QueryDefinitionPascalCaseAsyncEnumerable(
            Func<IOrderedQueryable<TEntity>, IQueryable<TEntity>> predicate = null,
            CancellationToken cancellationToken = default) =>
            _repository.QueryDefinitionPascalCaseAsyncEnumerable(predicate, cancellationToken);

        public Task<IQueryable<TEntity>> QueryDefinitionAsync(
            Func<IOrderedQueryable<TEntity>, IQueryable<TEntity>> predicate = null,
            CancellationToken cancellationToken = default) =>
            _repository.QueryDefinitionAsync(predicate, cancellationToken);

        public IAsyncEnumerable<List<TEntity>> QueryDefinitionAsyncEnumerable(
            Func<IOrderedQueryable<TEntity>, IQueryable<TEntity>> predicate = null,
            CancellationToken cancellationToken = default) =>
            _repository.QueryDefinitionAsyncEnumerable(predicate, cancellationToken);

        public async Task<TEntity> GetEntityByCodeAsync(string code, MasterDataType type, TimeSpan? expiry = null, CancellationToken token = default)
        {
            if (string.IsNullOrWhiteSpace(code)) return default;
            var key = $"{nameof(MasterDataCacheRepository<TEntity>)}.{nameof(GetEntityByCodeAsync)}.{type}.{code}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<TEntity>(key);
                return cached;
            }

            var result = await _repository.GetEntityByCodeAsync(code, type, expiry, token);
            expiry ??= TimeSpan.FromMinutes(10);
            await _cache.SetRecordAsync(key, result, expiry);
            return result;
        }

        public async Task<TEntity> GetEntityByNameAsync(string name, MasterDataType type, TimeSpan? expiry = null, CancellationToken token = default)
        {
            if (string.IsNullOrWhiteSpace(name)) return default;
            var key = $"{nameof(MasterDataCacheRepository<TEntity>)}.{nameof(GetEntityByNameAsync)}.{type}.{name}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<TEntity>(key);
                return cached;
            }

            var result = await _repository.GetEntityByNameAsync(name, type, expiry, token);
            expiry ??= TimeSpan.FromMinutes(10);
            await _cache.SetRecordAsync(key, result, expiry);
            return result;
        }

        public async Task<TEntity> GetEntityByNameLikeAsync(string name, MasterDataType type, TimeSpan? expiry = null, CancellationToken token = default)
        {
            if (string.IsNullOrWhiteSpace(name)) return default;
            var key = $"{nameof(MasterDataCacheRepository<TEntity>)}.{nameof(GetEntityByNameLikeAsync)}.{type}.{name}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<TEntity>(key);
                return cached;
            }

            var result = await _repository.GetEntityByNameLikeAsync(name, type, expiry, token);
            expiry ??= TimeSpan.FromMinutes(10);
            await _cache.SetRecordAsync(key, result, expiry);
            return result;
        }

        public async Task<List<TEntity>> GetChildrenAsync(string id, MasterDataType childrenType, TimeSpan? expiry = null,
            CancellationToken token = default)
        {
            if (string.IsNullOrWhiteSpace(id)) return default;
            var key = $"{nameof(MasterDataCacheRepository<TEntity>)}.{nameof(GetChildrenAsync)}.{childrenType}.{id}";
            if (await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<List<TEntity>>(key);
                return cached;
            }

            var result = await _repository.GetChildrenAsync(id, childrenType, expiry, token);
            expiry ??= TimeSpan.FromMinutes(10);
            await _cache.SetRecordAsync(key, result, expiry);
            return result;
        }

        public async Task<MasterDataWithDescription> GetEntityWithDescriptionAsync(
            string id,
            MasterDataType type,
            string description,
            TimeSpan? expiry = null)
        {
            if (string.IsNullOrWhiteSpace(id)) return default;
            var entity = await GetEntityByIdAsync(id, type.ToString(), expiry) ??
                         await GetEntityByCodeAsync(id, type, expiry);
            var result = new MasterDataWithDescription
            {
                ParentIds = entity.ParentIds,
                IsDeleted = entity.IsDeleted,
                English = entity.English,
                Id = entity.Id,
                Type = entity.Type,
                Thai = entity.Thai,
                Code = entity.Code,
                ModifiedDateTime = entity.ModifiedDateTime,
                CreatedDateTime = entity.CreatedDateTime,
                Description = description
            };
            return result;
        }
    }
}
