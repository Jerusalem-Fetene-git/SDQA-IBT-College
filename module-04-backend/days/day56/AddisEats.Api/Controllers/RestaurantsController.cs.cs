//namespace AddisEats.Api;

//public class RestaurantsController.cs
//{

//}


using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Models.Queries;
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
    public ActionResult<PagedResult<RestaurantDto>> GetAll([FromQuery] RestaurantQuery q)
    {
        if (q.Page < 1 || q.Limit is < 1 or > 100)
            return BadRequest();

        var results = _service.Search(q)
            .Select(r => r.ToDto())
            .ToList();

        return new PagedResult<RestaurantDto>(
            results,
            q.Page,
            q.Limit,
            _service.CountAll(q));
    }

    [HttpGet("{id:int}")]
    public ActionResult<RestaurantDto> GetOne(int id)
    {
        var found = _service.GetById(id);

        if (found is null)
            return NotFound();

        return found.ToDto(); // implicit 200 OK
    }
}