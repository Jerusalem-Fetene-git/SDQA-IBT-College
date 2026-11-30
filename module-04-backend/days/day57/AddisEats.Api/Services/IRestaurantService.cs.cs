//namespace AddisEats.Api;

//public class IRestaurantService.cs
//{

//}

using AddisEats.Api.Models;
using AddisEats.Api.Models.Queries;

namespace AddisEats.Api.Services;

public interface IRestaurantService
{
    IReadOnlyList<Restaurant> Search(RestaurantQuery q);
    Restaurant? GetById(int id);
    int CountAll(RestaurantQuery q);
    IReadOnlyList<MenuItem> GetMenu(int restaurantId, string? category);
}