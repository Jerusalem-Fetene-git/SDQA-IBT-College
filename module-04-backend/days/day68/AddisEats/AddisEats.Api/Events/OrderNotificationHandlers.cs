using AddisEats.Api.Hubs;
using AddisEats.Api.Notifications;
using AddisEats.Api.Services;

namespace AddisEats.Api.Events;

public class OrderNotificationHandlers
{
    private readonly InMemoryStore _store;
    private readonly NotificationDispatcher _dispatcher;
    private readonly OrderNotifier _notifier;

    public OrderNotificationHandlers(
        InMemoryStore store,
        NotificationDispatcher dispatcher,
        OrderNotifier notifier)
    {
        _store = store;
        _dispatcher = dispatcher;
        _notifier = notifier;
    }

    public Task HandleAsync(IDomainEvent domainEvent, CancellationToken ct) => domainEvent switch
    {
        OrderPlacedEvent e => OnOrderPlacedAsync(e, ct),
        OrderCancelledEvent e => OnOrderCancelledAsync(e, ct),
        OrderStatusChangedEvent e => OnOrderStatusChangedAsync(e, ct),
        _ => Task.CompletedTask
    };

    private async Task OnOrderStatusChangedAsync(OrderStatusChangedEvent e, CancellationToken ct)
    {
        // 1. Fast path: push DTO to SignalR watchers
        await _notifier.StatusChangedAsync(
            e.OrderId,
            e.NewStatus,
            e.Sequence,
            e.UpdatedAtUtc,
            e.CorrelationId,
            ct);

        // 2. Guaranteed path: trigger Day 65 Email/SMS notifications for key transitions
        if (e.NewStatus == nameof(Models.OrderStatus.OutForDelivery))
            await OnOutForDeliveryAsync(new OrderOutForDeliveryEvent(e.OrderId, e.CorrelationId), ct);
        else if (e.NewStatus == nameof(Models.OrderStatus.Delivered))
            await OnOrderDeliveredAsync(new OrderDeliveredEvent(e.OrderId, e.CorrelationId), ct);
    }

    private async Task OnOrderPlacedAsync(OrderPlacedEvent e, CancellationToken ct)
    {
        var order = _store.Orders.FirstOrDefault(o => o.Id == e.OrderId);
        var customer = _store.Users.FirstOrDefault(u => u.Id == order?.CustomerId);
        var restaurant = _store.Restaurants.FirstOrDefault(r => r.Id == order?.RestaurantId);
        var owner = _store.Users.FirstOrDefault(u => u.Id == restaurant?.OwnerId);
        if (order is null || customer is null || restaurant is null || owner is null) return;

        var orderRef = Formatting.FormatOrderReference(order.PlacedOnUtc, order.Id);
        var totalEtb = Formatting.FormatEtb(order.TotalEtb);
        var placedAt = Formatting.FormatAddisTimestamp(order.PlacedOnUtc);

        var customerSms = $"Addis Eats: order {orderRef} confirmed.\n{restaurant.Name}, {totalEtb}.\nTrack status in your Addis Eats app.";
        await _dispatcher.DispatchAsync(
            new Notification(
                EventType: nameof(OrderPlacedEvent),
                Kind: "OrderPlaced",
                CorrelationId: e.CorrelationId,
                Recipient: new Recipient(customer.Id, customer.FullName, customer.Email, customer.Phone),
                Subject: "Addis Eats — Order Confirmed",
                TemplateName: "order-confirmed",
                Culture: "en",
                TemplateValues: new Dictionary<string, string>
                {
                    ["CustomerName"] = customer.FullName,
                    ["OrderRef"] = orderRef,
                    ["RestaurantName"] = restaurant.Name,
                    ["TotalEtb"] = totalEtb,
                    ["PlacedAt"] = placedAt
                },
                SmsBody: customerSms,
                IdempotencyKey: $"OrderPlaced:{order.Id}:{customer.Id}"),
            new[] { "email", "sms" },
            ct);

        await _dispatcher.DispatchAsync(
            new Notification(
                EventType: nameof(OrderPlacedEvent),
                Kind: "OrderPlaced",
                CorrelationId: e.CorrelationId,
                Recipient: new Recipient(owner.Id, restaurant.Name, owner.Email, owner.Phone),
                Subject: "Addis Eats — New Order Received",
                TemplateName: "restaurant-new-order",
                Culture: "en",
                TemplateValues: new Dictionary<string, string>
                {
                    ["RestaurantName"] = restaurant.Name,
                    ["OrderRef"] = orderRef,
                    ["TotalEtb"] = totalEtb,
                    ["PlacedAt"] = placedAt
                },
                SmsBody: string.Empty,
                IdempotencyKey: $"OrderPlaced:{order.Id}:{owner.Id}"),
            new[] { "email" },
            ct);
    }

