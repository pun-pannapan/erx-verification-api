using Erx.Verification.Domain.Models;

namespace Erx.Verification.Application.Interfaces
{
    public interface IVerificationRepository<TEntity> : IRepository<TEntity> where TEntity : IBaseModel
    {
    }
}
