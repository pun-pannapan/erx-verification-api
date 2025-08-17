using Erx.Verification.Domain.Models;

namespace Erx.Verification.Application.Interfaces
{
    public interface IExchangeRepository<TEntity> : IRepository<TEntity> where TEntity : IBaseModel
    {
    }
}
