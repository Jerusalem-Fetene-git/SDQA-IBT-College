using AddisEats.Api.Models.Domain;

namespace AddisEats.Api.Models.Dtos;

public record OrderLineDto(int MenuItemId, string ItemName, int Qty, decimal UnitPriceEtb);

public record OrderDto(
    int Id,
    int RestaurantId,
    string Area,
    string Phone,
    decimal SubtotalEtb,
    decimal DeliveryFeeEtb,
    decimal TotalEtb,
    bool IsScheduled,
    string? ScheduledFor,
    List<OrderLineDto> Lines);

public static class OrderMappingExtensions
{
    public static OrderDto ToDto(this Order order) => new(
        order.Id,
        order.RestaurantId,
        order.Area,
        order.Phone,
        order.SubtotalEtb,
        order.DeliveryFeeEtb,
        order.TotalEtb,
        order.IsScheduled,
        order.ScheduledFor,
        order.Lines.Select(l => new OrderLineDto(l.MenuItemId, l.ItemName, l.Qty, l.UnitPriceEtb)).ToList());
}