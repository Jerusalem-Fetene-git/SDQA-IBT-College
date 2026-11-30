//namespace AddisEats.Api;

//public class MenuItemMapping.cs
//{

//}


namespace AddisEats.Api.Models.Dtos;

public static class MenuItemMapping
{
    public static MenuItemDto ToDto(this MenuItem m)
        => new MenuItemDto(m.Id, m.Name, m.Category, m.PriceEtb);
}