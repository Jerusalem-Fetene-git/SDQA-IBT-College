//namespace AddisEats.Api;

//public class CreateOrderRequest.cs
//{

//}


namespace AddisEats.Api.Models.Dtos;

public record CreateOrderRequest(
    int RestaurantId,
    string Area,
    int Qty,
    string? DeliveryNote = null);