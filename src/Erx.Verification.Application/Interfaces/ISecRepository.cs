using Erx.Verification.Domain.Models;

namespace Erx.Verification.Application.Interfaces
{
    public interface ISecRepository<TEntity> : IRepository<TEntity> where TEntity : IBaseModel
    {
    }
}
