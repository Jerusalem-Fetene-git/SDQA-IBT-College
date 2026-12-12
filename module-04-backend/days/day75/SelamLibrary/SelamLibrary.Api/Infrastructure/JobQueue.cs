using System.Threading.Channels;

namespace SelamLibrary.Api.Infrastructure;

public enum NotifyKind
{
    LoanRequested,
    LoanCancelled
}

public sealed record NotifyJob(int LoanId, NotifyKind Kind);

public sealed class JobQueue
{
    private readonly Channel<NotifyJob> _channel = Channel.CreateBounded<NotifyJob>(
        new BoundedChannelOptions(200)
        {
            FullMode = BoundedChannelFullMode.DropWrite
        });

    public ValueTask EnqueueAsync(NotifyJob job, CancellationToken ct)
        => _channel.Writer.WriteAsync(job, ct);

    public IAsyncEnumerable<NotifyJob> ReadAllAsync(CancellationToken ct)
        => _channel.Reader.ReadAllAsync(ct);
}