//namespace AddisEats.Api;

//public class RestaurantsController.cs
//{

//}


using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class RestaurantsController : ControllerBase
{
    private readonly IRestaurantService _service;

    public RestaurantsController(IRestaurantService service)
        => _service = service;

    [HttpGet]
    public IActionResult GetAll(
        [FromQuery] string? area,
        [FromQuery] int page = 1,
        [FromQuery] int limit = 20)
    {
        if (page < 1 || limit is < 1 or > 100)
            return BadRequest();

        var results = _service.Search(area, page, limit)
            .Select(r => r.ToDto())
            .ToList();

        return Ok(new { data = results, page, pageSize = limit });
    }

    [HttpGet("{id}")]
    public IActionResult GetOne(int id)
    {
        var found = _service.GetById(id);

        if (found is null)
            return NotFound();

        return Ok(found.ToDto());
    }
}