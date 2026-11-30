//namespace AddisEats.Api;

//public class MenuService.cs
//{

//}


using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class MenuService : IMenuService
{
    private readonly List<MenuItem> _items = new();

    public MenuService()
    {
        // Twelve Addis Eats menu items across four categories
        var seedItems = new List<MenuItem>
        {
            new(1,  "Doro Wat",                "Mains",     320m),
            new(2,  "Kitfo Special",           "Mains",     450m),
            new(3,  "Shiro Tegamino",          "Mains",     180m),
            new(4,  "Chechebsa",               "Breakfast", 160m),
            new(5,  "Firfir Special",          "Breakfast", 190m),
            new(6,  "Ful Medames",             "Breakfast", 140m),
            new(7,  "Buna (Ethiopian Coffee)", "Drinks",     45m),
            new(8,  "Fresh Mango Juice",       "Drinks",    110m),
            new(9,  "Spiced Tea",              "Drinks",     35m),
            new(10, "Extra Injera",            "Sides",      30m),
            new(11, "Ayib (Cottage Cheese)",   "Sides",      95m),
            new(12, "Azifa Lentil Salad",      "Sides",      85m)
        };

        seedItems.ForEach(Add);
    }

    public void Add(MenuItem item)
    {
        if (item.PriceEtb <= 0m)
            throw new ArgumentException("Price must be greater than zero.", nameof(item));

        _items.Add(item);
    }

    public IReadOnlyList<MenuItem> GetMenu(string? category, decimal maxPrice, int page, int pageSize)
        => _items
            .Where(i => string.IsNullOrWhiteSpace(category)
                        || string.Equals(i.Category, category.Trim(), StringComparison.OrdinalIgnoreCase))
            .Where(i => i.PriceEtb <= maxPrice)
            .OrderBy(i => i.PriceEtb)
            .ThenBy(i => i.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

    public MenuItem? GetById(int id)
        => _items.FirstOrDefault(i => i.Id == id);

    public IReadOnlyList<MenuItem> GetByCategory(string category)
        => _items
            .Where(i => string.Equals(i.Category, category.Trim(), StringComparison.OrdinalIgnoreCase))
            .OrderBy(i => i.PriceEtb)
            .ToList();

    public CategoryTotals GetCategoryTotals(string category)
    {
        var matching = _items
            .Where(i => string.Equals(i.Category, category.Trim(), StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (!matching.Any())
            return new CategoryTotals(0m, 0m);

        return new CategoryTotals(
            matching.Sum(i => i.PriceEtb),
            matching.Average(i => i.PriceEtb));
    }
}