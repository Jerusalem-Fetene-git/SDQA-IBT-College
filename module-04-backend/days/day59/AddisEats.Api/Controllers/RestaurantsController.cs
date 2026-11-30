using AddisEats.Api.Common;
using AddisEats.Api.Models.Domain;
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/restaurants")]
public class RestaurantsController : ControllerBase
{
    private readonly IOrderService _orders;

    public RestaurantsController(IOrderService orders)
    {
        _orders = orders;
    }

    [HttpPost("{restaurantId:int}/menu-items")]
    public ActionResult<MenuItem> AddMenuItem(
        int restaurantId,
        [FromBody] CreateMenuItemRequest req)
    {
        var result = _orders.AddMenuItem(restaurantId, req);

        if (!result.IsSuccess)
            return this.ToProblemResult(result);

        return Created($"/api/v1/restaurants/{restaurantId}/menu-items/{result.Value!.Id}", result.Value);
    }
}