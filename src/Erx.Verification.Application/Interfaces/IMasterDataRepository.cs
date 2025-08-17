using Erx.Verification.Domain.Enums;
using Erx.Verification.Domain.Models.Verification.Kyc;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Interfaces
{
    public interface IMasterDataRepository<TEntity> : IRepository<TEntity> where TEntity : Domain.Models.Verification.MasterData.MasterData
    {
        Task<TEntity> GetEntityByIdAsync(string id, MasterDataType type, TimeSpan? expiry = null);

        Task<TEntity> GetEntityByCodeAsync(string code, MasterDataType type, TimeSpan? expiry = null,
            CancellationToken token = default);

        Task<TEntity> GetEntityByNameAsync(string name, MasterDataType type, TimeSpan? expiry = null,
            CancellationToken token = default);

        Task<TEntity> GetEntityByNameLikeAsync(string name, MasterDataType type, TimeSpan? expiry = null,
            CancellationToken token = default);

        Task<List<TEntity>> GetChildrenAsync(string id, MasterDataType childrenType, TimeSpan? expiry = null,
            CancellationToken token = default);

        Task<MasterDataWithDescription> GetEntityWithDescriptionAsync(
            string id,
            MasterDataType type,
            string description,
            TimeSpan? expiry = null);
    }
}
