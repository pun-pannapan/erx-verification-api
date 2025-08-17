using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Infrastructure.Persistence
{
    internal class VerificationCacheRepository<TEntity> : IVerificationRepository<TEntity> where TEntity : IBaseModel
    {
        private readonly ICache _cache;
        private readonly IVerificationRepository<TEntity> _repository;
        private readonly string _cacheKey = $"{nameof(VerificationCacheRepository<TEntity>)}.{typeof(TEntity).Name}";
        public VerificationCacheRepository(ICache cache, IVerificationRepository<TEntity> repository)
        {
            _cache = cache;
            _repository = repository;
        }

        public async Task<TEntity> GetEntityByIdAsync(string id, TimeSpan? expiry = null, bool skipCache = false)
        {
            if (string.IsNullOrWhiteSpace(id)) return default;
            var key = $"{_cacheKey}.{id}";
            if (!skipCache && await _cache.KeyExistsAsync(key))
            {
                var cachedModel = await _cache.GetRecordAsync<TEntity>(key);
                return cachedModel;
            }

            var result = await _repository.GetEntityByIdAsync(id, expiry);
            await _cache.SetRecordAsync(key, result, expiry ?? TimeSpan.FromMinutes(10));
            return result;
        }

        public async Task<TEntity> GetEntityByIdAsync(string id, string partitionKey, TimeSpan? expiry = null, bool skipCache = false)
        {
            if (string.IsNullOrWhiteSpace(id)) return default;
            var key = $"{_cacheKey}.{id}";
            if (!skipCache && await _cache.KeyExistsAsync(key))
            {
                var cached = await _cache.GetRecordAsync<TEntity>(key);
                return cached;
            }

            var result = await _repository.GetEntityByIdAsync(id, partitionKey, expiry);
            await _cache.SetRecordAsync(key, result, expiry ?? TimeSpan.FromMinutes(10));
            return result;
        }

        public Task CreateEntityAsync(params TEntity[] entities) => _repository.CreateEntityAsync(entities);

        public async Task UpdateEntityAsync(params TEntity[] entities)
        {
            await _repository.UpdateEntityAsync(entities);

            foreach (var model in entities)
            {
                await _cache.RemoveAsync($"{_cacheKey}.{model.Id}");
            }
        }

        public async Task DeleteAsync(string id, string partitionKey)
        {
            await _repository.DeleteAsync(id, partitionKey);
            await _cache.RemoveAsync($"{_cacheKey}.{id}");
        }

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
    }
}
