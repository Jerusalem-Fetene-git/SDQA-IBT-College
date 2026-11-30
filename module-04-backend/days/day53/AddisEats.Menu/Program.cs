using AddisEats.Menu.Discounts;
using AddisEats.Menu.Models;
using AddisEats.Menu.Services;

var menu = new MenuService();

// Seed eight menu items across three categories (unsorted prices to show OrderBy)
var seedItems = new List<MenuItem>
{
    new(1, "Doro Wat",                "Mains",  320m),
    new(2, "Kitfo Special",           "Mains",  450m),
    new(3, "Shiro Tegamino",          "Mains",  180m),
    new(4, "Buna (Ethiopian Coffee)", "Drinks",  45m),
    new(5, "Fresh Mango Juice",       "Drinks", 110m),
    new(6, "Spiced Tea",              "Drinks",  35m),
    new(7, "Extra Injera",            "Sides",   30m),
    new(8, "Ayib (Cottage Cheese)",   "Sides",   95m)
};

seedItems.ForEach(menu.Add);

Console.WriteLine("================ Addis Eats Menu Report ================");

// Exercise GetByCategory (LINQ Where + OrderBy) and GetCategoryTotals across all categories + empty category
var categoriesToReport = new[] { "Mains", "Drinks", "Sides", "Desserts" };

foreach (var category in categoriesToReport)
{
    Console.WriteLine($"\n--- Category: {category} ---");

    var items = menu.GetByCategory(category);
    if (!items.Any())
    {
        Console.WriteLine("  (No items in this category)");
    }
    else
    {
        var lines = items.Select(i => $"  #{i.Id,-2} {i.Name,-25} {i.PriceEtb,8:N2} ETB");
        Console.WriteLine(string.Join(Environment.NewLine, lines));
    }

    var totals = menu.GetCategoryTotals(category);
    Console.WriteLine($"  Total:   {totals.TotalEtb,8:N2} ETB");
    Console.WriteLine($"  Average: {totals.AverageEtb,8:N2} ETB");
}

// Exercise IDiscountPolicy with both implementations
IDiscountPolicy tenPercentOff = new TenPercentDiscountPolicy();
IDiscountPolicy fiftyEtbOff = new FlatFiftyEtbDiscountPolicy();

var samplePrices = new[]
{
    (Label: "Kitfo Special", Price: 450m),
    (Label: "Spiced Tea",    Price:  35m)
};

Console.WriteLine("\n--- Discount Policies ---");
foreach (var sample in samplePrices)
{
    decimal afterTenPercent = menu.ApplyDiscount(sample.Price, tenPercentOff);
    decimal afterFiftyOff = menu.ApplyDiscount(sample.Price, fiftyEtbOff);

    Console.WriteLine(
        $"  {sample.Label,-15} Base: {sample.Price,6:N2} ETB | 10% Off: {afterTenPercent,6:N2} ETB | 50 ETB Off: {afterFiftyOff,6:N2} ETB");
}

// Exercise Add() validation (ArgumentException on price <= 0)
Console.WriteLine("\n--- Validation Check ---");
try
{
    menu.Add(new MenuItem(9, "Invalid Dish", "Mains", 0m));
}
catch (ArgumentException ex)
{
    Console.WriteLine($"  Rejected invalid item as expected: {ex.Message}");
}

Console.WriteLine("\n========================================================");