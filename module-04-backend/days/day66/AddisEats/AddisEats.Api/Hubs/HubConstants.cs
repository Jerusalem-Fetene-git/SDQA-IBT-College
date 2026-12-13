namespace AddisEats.Api.Hubs;

public static class HubConstants
{
    public const string OrdersHubRoute = "/hubs/orders";
    public const string WatchMethod = "Watch";
    public const string OrderStatusChangedEvent = "OrderStatusChanged";

    public static string OrderGroup(int orderId) => $"order-{orderId}";
}
