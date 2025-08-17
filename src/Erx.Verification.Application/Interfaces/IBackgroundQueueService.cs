using Erx.Verification.Domain.QueueObjects;
using System.Threading;
using System.Threading.Tasks;

namespace Erx.Verification.Application.Interfaces
{
    public interface IBackgroundQueueService<T> where T : IQueueModel
    {
        Task EnqueueAsync(T data, CancellationToken cancellationToken = default);
        ValueTask<bool> WaitToReadAsync(CancellationToken cancellationToken = default);
        ValueTask<T> ReadAsync(CancellationToken cancellationToken = default);
    }
}
