//namespace AddisEats.Api;

//public class RestaurantMapping.cs
//{

//}

namespace AddisEats.Api.Models.Dtos;

public static class RestaurantMapping
{
    public static RestaurantDto ToDto(this Restaurant r)
        => new RestaurantDto(r.Id, r.Name, r.Area, r.DeliveryFeeEtb);
}
