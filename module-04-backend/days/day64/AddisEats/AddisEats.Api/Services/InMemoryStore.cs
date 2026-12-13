using AddisEats.Api.Models;
using Microsoft.AspNetCore.Identity;

namespace AddisEats.Api.Services;

public class InMemoryStore
{
    public List<AppUser> Users { get; } = new();
    public List<RefreshTokenRecord> RefreshTokens { get; } = new();

    public List<Restaurant> Restaurants { get; } = new()
    {
        new Restaurant
        {
            Id = 1,
            OwnerId = 10,
            Name = "Lucy Kitchen",
            OwnerPhone = "+251911223344",
            CommissionRate = 0.15m,
            MenuItems = new()
            {
                new MenuItem { Id = 1, RestaurantId = 1, Name = "Doro Wat", PriceEtb = 450m },
                new MenuItem { Id = 2, RestaurantId = 1, Name = "Shiro", PriceEtb = 250m }
            }
        },
        new Restaurant
        {
            Id = 2,
            OwnerId = 11,
            Name = "Habesha Grill",
            OwnerPhone = "+251911556677",
            CommissionRate = 0.12m,
            MenuItems = new()
            {
                new MenuItem { Id = 3, RestaurantId = 2, Name = "Tibs", PriceEtb = 500m }
            }
        },
        new Restaurant
        {
            Id = 3,
            OwnerId = 12,
            Name = "New Spot (Unverified)",
            OwnerPhone = "+251911889900",
            CommissionRate = 0.18m,
            MenuItems = new()
        }
    };

    public List<Order> Orders { get; } = new()
    {
        new Order
        {
            Id = 91,
            CustomerId = 1, // Almaz
            RestaurantId = 1,
            RestaurantOwnerId = 10,
            CourierId = 20, // Abel
            Status = OrderStatus.Preparing,
            TotalEtb = 450m,
            IsPaid = true,
            PaymentMethod = "Telebirr",
            PaymentReference = "TB-91001"
        },
        new Order
        {
            Id = 92,
            CustomerId = 2, // Dawit
            RestaurantId = 2,
            RestaurantOwnerId = 11,
            CourierId = 21, // Sara
            Status = OrderStatus.Delivered,
            TotalEtb = 500m,
            IsPaid = true,
            PaymentMethod = "CBE Birr",
            PaymentReference = "CBE-92002"
        }
    };

    public InMemoryStore(IPasswordHasher<AppUser> hasher)
    {
        var seedUsers = new[]
        {
            new AppUser { Id = 1, Phone = "+251911000011", Email = "almaz@customer.et", FullName = "Almaz", Role = "Customer", Verified = true },
            new AppUser { Id = 2, Phone = "+251911000012", Email = "dawit@customer.et", FullName = "Dawit", Role = "Customer", Verified = true },
            new AppUser { Id = 10, Phone = "+251911223344", Email = "lucy@restaurant.et", FullName = "Lucy Owner", Role = "Restaurant", Verified = true },
            new AppUser { Id = 11, Phone = "+251911556677", Email = "habesha@restaurant.et", FullName = "Habesha Owner", Role = "Restaurant", Verified = true },
            new AppUser { Id = 12, Phone = "+251911889900", Email = "newspot@restaurant.et", FullName = "New Spot Owner", Role = "Restaurant", Verified = false },
            new AppUser { Id = 20, Phone = "+251911334455", Email = "abel@courier.et", FullName = "Abel", Role = "Courier", Verified = true },
            new AppUser { Id = 21, Phone = "+251911667788", Email = "sara@courier.et", FullName = "Sara", Role = "Courier", Verified = true }
        };

        foreach (var user in seedUsers)
        {
            user.PasswordHash = hasher.HashPassword(user, "AddisEats!2026");
            Users.Add(user);
        }
    }
}