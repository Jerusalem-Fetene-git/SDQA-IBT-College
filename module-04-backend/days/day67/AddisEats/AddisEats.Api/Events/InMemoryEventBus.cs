using System.Threading.Channels;

namespace AddisEats.Api.Events;

public interface IEventBus
{
    void Raise(IDomainEvent domainEvent);
}

public class InMemoryEventBus : BackgroundService, IEventBus
{
    private readonly Channel<IDomainEvent> _channel = Channel.CreateUnbounded<IDomainEvent>();
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<InMemoryEventBus> _logger;

    public InMemoryEventBus(IServiceScopeFactory scopeFactory, ILogger<InMemoryEventBus> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public void Raise(IDomainEvent domainEvent)
    {
        _channel.Writer.TryWrite(domainEvent);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var domainEvent in _channel.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();

                if (domainEvent is ComplaintRaisedEvent complaintEvent)
                {
                    var complaintHandler = scope.ServiceProvider.GetRequiredService<ComplaintClassificationHandler>();
                    await complaintHandler.HandleAsync(complaintEvent, stoppingToken);
                }
                else
                {
                    var handler = scope.ServiceProvider.GetRequiredService<OrderNotificationHandlers>();
                    await handler.HandleAsync(domainEvent, stoppingToken);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Unhandled failure processing event. CorrelationId={CorrelationId}",
                    domainEvent.CorrelationId);
            }
        }
    }
}