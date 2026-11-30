//namespace AddisEats.Api;

//public class SeedData.cs
//{

//}



using AddisEats.Api.Models;

namespace AddisEats.Api.Data;

public static class SeedData
{
    public static List<Restaurant> Restaurants => new()
    {
        new() { Id = 1,  Name = "Yod Abyssinia",      Area = "Bole",      DeliveryFeeEtb = 50m, OwnerPhone = "0911234567", CommissionRate = 0.15m },
        new() { Id = 2,  Name = "Kategna",            Area = "Kazanchis", DeliveryFeeEtb = 60m, OwnerPhone = "0911234568", CommissionRate = 0.14m },
        new() { Id = 3,  Name = "Sishu",              Area = "Bole",      DeliveryFeeEtb = 50m, OwnerPhone = "0911234569", CommissionRate = 0.12m },
        new() { Id = 4,  Name = "2000 Habesha",       Area = "Bole",      DeliveryFeeEtb = 55m, OwnerPhone = "0911234570", CommissionRate = 0.15m },
        new() { Id = 5,  Name = "Totot Traditional",  Area = "Bole",      DeliveryFeeEtb = 60m, OwnerPhone = "0911234571", CommissionRate = 0.13m },
        new() { Id = 6,  Name = "Habesha Kitfo",      Area = "Kazanchis", DeliveryFeeEtb = 65m, OwnerPhone = "0911234572", CommissionRate = 0.15m },
        new() { Id = 7,  Name = "Dashen Traditional", Area = "Kazanchis", DeliveryFeeEtb = 55m, OwnerPhone = "0911234573", CommissionRate = 0.14m },
        new() { Id = 8,  Name = "Taitu Cultural",     Area = "Piassa",    DeliveryFeeEtb = 70m, OwnerPhone = "0911234574", CommissionRate = 0.16m },
        new() { Id = 9,  Name = "Castelli",           Area = "Piassa",    DeliveryFeeEtb = 75m, OwnerPhone = "0911234575", CommissionRate = 0.18m },
        new() { Id = 10, Name = "Tomoca Bistro",      Area = "Piassa",    DeliveryFeeEtb = 45m, OwnerPhone = "0911234576", CommissionRate = 0.12m },
        new() { Id = 11, Name = "Abucci",             Area = "Megenagna", DeliveryFeeEtb = 65m, OwnerPhone = "0911234577", CommissionRate = 0.15m },
        new() { Id = 12, Name = "Zema Food House",    Area = "Megenagna", DeliveryFeeEtb = 60m, OwnerPhone = "0911234578", CommissionRate = 0.13m }
    };

    public static List<MenuItem> MenuItems => new()
    {
        new() { Id = 1,  RestaurantId = 1,  Name = "Doro Wat",               Category = "Mains",  PriceEtb = 320m },
        new() { Id = 2,  RestaurantId = 1,  Name = "Yetsom Beyaynetu",       Category = "Mains",  PriceEtb = 210m },
        new() { Id = 3,  RestaurantId = 1,  Name = "Tej Glass",              Category = "Drinks", PriceEtb = 90m },
        new() { Id = 4,  RestaurantId = 2,  Name = "Kategna Special Tibs",   Category = "Mains",  PriceEtb = 380m },
        new() { Id = 5,  RestaurantId = 2,  Name = "Shiro Tegamino",         Category = "Mains",  PriceEtb = 180m },
        new() { Id = 6,  RestaurantId = 3,  Name = "Sishu Classic Burger",   Category = "Mains",  PriceEtb = 340m },
        new() { Id = 7,  RestaurantId = 4,  Name = "Kitfo Special",          Category = "Mains",  PriceEtb = 450m },
        new() { Id = 8,  RestaurantId = 5,  Name = "Derek Tibs",             Category = "Mains",  PriceEtb = 410m },
        new() { Id = 9,  RestaurantId = 6,  Name = "Special Kitfo",          Category = "Mains",  PriceEtb = 460m },
        new() { Id = 10, RestaurantId = 7,  Name = "Mahberawi Platter",      Category = "Mains",  PriceEtb = 390m },
        new() { Id = 11, RestaurantId = 8,  Name = "Taitu Vegetarian Buffet",Category = "Mains",  PriceEtb = 260m },
        new() { Id = 12, RestaurantId = 9,  Name = "Tagliatelle Bolognese",  Category = "Mains",  PriceEtb = 480m },
        new() { Id = 13, RestaurantId = 10, Name = "Macchiato",              Category = "Drinks", PriceEtb = 45m },
        new() { Id = 14, RestaurantId = 11, Name = "Grilled Chicken",        Category = "Mains",  PriceEtb = 360m }
        // Restaurant 12 ("Zema Food House") intentionally has 0 items -> tests 200 [] vs 404
    };
}