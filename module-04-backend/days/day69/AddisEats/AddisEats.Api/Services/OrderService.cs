using AddisEats.Api.Events;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class OrderService
{
    private readonly InMemoryStore _store;
    private readonly IEventBus _events;

    public OrderService(InMemoryStore store, IEventBus events)
    {
        _store = store;
        _events = events;
    }

    public Order PlaceOrder(int customerId, Restaurant restaurant, decimal totalEtb, string correlationId)
    {
        var order = new Order
        {
            Id = _store.NextOrderId(),
            CustomerId = customerId,
            RestaurantId = restaurant.Id,
            RestaurantOwnerId = restaurant.OwnerId,
            Status = OrderStatus.Pending,
            TotalEtb = totalEtb,
            PlacedOnUtc = DateTime.UtcNow,
            Version = 1,
            IsPaid = false,
            PaymentMethod = "Telebirr",
            PaymentReference = $"TB-{Random.Shared.Next(10000, 99999)}"
        };

        _store.Orders[order.Id] = order;
        _events.Raise(new OrderPlacedEvent(order.Id, correlationId));
        return order;
    }

    public void CancelOrder(Order order, string correlationId)
    {
        order.Status = OrderStatus.Cancelled;
        order.Version++;
        _events.Raise(new OrderCancelledEvent(order.Id, correlationId));
        _events.Raise(new OrderStatusChangedEvent(
            order.Id,
            order.Status.ToString(),
            order.Version,
            DateTime.UtcNow,
            correlationId));
    }

    public void UpdateStatus(Order order, OrderStatus newStatus, string correlationId)
    {
        order.Status = newStatus;
        order.Version++;

        _events.Raise(new OrderStatusChangedEvent(
            order.Id,
            newStatus.ToString(),
            order.Version,
            DateTime.UtcNow,
            correlationId));
    }
}