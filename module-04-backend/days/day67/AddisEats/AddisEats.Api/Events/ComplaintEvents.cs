// Events/ComplaintEvents.cs
namespace AddisEats.Api.Events;

public record ComplaintRaisedEvent(int ComplaintId, string CorrelationId) : IDomainEvent;