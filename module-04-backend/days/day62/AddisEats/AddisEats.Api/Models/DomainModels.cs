namespace AddisEats.Api.Models;

public enum OrderStatus
{
    Pending,
    Preparing,
    OutForDelivery,
    Delivered,
    Cancelled
}

public class AppUser
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty; // "Customer", "Restaurant", "Courier"
    public bool Verified { get; set; }
}

public class Restaurant
{
    public int Id { get; set; }
    public int OwnerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<MenuItem> MenuItems { get; set; } = new();
}

public class MenuItem
{
    public int Id { get; set; }
    public int RestaurantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int RestaurantId { get; set; }
    public int RestaurantOwnerId { get; set; }
    public int? CourierId { get; set; }
    public OrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public string PaymentReference { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
}

public record LoginRequest(string Email, string Password);
public record CreateMenuItemRequest(string Name, decimal Price);
public record UpdateMenuItemRequest(string Name, decimal Price);
public record CreateOrderRequest(int RestaurantId, decimal TotalAmount);
public record UpdateOrderStatusRequest(OrderStatus Status);

public record OrderDto(int Id, int CustomerId, int RestaurantId, int? CourierId, string Status, decimal TotalAmount);
public record PaymentDetailDto(int OrderId, decimal Amount, string PaymentMethod, string PaymentReference);