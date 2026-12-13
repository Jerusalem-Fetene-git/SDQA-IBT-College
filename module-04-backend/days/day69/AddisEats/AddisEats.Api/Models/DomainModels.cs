using System.ComponentModel.DataAnnotations;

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
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "Customer"; // "Customer", "Restaurant", "Courier"
    public bool Verified { get; set; }
}

public class RefreshTokenRecord
{
    public string TokenHash { get; set; } = string.Empty;
    public int UserId { get; set; }
    public DateTime ExpiresAtUtc { get; set; }
    public bool Revoked { get; set; }
}

public class Restaurant
{
    public int Id { get; set; }
    public int OwnerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string OwnerPhone { get; set; } = string.Empty;     // Internal only — never returned in DTOs
    public decimal CommissionRate { get; set; } = 0.15m;       // Internal only — never returned in DTOs
    public List<MenuItem> MenuItems { get; set; } = new();
}

public class MenuItem
{
    public int Id { get; set; }
    public int RestaurantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal PriceEtb { get; set; }
    // On MenuItem:
    public StoredPhoto? Photo { get; set; }
}

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int RestaurantId { get; set; }
    public int RestaurantOwnerId { get; set; }
    public int? CourierId { get; set; }
    public OrderStatus Status { get; set; }
    public decimal TotalEtb { get; set; }
    public bool IsPaid { get; set; }
    public string PaymentReference { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    // On Order:
    public StoredPhoto? ConfirmationPhoto { get; set; }

    // Inside Order class:
public DateTime PlacedOnUtc { get; set; } = DateTime.UtcNow;

    // Inside Order class:
    public long Version { get; set; } = 1;
}

// Strict Input DTOs (Allow-lists — never accept Role, CustomerId, TotalEtb, or IsPaid)
public record RegisterRequest(
    [Required, MaxLength(20)] string Phone,
    [Required, EmailAddress, MaxLength(120)] string Email,
    [Required, MaxLength(100)] string FullName,
    [Required, MinLength(8), MaxLength(100)] string Password);

public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password);

public record RefreshRequest([Required] string RefreshToken);

public record CreateMenuItemRequest(
    [Required, MaxLength(100)] string Name,
    [Range(1, 50000)] decimal PriceEtb);

public record UpdateMenuItemRequest(
    [Required, MaxLength(100)] string Name,
    [Range(1, 50000)] decimal PriceEtb);

public record CreateOrderItemRequest(
    [Range(1, int.MaxValue)] int MenuItemId,
    [Range(1, 50)] int Quantity);

public record CreateOrderRequest(
    [Range(1, int.MaxValue)] int RestaurantId,
    [Required, MinLength(1), MaxLength(50, ErrorMessage = "At most 50 items per order.")]
    List<CreateOrderItemRequest> Items);

public record UpdateOrderStatusRequest(OrderStatus Status);

// Strict Output DTOs (Hide PasswordHash, OwnerPhone, CommissionRate, RestaurantOwnerId)
public record UserProfileDto(int Id, string Email, string FullName, string Role, bool Verified);
public record AuthResponseDto(string AccessToken, string RefreshToken, int ExpiresInSeconds);
public record RestaurantSummaryDto(int Id, string Name);
public record MenuItemDto(int Id, int RestaurantId, string Name, decimal PriceEtb);
public record OrderDto(int Id, int CustomerId, int RestaurantId, int? CourierId, string Status, decimal TotalEtb, bool IsPaid);
public record PaymentDetailDto(int OrderId, decimal AmountEtb, bool IsPaid, string PaymentMethod, string PaymentReference);

// Add DTO:
public record UpdateNotificationPreferenceRequest(bool Email, bool Sms);
// Add inside AddisEats.Api.Models namespace:
public class StoredPhoto
{
    public string StoredName { get; set; } = string.Empty;
    public string OriginalName { get; set; } = string.Empty;
    public string VerifiedContentType { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
    public string? Caption { get; set; }
    public DateTime UploadedAtUtc { get; set; }
}

public record PhotoUploadResponseDto(
    string OriginalName,
    string ContentType,
    long SizeBytes,
    string? Caption,
    string Url);

// Add DTO (change only — no entities, tokens, money, or PII):
public record OrderStatusChangedDto(
    int OrderId,
    string Status,
    long Sequence,
    DateTime UpdatedAtUtc);

// Add inside AddisEats.Api.Models namespace:
public class OrderComplaint
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public string Text { get; set; } = string.Empty;
    public string Status { get; set; } = "Unclassified"; // Unclassified | Classified | QueuedDefault
    public string Category { get; set; } = "Other";
    public double Confidence { get; set; }
    public string SupportQueue { get; set; } = "GeneralSupport";
    public bool CacheHit { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}

public record CreateComplaintRequest(
    [Required, MinLength(5), MaxLength(1000)] string Text);

public record ComplaintDto(
    int Id,
    int OrderId,
    string Status,
    string Category,
    double Confidence,
    string SupportQueue,
    bool CacheHit,
    DateTime CreatedAtUtc);


// In Models/DomainModels.cs:
public class Restaurant
{
    public int Id { get; set; }
    public int OwnerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Area { get; set; } = "Bole";
    public decimal DeliveryFeeEtb { get; set; } = 60m;
    public string OwnerPhone { get; set; } = string.Empty;     // Internal only
    public decimal CommissionRate { get; set; } = 0.15m;       // Internal only
    public List<MenuItem> MenuItems { get; set; } = new();
}

public record RestaurantSummaryDto(int Id, string Name, string Area, decimal DeliveryFeeEtb);