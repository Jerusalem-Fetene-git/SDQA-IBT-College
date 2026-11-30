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
    private static readonly HashSet<string> AllowedSorts = new(StringComparer.OrdinalIgnoreCase)
    {
        "name", "-name", "deliveryFeeEtb", "-deliveryFeeEtb"
    };

    private readonly IRestaurantService _service;

    public RestaurantsController(IRestaurantService service)
        => _service = service;

    [HttpGet]
    public ActionResult<PagedResult<RestaurantDto>> GetAll([FromQuery] RestaurantQuery q)
    {
        if (q.Page < 1)
            ModelState.AddModelError(nameof(q.Page), "Must be 1 or greater.");

        if (q.Limit is < 1 or > 100)
            ModelState.AddModelError(nameof(q.Limit), "Must be between 1 and 100.");

        if (!string.IsNullOrWhiteSpace(q.Sort) && !AllowedSorts.Contains(q.Sort.Trim()))
            ModelState.AddModelError(nameof(q.Sort), "Must be one of: name, -name, deliveryFeeEtb, -deliveryFeeEtb.");

        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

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
        {
            var problem = new ProblemDetails
            {
                Type = "https://addiseats.et/errors/restaurant-not-found",
                Title = "The restaurant was not found.",
                Status = StatusCodes.Status404NotFound,
                Detail = $"Restaurant {id} does not exist.",
                Instance = HttpContext.Request.Path
            };
            problem.Extensions["code"] = "RESTAURANT_NOT_FOUND";
            return NotFound(problem);
        }

        return found.ToDto();
    }

    [HttpGet("{id:int}/menu")]
    public ActionResult<IReadOnlyList<MenuItemDto>> GetMenu(int id, [FromQuery] string? category)
    {
        // Parent must exist first (404), whereas an existing restaurant with no items returns 200 []
        if (_service.GetById(id) is null)
        {
            var problem = new ProblemDetails
            {
                Type = "https://addiseats.et/errors/restaurant-not-found",
                Title = "The restaurant was not found.",
                Status = StatusCodes.Status404NotFound,
                Detail = $"Restaurant {id} does not exist.",
                Instance = HttpContext.Request.Path
            };
            problem.Extensions["code"] = "RESTAURANT_NOT_FOUND";
            return NotFound(problem);
        }

        var items = _service.GetMenu(id, category)
            .Select(m => m.ToDto())
            .ToList();

        return items;
    }
}