using Erx.Verification.Application.Interfaces;
using Erx.Verification.Domain.QueueObjects;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Erx.Verification.Infrastructure.Services
{
    internal class BackgroundQueueService<T> : IBackgroundQueueService<T> where T : IQueueModel
    {
        private readonly Channel<T> _channel;

        public BackgroundQueueService(Channel<T> channel)
        {
            _channel = channel;
        }

        public ChannelReader<T> Reader => _channel.Reader;

        public async Task EnqueueAsync(T data, CancellationToken cancellationToken = default)
        {
            await _channel.Writer.WriteAsync(data, cancellationToken);
        }

        public ValueTask<bool> WaitToReadAsync(CancellationToken cancellationToken = default) => _channel.Reader.WaitToReadAsync(cancellationToken);

        public ValueTask<T> ReadAsync(CancellationToken cancellationToken = default) => _channel.Reader.ReadAsync(cancellationToken);
    }
}
