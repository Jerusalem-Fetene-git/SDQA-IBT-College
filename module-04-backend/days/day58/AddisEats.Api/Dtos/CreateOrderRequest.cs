using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Validation;

namespace AddisEats.Api.Models.Dtos;

public class CreateOrderRequest : IValidatableObject
{
    [Required(ErrorMessage = "Restaurant ID is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Unknown restaurant.")]
    public int RestaurantId { get; set; }

    [Required(ErrorMessage = "A delivery area is required.")]
    [StringLength(60, MinimumLength = 2, ErrorMessage = "Delivery area must be between 2 and 60 characters.")]
    public string Area { get; set; } = "";

    [Required(ErrorMessage = "A TeleBirr phone number is required.")]
    [EthiopianMobile(ErrorMessage = "Not a valid Ethiopian mobile number.")]
    public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Order items are required.")]
    [MinLength(1, ErrorMessage = "An order needs at least one item.")]
    public List<OrderLineRequest> Items { get; set; } = new();

    public bool IsScheduled { get; set; }
    public string? ScheduledFor { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (IsScheduled && string.IsNullOrWhiteSpace(ScheduledFor))
        {
            yield return new ValidationResult(
                "A scheduled delivery time is required when IsScheduled is true.",
                new[] { nameof(ScheduledFor) });
        }
    }
}

public class OrderLineRequest
{
    [Required(ErrorMessage = "Menu item ID is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Unknown menu item.")]
    public int MenuItemId { get; set; }

    [Required(ErrorMessage = "Quantity is required.")]
    [Range(1, 50, ErrorMessage = "Must be between 1 and 50.")]
    public int Qty { get; set; }
}