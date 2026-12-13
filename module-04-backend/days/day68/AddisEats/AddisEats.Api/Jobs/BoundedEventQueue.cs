using System.Threading.Channels;
using AddisEats.Api.Events;

namespace AddisEats.Api.Jobs;

public class BoundedEventQueue : IEventBus
{
    private readonly Channel<IDomainEvent> _channel;
    private int _pendingCount;

    public BoundedEventQueue()
    {
        _channel = Channel.CreateBounded<IDomainEvent>(new BoundedChannelOptions(1000)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = true,
            SingleWriter = false
        });
    }

    public int PendingCount => Volatile.Read(ref _pendingCount);

    public void Raise(IDomainEvent domainEvent)
    {
        if (_channel.Writer.TryWrite(domainEvent))
        {
            Interlocked.Increment(ref _pendingCount);
        }
    }

    public async ValueTask EnqueueAsync(IDomainEvent domainEvent, CancellationToken ct)
    {
        await _channel.Writer.WriteAsync(domainEvent, ct);
        Interlocked.Increment(ref _pendingCount);
    }

    public IAsyncEnumerable<IDomainEvent> ReadAllAsync(CancellationToken stoppingToken) =>
        _channel.Reader.ReadAllAsync(stoppingToken);

    public void MarkDequeued() => Interlocked.Decrement(ref _pendingCount);
}