//namespace AddisEats.Api;

//public class OrderDto.cs
//{

//}

namespace AddisEats.Api.Models.Dtos;

public record OrderDto(
    int Id,
    int RestaurantId,
    string Area,
    int Qty,
    decimal DeliveryFeeEtb,
    OrderStatus Status,
    string? DeliveryNote,
    DateTime PlacedOnUtc);
