//namespace AddisEats.Api;

//public class IMenuService.cs
//{

//}

using AddisEats.Api.Models;

namespace AddisEats.Api.Services;

public interface IMenuService
{
    void Add(MenuItem item);
    IReadOnlyList<MenuItem> GetMenu(string? category, decimal maxPrice, int page, int pageSize);
    MenuItem? GetById(int id);
    IReadOnlyList<MenuItem> GetByCategory(string category);
    CategoryTotals GetCategoryTotals(string category);
}
