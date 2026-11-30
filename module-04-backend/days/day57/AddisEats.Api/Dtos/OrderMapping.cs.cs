//namespace AddisEats.Api;

//public class OrderMapping.cs
//{

//}

namespace AddisEats.Api.Models.Dtos;

public static class OrderMapping
{
    public static OrderDto ToDto(this Order o)
        => new OrderDto(
            o.Id,
            o.RestaurantId,
            o.Area,
            o.Qty,
            o.DeliveryFeeEtb,
            o.Status,
            o.DeliveryNote,
            o.PlacedOnUtc);
}
