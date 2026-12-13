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
            Id = _store.Orders.Max(o => o.Id) + 1,
            CustomerId = customerId,
            RestaurantId = restaurant.Id,
            RestaurantOwnerId = restaurant.OwnerId,
            Status = OrderStatus.Pending,
            TotalEtb = totalEtb,
            PlacedOnUtc = DateTime.UtcNow,
            IsPaid = false,
            PaymentMethod = "Telebirr",
            PaymentReference = $"TB-{Random.Shared.Next(10000, 99999)}"
        };

        _store.Orders.Add(order);
        _events.Raise(new OrderPlacedEvent(order.Id, correlationId));
        return order;
    }

    public void CancelOrder(Order order, string correlationId)
    {
        order.Status = OrderStatus.Cancelled;
        _events.Raise(new OrderCancelledEvent(order.Id, correlationId));
    }

    public void UpdateStatus(Order order, OrderStatus newStatus, string correlationId)
    {
        order.Status = newStatus;

        if (newStatus == OrderStatus.OutForDelivery)
            _events.Raise(new OrderOutForDeliveryEvent(order.Id, correlationId));
        else if (newStatus == OrderStatus.Delivered)
            _events.Raise(new OrderDeliveredEvent(order.Id, correlationId));
    }
}