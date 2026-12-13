using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public class InMemoryStore
{
    public List<AppUser> Users { get; } = new()
    {
        new AppUser { Id = 1, Email = "almaz@customer.et", Role = "Customer", Verified = true },
        new AppUser { Id = 2, Email = "dawit@customer.et", Role = "Customer", Verified = true },
        new AppUser { Id = 10, Email = "lucy@restaurant.et", Role = "Restaurant", Verified = true },
        new AppUser { Id = 11, Email = "habesha@restaurant.et", Role = "Restaurant", Verified = true },
        new AppUser { Id = 12, Email = "newspot@restaurant.et", Role = "Restaurant", Verified = false },
        new AppUser { Id = 20, Email = "abel@courier.et", Role = "Courier", Verified = true },
        new AppUser { Id = 21, Email = "sara@courier.et", Role = "Courier", Verified = true }
    };

    public List<Restaurant> Restaurants { get; } = new()
    {
        new Restaurant
        {
            Id = 1,
            OwnerId = 10,
            Name = "Lucy Kitchen",
            MenuItems = new()
            {
                new MenuItem { Id = 1, RestaurantId = 1, Name = "Doro Wat", Price = 450m }
            }
        },
        new Restaurant
        {
            Id = 2,
            OwnerId = 11,
            Name = "Habesha Grill",
            MenuItems = new()
            {
                new MenuItem { Id = 2, RestaurantId = 2, Name = "Tibs", Price = 500m }
            }
        },
        new Restaurant
        {
            Id = 3,
            OwnerId = 12,
            Name = "New Spot (Unverified)",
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
            RestaurantOwnerId = 10, // Lucy Kitchen
            CourierId = 20, // Abel
            Status = OrderStatus.Preparing,
            TotalAmount = 450m,
            PaymentMethod = "Telebirr",
            PaymentReference = "TB-91001"
        },
        new Order
        {
            Id = 92,
            CustomerId = 2, // Dawit
            RestaurantId = 2,
            RestaurantOwnerId = 11, // Habesha Grill
            CourierId = 21, // Sara
            Status = OrderStatus.Delivered,
            TotalAmount = 500m,
            PaymentMethod = "CBE Birr",
            PaymentReference = "CBE-92002"
        }
    };
}