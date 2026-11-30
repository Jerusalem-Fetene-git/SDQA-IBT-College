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
}