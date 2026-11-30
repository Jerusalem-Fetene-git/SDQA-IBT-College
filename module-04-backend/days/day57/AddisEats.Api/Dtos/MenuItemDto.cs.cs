//namespace AddisEats.Api;

//public class MenuItemDto.cs
//{

//}


namespace AddisEats.Api.Models.Dtos;

public record MenuItemDto(
    int Id,
    string Name,
    string Category,
    decimal PriceEtb);
