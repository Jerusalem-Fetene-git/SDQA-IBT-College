namespace AddisEats.Api.Models.Domain;

public class Order
{
    public int Id { get; init; }
    public int RestaurantId { get; init; }
    public string Area { get; init; } = "";
    public string Phone { get; init; } = "";
    public decimal SubtotalEtb { get; init; }
    public decimal DeliveryFeeEtb { get; init; }
    public decimal TotalEtb { get; init; }
    public bool IsScheduled { get; init; }
    public string? ScheduledFor { get; init; }
    public List<OrderLine> Lines { get; init; } = new();
}

public class OrderLine
{
    public int MenuItemId { get; init; }
    public string ItemName { get; init; } = "";
    public int Qty { get; init; }
    public decimal UnitPriceEtb { get; init; }
}