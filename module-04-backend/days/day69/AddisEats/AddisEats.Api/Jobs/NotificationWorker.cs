using AddisEats.Api.Events;

namespace AddisEats.Api.Jobs;

public class NotificationWorker : BackgroundService
{
    private readonly BoundedEventQueue _queue;
    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<NotificationWorker> _logger;

    public NotificationWorker(
        BoundedEventQueue queue,
        IServiceScopeFactory scopes,
        ILogger<NotificationWorker> logger)
    {
        _queue = queue;
        _scopes = scopes;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await foreach (var domainEvent in _queue.ReadAllAsync(stoppingToken))
            {
                if (stoppingToken.IsCancellationRequested)
                    break;

                _queue.MarkDequeued();

                try
                {
                    await HandleJobAsync(domainEvent, stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex,
                        "Background job failed. EventType={EventType}, CorrelationId={CorrelationId}",
                        domainEvent.GetType().Name, domainEvent.CorrelationId);
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Normal shutdown
        }
        finally
        {
            var remaining = _queue.PendingCount;
            if (remaining > 0)
            {
                _logger.LogWarning(
                    "NotificationWorker stopping with {UnprocessedCount} unprocessed jobs remaining in memory queue.",
                    remaining);
            }
            else
            {
                _logger.LogInformation("NotificationWorker stopped cleanly with 0 unprocessed jobs.");
            }
        }
    }

    private async Task HandleJobAsync(IDomainEvent domainEvent, CancellationToken stoppingToken)
    {
        await using var scope = _scopes.CreateAsyncScope();

        if (domainEvent is ComplaintRaisedEvent complaintEvent)
        {
            var complaintHandler = scope.ServiceProvider.GetRequiredService<ComplaintClassificationHandler>();
            await complaintHandler.HandleAsync(complaintEvent, stoppingToken);
            return;
        }

        var orderHandler = scope.ServiceProvider.GetRequiredService<OrderNotificationHandlers>();
        await orderHandler.HandleAsync(domainEvent, stoppingToken);
    }
}