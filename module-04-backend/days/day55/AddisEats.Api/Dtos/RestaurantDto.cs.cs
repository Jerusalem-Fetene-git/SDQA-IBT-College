//namespace AddisEats.Api;

//public class RestaurantDto.cs
//{

//}


namespace AddisEats.Api.Models.Dtos;

public record RestaurantDto(
    int Id,
    string Name,
    string Area,
    decimal DeliveryFeeEtb);
// OwnerPhone, CommissionRate, and IsActive are deliberately absent