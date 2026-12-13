using System.Collections.Concurrent;
using AddisEats.Api.Models;
using AddisEats.Api.Notifications;
using Microsoft.AspNetCore.Identity;

namespace AddisEats.Api.Services;

public class InMemoryStore
{
    private int _nextUserId = 100;
    private int _nextOrderId = 92;
    private int _nextComplaintId;
    private int _nextMenuItemId = 10;
    private int _aiProviderCallCount;

    public ConcurrentDictionary<int, AppUser> Users { get; } = new();
    public ConcurrentDictionary<string, RefreshTokenRecord> RefreshTokens { get; } = new();
    public ConcurrentDictionary<int, Restaurant> Restaurants { get; } = new();
    public ConcurrentDictionary<int, Order> Orders { get; } = new();
    public ConcurrentDictionary<int, OrderComplaint> Complaints { get; } = new();
    public ConcurrentDictionary<string, NotificationPreference> NotificationPreferences { get; } = new();
    public ConcurrentDictionary<string, SentNotificationRecord> SentNotifications { get; } = new();
    public ConcurrentQueue<DeadLetterNotification> DeadLetters { get; } = new();
    public ConcurrentQueue<DigestEntry> DailyDigestEntries { get; } = new();

    public int NextUserId() => Interlocked.Increment(ref _nextUserId);
    public int NextOrderId() => Interlocked.Increment(ref _nextOrderId);
    public int NextComplaintId() => Interlocked.Increment(ref _nextComplaintId);
    public int NextMenuItemId() => Interlocked.Increment(ref _nextMenuItemId);
    public int IncrementAiCalls() => Interlocked.Increment(ref _aiProviderCallCount);
    public int AiProviderCallCount => Volatile.Read(ref _aiProviderCallCount);

    public InMemoryStore(IPasswordHasher<AppUser> hasher)
    {
        var seedUsers = new[]
        {
            new AppUser { Id = 1, Phone = "0911000011", Email = "almaz@example.com", FullName = "Almaz Bekele", Role = "Customer", Verified = true },
            new AppUser { Id = 2, Phone = "+251911000012", Email = "dawit@example.com", FullName = "Dawit Girma", Role = "Customer", Verified = true },
            new AppUser { Id = 3, Phone = "0911000013", Email = "meron.xss@example.com", FullName = "Meron <script>alert('xss')</script> Tadesse", Role = "Customer", Verified = true },
            new AppUser { Id = 4, Phone = "0711000014", Email = "retry.test@example.com", FullName = "Yonas Alemu", Role = "Customer", Verified = true },
            new AppUser { Id = 10, Phone = "0911223344", Email = "lucy@example.com", FullName = "Lucy Owner", Role = "Restaurant", Verified = true },
            new AppUser { Id = 11, Phone = "0911556677", Email = "habesha@example.com", FullName = "Habesha Owner", Role = "Restaurant", Verified = true },
            new AppUser { Id = 12, Phone = "0911889900", Email = "newspot@example.com", FullName = "New Spot Owner", Role = "Restaurant", Verified = false },
            new AppUser { Id = 20, Phone = "0911334455", Email = "abel@example.com", FullName = "Abel Courier", Role = "Courier", Verified = true },
            new AppUser { Id = 21, Phone = "0911667788", Email = "sara@example.com", FullName = "Sara Courier", Role = "Courier", Verified = true }
        };

        foreach (var user in seedUsers)
        {
            user.PasswordHash = hasher.HashPassword(user, "AddisEats!2026");
            Users[user.Id] = user;
        }

        Restaurants[1] = new Restaurant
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
        };
        Restaurants[2] = new Restaurant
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
        };
        Restaurants[3] = new Restaurant
        {
            Id = 3,
            OwnerId = 12,
            Name = "New Spot (Unverified)",
            OwnerPhone = "+251911889900",
            CommissionRate = 0.18m,
            MenuItems = new()
        };
        // Add a 4th restaurant in InMemoryStore.cs so page=2&limit=2 returns restaurants 3 and 4:
        Restaurants[4] = new Restaurant
        {
            Id = 4,
            OwnerId = 10,
            Name = "Yod Abyssinia",
            Area = "Bole",
            DeliveryFeeEtb = 75m,
            OwnerPhone = "+251911223344",
            CommissionRate = 0.15m,
            MenuItems = new() { new MenuItem { Id = 4, RestaurantId = 4, Name = "Kitfo", PriceEtb = 620m } }
        };

        Orders[91] = new Order
        {
            Id = 91,
            CustomerId = 1,
            RestaurantId = 1,
            RestaurantOwnerId = 10,
            CourierId = 20,
            Status = OrderStatus.Preparing,
            TotalEtb = 450m,
            IsPaid = true,
            PaymentMethod = "Telebirr",
            PaymentReference = "TB-91001"
        };
        Orders[92] = new Order
        {
            Id = 92,
            CustomerId = 2,
            RestaurantId = 2,
            RestaurantOwnerId = 11,
            CourierId = 21,
            Status = OrderStatus.Delivered,
            TotalEtb = 500m,
            IsPaid = true,
            PaymentMethod = "CBE Birr",
            PaymentReference = "CBE-92002"
        };
    }
}