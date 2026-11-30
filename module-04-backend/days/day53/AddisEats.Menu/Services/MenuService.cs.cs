//namespace AddisEats.Menu;

//public class MenuService.cs
//{

//}


using AddisEats.Menu.Discounts;
using AddisEats.Menu.Models;

namespace AddisEats.Menu.Services;

public class MenuService
{
    private readonly List<MenuItem> _items = new();

    public void Add(MenuItem item)
    {
        if (item.PriceEtb <= 0m)
            throw new ArgumentException("Price must be greater than zero.", nameof(item));

        _items.Add(item);
    }

    public IReadOnlyList<MenuItem> GetByCategory(string category)
        => _items
            .Where(i => string.Equals(i.Category, category, StringComparison.OrdinalIgnoreCase))
            .OrderBy(i => i.PriceEtb)
            .ToList();

    public CategoryTotals GetCategoryTotals(string category)
    {
        var matching = _items
            .Where(i => string.Equals(i.Category, category, StringComparison.OrdinalIgnoreCase))
            .ToList();

        // Guard against InvalidOperationException when calling Average() on an empty sequence
        if (!matching.Any())
            return new CategoryTotals(0m, 0m);

        decimal total = matching.Sum(i => i.PriceEtb);
        decimal average = matching.Average(i => i.PriceEtb);
        return new CategoryTotals(total, average);
    }

    public decimal ApplyDiscount(decimal priceEtb, IDiscountPolicy policy)
    {
        if (priceEtb < 0m)
            throw new ArgumentException("Price cannot be negative.", nameof(priceEtb));

        return policy.Apply(priceEtb);
    }
}