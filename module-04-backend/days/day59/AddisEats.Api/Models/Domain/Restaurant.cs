namespace AddisEats.Api.Models.Domain;

public class Restaurant
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public bool IsOpen { get; init; }
}