using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Attributes;
using Erx.Verification.Domain.Models;
using Erx.Verification.Infrastructure.Options;
using FluentValidation;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Cosmos.Linq;
using Microsoft.Extensions.Options;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Infrastructure.Persistence
{
    internal abstract class CosmosRepository<TEntity> : IRepository<TEntity> where TEntity : IBaseModel
    {
        private readonly CosmosClient _cosmosClient;
        private readonly CosmosDbOption _cosmosDbOption;
        private Container _container;
        private readonly IEnumerable<IValidator<TEntity>> _validators;
        private readonly ILogger _logger;

        protected abstract string DatabaseName { get; }

        protected CosmosRepository(
            CosmosClient cosmosClient,
            IOptions<CosmosDbOption> cosmosDbOption,
            IEnumerable<IValidator<TEntity>> validators,
            ILogger logger)
        {
            _cosmosClient = cosmosClient;
            _validators = validators;
            _logger = logger;
            _cosmosDbOption = cosmosDbOption.Value;
        }

        public async Task CreateEntityAsync(params TEntity[] entities)
        {
            foreach (var entity in entities)
            {
                ValidateModel(entity);
            }

            var container = await GetContainerAsync();

            foreach (var entity in entities)
            {
                await container.CreateItemAsync(entity);
            }
        }

        public Task<TEntity> GetEntityByIdAsync(string id, TimeSpan? expiry = null, bool skipCache = false)
        {
            return GetEntityByIdAsync(id, id, expiry);
        }

        public async Task<TEntity> GetEntityByIdAsync(string id, string partitionKey, TimeSpan? expiry = null, bool skipCache = false)
        {
            try
            {
                var container = await GetContainerAsync();
                var item = await container.ReadItemAsync<TEntity>(id, new PartitionKey(partitionKey));
                return item.Resource;
            }
            catch (CosmosException e)
            {
                return e.StatusCode switch
                {
                    HttpStatusCode.NotFound => default,
                    _ => throw e
                };
            }
        }

        public async Task UpdateEntityAsync(params TEntity[] entities)
        {
            foreach (var entity in entities)
            {
                ValidateModel(entity);
            }

            var container = await GetContainerAsync();

            foreach (var entity in entities)
            {
                await container.UpsertItemAsync(entity);
            }
        }

        public async Task DeleteAsync(string id, string partitionKey)
        {
            var container = await GetContainerAsync();
            await container.DeleteItemAsync<TEntity>(id, new PartitionKey(partitionKey));
        }

        public async Task<IQueryable<TEntity>> QueryAsync(Func<TEntity, bool> predicate = null)
        {
            var container = await GetContainerAsync();
            var query = container.GetItemLinqQueryable<TEntity>(true);
            var entities = predicate is null
                ? query.Select(e => e)
                : query.Where(predicate);

            return entities.AsQueryable();
        }

        public async IAsyncEnumerable<List<TEntity>> QueryDefinitionPascalCaseAsyncEnumerable(
            Func<IOrderedQueryable<TEntity>, IQueryable<TEntity>> predicate = null,
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var container = await GetContainerAsync();
            var query = container.GetItemLinqQueryable<TEntity>(true, linqSerializerOptions: new CosmosLinqSerializerOptions
            {
                PropertyNamingPolicy = CosmosPropertyNamingPolicy.Default
            });
            predicate ??= models => models.Select(e => e);
            var definition = predicate.Invoke(query).ToQueryDefinition();
            _logger.Debug("Query: {Query}", definition.QueryText);
            var iterator = container.GetItemQueryIterator<TEntity>(definition);

            while (iterator.HasMoreResults)
            {
                var response = await iterator.ReadNextAsync(cancellationToken);
                _logger.Debug("CosmosDB RequestCharge: {RequestCharge}", response.RequestCharge);
                var result = new List<TEntity>(response);
                yield return result;
            }
        }

        public async IAsyncEnumerable<List<TEntity>> QueryDefinitionAsyncEnumerable(
            Func<IOrderedQueryable<TEntity>, IQueryable<TEntity>> predicate = null,
            [EnumeratorCancellation] CancellationToken cancellationToken = default)
        {
            var container = await GetContainerAsync();
            var query = container.GetItemLinqQueryable<TEntity>(true);
            predicate ??= models => models.Select(e => e);
            var definition = predicate.Invoke(query).ToQueryDefinition();
            _logger.Debug("Query: {Query}", definition.QueryText);
            var iterator = container.GetItemQueryIterator<TEntity>(definition);

            while (iterator.HasMoreResults)
            {
                var response = await iterator.ReadNextAsync(cancellationToken);
                _logger.Debug("CosmosDB RequestCharge: {RequestCharge}", response.RequestCharge);
                var result = new List<TEntity>(response);
                yield return result;
            }
        }

        public async Task<IQueryable<TEntity>> QueryDefinitionAsync(
            Func<IOrderedQueryable<TEntity>, IQueryable<TEntity>> predicate = null,
            CancellationToken cancellationToken = default)
        {
            var result = new List<TEntity>();
            predicate ??= e => e.Select(f => f);
            await foreach (var items in QueryDefinitionAsyncEnumerable(predicate, cancellationToken))
            {
                result.AddRange(items);
            }

            return result.AsQueryable();
        }

        private async Task<Container> GetContainerAsync()
        {
            if (_container is not null) return _container;

            var type = typeof(TEntity);
            var databaseResponse = await _cosmosClient.CreateDatabaseIfNotExistsAsync(DatabaseName, _cosmosDbOption.Throughput);
            var containerNameAttribute = (ContainerNameAttribute)type.GetCustomAttribute(typeof(ContainerNameAttribute));
            var containerName = containerNameAttribute is null ? type.Name.ToLowerInvariant() : containerNameAttribute.Name;
            var index = containerName.IndexOf("`", StringComparison.Ordinal);
            if (index > -1)
            {
                containerName = containerName[..index];
            }

            var partitionKey = GetPartitionKey();
            var containerResponse = await databaseResponse.Database.CreateContainerIfNotExistsAsync(containerName, partitionKey);
            _container = containerResponse.Container;
            return _container;
        }

        private static string GetPartitionKey()
        {
            var type = typeof(TEntity);
            var properties = type.GetProperties();
            var partitionKey = string.Empty;
            foreach (var propertyInfo in properties)
            {
                var pk = (PartitionKeyAttribute)propertyInfo.GetCustomAttribute(typeof(PartitionKeyAttribute));
                if (pk is null)
                {
                    continue;
                }

                partitionKey = propertyInfo.Name;
                partitionKey = (pk.IsCaseSensitive
                    ? partitionKey[..1]
                    : partitionKey[..1].ToLowerInvariant()) + partitionKey[1..];
                break;
            }

            return string.IsNullOrWhiteSpace(partitionKey) ? "/id" : $"/{partitionKey}";
        }

        private void ValidateModel(TEntity data)
        {
            var failures = _validators
                .Select(e => e.Validate(data))
                .SelectMany(e => e.Errors)
                .Where(e => e is not null)
                .ToList();

            if (failures.Any())
            {
                _logger.ForContext("Entity", data, true)
                    .Warning("Create {Type} validation error", data.GetType().Name);
                throw new ValidationException(failures);
            }
        }
    }
}
