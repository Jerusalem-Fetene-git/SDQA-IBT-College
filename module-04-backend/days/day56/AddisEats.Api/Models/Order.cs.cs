//namespace AddisEats.Api;

//public class Order.cs
//{

//}


namespace AddisEats.Api.Models;

public class Order
{
    public int Id { get; init; }
    public int RestaurantId { get; init; }
    public string Area { get; set; } = "";
    public int Qty { get; set; }
    public decimal DeliveryFeeEtb { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Placed;
    public string? DeliveryNote { get; set; }
    public DateTime PlacedOnUtc { get; init; } = DateTime.UtcNow;
}
