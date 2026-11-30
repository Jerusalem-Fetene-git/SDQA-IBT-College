//namespace AddisEats.Api;

//public class MenuController.cs
//{

//}


using AddisEats.Api.Options;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")] // -> api/v1/menu
public class MenuController : ControllerBase
{
    private readonly IMenuService _menuService;
    private readonly MenuOptions _options;

    public MenuController(IMenuService menuService, IOptions<MenuOptions> options)
    {
        _menuService = menuService;
        _options = options.Value;
    }

    [HttpGet] // GET api/v1/menu
    public IActionResult GetAll(
        [FromQuery] string? category,
        [FromQuery] decimal? maxPrice,
        [FromQuery] int page = 1,
        [FromQuery] int? pageSize = null)
    {
        int effectivePageSize = pageSize ?? _options.DefaultPageSize;
        decimal effectiveMaxPrice = maxPrice ?? _options.MaxPriceEtb;

        if (page < 1 || effectivePageSize is < 1 or > 100 || effectiveMaxPrice <= 0m)
            return BadRequest("Invalid paging or maximum price filter.");

        var results = _menuService.GetMenu(category, effectiveMaxPrice, page, effectivePageSize);

        return Ok(new
        {
            data = results,
            page,
            pageSize = effectivePageSize,
            maxPriceEtb = effectiveMaxPrice,
            count = results.Count
        });
    }

    [HttpGet("{id}")] // GET api/v1/menu/2
    public IActionResult GetOne(int id)
        => _menuService.GetById(id) is { } found
            ? Ok(found)
            : NotFound();
}