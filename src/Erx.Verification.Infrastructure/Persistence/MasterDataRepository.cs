using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using Erx.Verification.Domain.Models.Verification.MasterData;
using Erx.Verification.Infrastructure.Options;
using FluentValidation;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Options;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Infrastructure.Persistence
{
    internal class MasterDataRepository<TEntity> :
        CosmosRepository<TEntity>,
        IMasterDataRepository<TEntity> where TEntity : MasterData
    {
        public MasterDataRepository(
            CosmosClient cosmosClient,
            IOptions<CosmosDbOption> cosmosDbOption,
            IEnumerable<IValidator<TEntity>> validators,
            ILogger logger) :
            base(cosmosClient, cosmosDbOption, validators, logger)
        {
        }

        protected override string DatabaseName => "verification";

        public async Task<TEntity> GetEntityByIdAsync(string id, MasterDataType type, TimeSpan? expiry = null)
        {
            var result = await GetEntityByIdAsync(id, type.ToString(), expiry);
            return result;
        }

        public async Task<TEntity> GetEntityByCodeAsync(string code, MasterDataType type, TimeSpan? expiry = null, CancellationToken token = default)
        {
            var query = await QueryDefinitionAsync(e => e.Where(f => f.Code == code && f.Type == type && !f.IsDeleted), token);
            var result = query.FirstOrDefault();
            return result;
        }

        public async Task<TEntity> GetEntityByNameAsync(string name, MasterDataType type, TimeSpan? expiry = null, CancellationToken token = default)
        {
            var query = await QueryDefinitionAsync(e => e.Where(f => f.Type == type && (f.English == name || f.Thai == name)), token);
            var result = query.FirstOrDefault();
            return result;
        }

        public async Task<TEntity> GetEntityByNameLikeAsync(string name, MasterDataType type, TimeSpan? expiry = null, CancellationToken token = default)
        {
            var query = await QueryDefinitionAsync(e => e.Where(f => f.Type == type && (f.English.Contains(name) || f.Thai.Contains(name))), token);
            var result = query.FirstOrDefault();
            return result;
        }

        public async Task<List<TEntity>> GetChildrenAsync(string id, MasterDataType childrenType, TimeSpan? expiry = null, CancellationToken token = default)
        {
            var query = await QueryDefinitionAsync(e => e.Where(f => f.Type == childrenType && f.ParentIds.Contains(id)), token);
            return query.ToList();
        }

        public Task<MasterDataWithDescription> GetEntityWithDescriptionAsync(
            string id,
            MasterDataType type,
            string description,
            TimeSpan? expiry = null)
        {
            throw new NotImplementedException();
        }
    }
}
