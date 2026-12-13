namespace AddisEats.Api.Events;

public interface IDomainEvent
{
    string CorrelationId { get; }
}

public record OrderPlacedEvent(int OrderId, string CorrelationId) : IDomainEvent;
public record OrderCancelledEvent(int OrderId, string CorrelationId) : IDomainEvent;
public record OrderDeliveredEvent(int OrderId, string CorrelationId) : IDomainEvent;
public record OrderOutForDeliveryEvent(int OrderId, string CorrelationId) : IDomainEvent;

public record OrderStatusChangedEvent(
    int OrderId,
    string NewStatus,
    long Sequence,
    DateTime UpdatedAtUtc,
    string CorrelationId) : IDomainEvent;