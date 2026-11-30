//namespace AddisEats.Api;

//public class RestaurantService.cs
//{

//}


using AddisEats.Api.Data;
using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class RestaurantService : IRestaurantService
{
    private readonly List<Restaurant> _all = SeedData.Restaurants;

    public IReadOnlyList<Restaurant> Search(string? area, int page, int limit)
    {
        return _all
            .Where(r => r.IsActive)
            .Where(r => string.IsNullOrWhiteSpace(area)
                        || string.Equals(r.Area, area.Trim(), StringComparison.OrdinalIgnoreCase))
            .OrderBy(r => r.Name) // ALWAYS order before Skip/Take
            .Skip((page - 1) * limit)
            .Take(limit)
            .ToList();
    }

    public Restaurant? GetById(int id)
        => _all.FirstOrDefault(r => r.Id == id && r.IsActive);

    public int CountAll(string? area)
        => _all
            .Where(r => r.IsActive)
            .Count(r => string.IsNullOrWhiteSpace(area)
                        || string.Equals(r.Area, area.Trim(), StringComparison.OrdinalIgnoreCase));
}