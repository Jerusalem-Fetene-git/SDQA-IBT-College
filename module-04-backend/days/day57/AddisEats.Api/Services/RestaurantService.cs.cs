//namespace AddisEats.Api;

//public class RestaurantService.cs
//{

//}


using AddisEats.Api.Data;
using AddisEats.Api.Models;
using AddisEats.Api.Models.Queries;

namespace AddisEats.Api.Services;

public class RestaurantService : IRestaurantService
{
    private readonly List<Restaurant> _all = SeedData.Restaurants;
    private readonly List<MenuItem> _menu = SeedData.MenuItems;

    public IReadOnlyList<Restaurant> Search(RestaurantQuery q)
    {
        int limit = Math.Clamp(q.Limit, 1, 100);
        int page = Math.Max(q.Page, 1);

        var filtered = Filtered(q);

        IOrderedEnumerable<Restaurant> ordered = q.Sort?.Trim().ToLowerInvariant() switch
        {
            "-name" => filtered.OrderByDescending(r => r.Name),
            "deliveryfeeetb" => filtered.OrderBy(r => r.DeliveryFeeEtb).ThenBy(r => r.Name),
            "-deliveryfeeetb" => filtered.OrderByDescending(r => r.DeliveryFeeEtb).ThenBy(r => r.Name),
            _ => filtered.OrderBy(r => r.Name)
        };

        return ordered
            .Skip((page - 1) * limit)
            .Take(limit)
            .ToList();
    }

    public Restaurant? GetById(int id)
        => _all.FirstOrDefault(r => r.Id == id && r.IsActive);

    public int CountAll(RestaurantQuery q)
        => Filtered(q).Count();

    public IReadOnlyList<MenuItem> GetMenu(int restaurantId, string? category)
        => _menu
            .Where(m => m.RestaurantId == restaurantId)
            .Where(m => string.IsNullOrWhiteSpace(category)
                        || string.Equals(m.Category, category.Trim(), StringComparison.OrdinalIgnoreCase))
            .OrderBy(m => m.PriceEtb)
            .ThenBy(m => m.Name)
            .ToList();

    private IEnumerable<Restaurant> Filtered(RestaurantQuery q)
        => _all
            .Where(r => r.IsActive)
            .Where(r => string.IsNullOrWhiteSpace(q.Area)
                        || string.Equals(r.Area, q.Area.Trim(), StringComparison.OrdinalIgnoreCase))
            .Where(r => q.Areas.Count == 0
                        || q.Areas.Any(a => string.Equals(a.Trim(), r.Area, StringComparison.OrdinalIgnoreCase)))
            .Where(r => q.MaxFeeEtb is null || r.DeliveryFeeEtb <= q.MaxFeeEtb.Value);
}