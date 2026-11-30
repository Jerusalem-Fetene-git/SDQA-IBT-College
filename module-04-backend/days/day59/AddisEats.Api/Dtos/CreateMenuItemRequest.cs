using System.ComponentModel.DataAnnotations;
using AddisEats.Api.Validation;

namespace AddisEats.Api.Models.Dtos;

public class CreateMenuItemRequest
{
    [Required(ErrorMessage = "Menu item name is required.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Item name must be between 2 and 80 characters.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Price in ETB is required.")]
    [EtbAmount]
    public decimal PriceEtb { get; set; }
}