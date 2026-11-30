namespace AddisEats.Api.Models.Domain;

public class MenuItem
{
    public int Id { get; init; }
    public int RestaurantId { get; init; }
    public string Name { get; init; } = "";
    public decimal PriceEtb { get; init; }
}