    private async Task OnOrderCancelledAsync(OrderCancelledEvent e, CancellationToken ct)
    {
        var order = _store.Orders.FirstOrDefault(o => o.Id == e.OrderId);
        var customer = _store.Users.FirstOrDefault(u => u.Id == order?.CustomerId);
        var restaurant = _store.Restaurants.FirstOrDefault(r => r.Id == order?.RestaurantId);
        var owner = _store.Users.FirstOrDefault(u => u.Id == restaurant?.OwnerId);
        if (order is null || customer is null || restaurant is null || owner is null) return;

        var orderRef = Formatting.FormatOrderReference(order.PlacedOnUtc, order.Id);
        var totalEtb = Formatting.FormatEtb(order.TotalEtb);
        var updatedAt = Formatting.FormatAddisTimestamp(DateTime.UtcNow);

        await _dispatcher.DispatchAsync(
            new Notification(
                EventType: nameof(OrderCancelledEvent),
                Kind: "OrderCancelled",
                CorrelationId: e.CorrelationId,
                Recipient: new Recipient(customer.Id, customer.FullName, customer.Email, customer.Phone),
                Subject: "Addis Eats — Order Cancelled",
                TemplateName: "order-cancelled",
                Culture: "en",
                TemplateValues: new Dictionary<string, string>
                {
                    ["RecipientName"] = customer.FullName,
                    ["OrderRef"] = orderRef,
                    ["RestaurantName"] = restaurant.Name,
                    ["TotalEtb"] = totalEtb,
                    ["UpdatedAt"] = updatedAt
                },
                SmsBody: string.Empty,
                IdempotencyKey: $"OrderCancelled:{order.Id}:{customer.Id}"),
            new[] { "email" },
            ct);

        await _dispatcher.DispatchAsync(
            new Notification(
                EventType: nameof(OrderCancelledEvent),
                Kind: "OrderCancelled",
                CorrelationId: e.CorrelationId,
                Recipient: new Recipient(owner.Id, restaurant.Name, owner.Email, owner.Phone),
                Subject: "Addis Eats — Order Cancelled",
                TemplateName: "order-cancelled",
                Culture: "en",
                TemplateValues: new Dictionary<string, string>
                {
                    ["RecipientName"] = restaurant.Name,
                    ["OrderRef"] = orderRef,
                    ["RestaurantName"] = restaurant.Name,
                    ["TotalEtb"] = totalEtb,
                    ["UpdatedAt"] = updatedAt
                },
                SmsBody: string.Empty,
                IdempotencyKey: $"OrderCancelled:{order.Id}:{owner.Id}"),
            new[] { "email" },
            ct);

        if (order.CourierId is not null)
        {
            var courier = _store.Users.FirstOrDefault(u => u.Id == order.CourierId);
            if (courier is not null)
            {
                await _dispatcher.DispatchAsync(
                    new Notification(
                        EventType: nameof(OrderCancelledEvent),
                        Kind: "OrderCancelled",
                        CorrelationId: e.CorrelationId,
                        Recipient: new Recipient(courier.Id, courier.FullName, courier.Email, courier.Phone),
                        Subject: "Addis Eats — Order Cancelled",
                        TemplateName: "order-cancelled",
                        Culture: "en",
                        TemplateValues: new Dictionary<string, string>(),
                        SmsBody: $"Addis Eats: order {orderRef} for {restaurant.Name} was cancelled.",
                        IdempotencyKey: $"OrderCancelled:{order.Id}:{courier.Id}"),
                    new[] { "sms" },
                    ct);
            }
        }
    }

    private async Task OnOrderDeliveredAsync(OrderDeliveredEvent e, CancellationToken ct)
    {
        var order = _store.Orders.FirstOrDefault(o => o.Id == e.OrderId);
        var customer = _store.Users.FirstOrDefault(u => u.Id == order?.CustomerId);
        var restaurant = _store.Restaurants.FirstOrDefault(r => r.Id == order?.RestaurantId);
        if (order is null || customer is null || restaurant is null) return;

        var orderRef = Formatting.FormatOrderReference(order.PlacedOnUtc, order.Id);
        var totalEtb = Formatting.FormatEtb(order.TotalEtb);
        var deliveredAt = Formatting.FormatAddisTimestamp(DateTime.UtcNow);

        await _dispatcher.DispatchAsync(
            new Notification(
                EventType: nameof(OrderDeliveredEvent),
                Kind: "OrderStatus",
                CorrelationId: e.CorrelationId,
                Recipient: new Recipient(customer.Id, customer.FullName, customer.Email, customer.Phone),
                Subject: "Addis Eats — Order Delivered",
                TemplateName: "order-delivered",
                Culture: "en",
                TemplateValues: new Dictionary<string, string>
                {
                    ["CustomerName"] = customer.FullName,
                    ["OrderRef"] = orderRef,
                    ["RestaurantName"] = restaurant.Name,
                    ["TotalEtb"] = totalEtb,
                    ["DeliveredAt"] = deliveredAt
                },
                SmsBody: string.Empty,
                IdempotencyKey: $"OrderDelivered:{order.Id}:{customer.Id}"),
            new[] { "email" },
            ct);

        _store.DailyDigestEntries.Add(new DigestEntry(restaurant.Id, orderRef, order.TotalEtb, DateTime.UtcNow));
    }

    private async Task OnOutForDeliveryAsync(OrderOutForDeliveryEvent e, CancellationToken ct)
    {
        var order = _store.Orders.FirstOrDefault(o => o.Id == e.OrderId);
        var customer = _store.Users.FirstOrDefault(u => u.Id == order?.CustomerId);
        var restaurant = _store.Restaurants.FirstOrDefault(r => r.Id == order?.RestaurantId);
        if (order is null || customer is null || restaurant is null) return;

        var orderRef = Formatting.FormatOrderReference(order.PlacedOnUtc, order.Id);

        await _dispatcher.DispatchAsync(
            new Notification(
                EventType: nameof(OrderOutForDeliveryEvent),
                Kind: "OrderStatus",
                CorrelationId: e.CorrelationId,
                Recipient: new Recipient(customer.Id, customer.FullName, customer.Email, customer.Phone),
                Subject: "Addis Eats — Out for Delivery",
                TemplateName: "order-confirmed",
                Culture: "en",
                TemplateValues: new Dictionary<string, string>(),
                SmsBody: $"Addis Eats: order {orderRef} from {restaurant.Name} is out for delivery.",
                IdempotencyKey: $"OrderOutForDelivery:{order.Id}:{customer.Id}"),
            new[] { "sms" },
            ct);
    }
}