using AddisEats.Api.Authorization;
using AddisEats.Api.Models;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AddisEats.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class RestaurantsController : ControllerBase
{
    private readonly InMemoryStore _store;
    private readonly IAuthorizationService _auth;

    public RestaurantsController(InMemoryStore store, IAuthorizationService auth)
    {
        _store = store;
        _auth = auth;
    }

    [AllowAnonymous]
    [EnableRateLimiting("reads")]
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public ActionResult<object> BrowseRestaurants([FromQuery] int page = 1, [FromQuery] int limit = 20)
    {
        page = Math.Max(page, 1);
        limit = Math.Clamp(limit, 1, 100);

        var items = _store.Restaurants.Values
            .OrderBy(r => r.Id)
            .Skip((page - 1) * limit)
            .Take(limit)
            .Select(r => new RestaurantSummaryDto(r.Id, r.Name, r.Area, r.DeliveryFeeEtb));

        return Ok(new { page, limit, items });
    }

    [AllowAnonymous]
    [EnableRateLimiting("reads")]
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(RestaurantSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public ActionResult<RestaurantSummaryDto> GetOneRestaurant(int id)
    {
        var r = _store.Restaurants.GetValueOrDefault(id);
        if (r is null)
        {
            return NotFound(new
            {
                code = "RESTAURANT_NOT_FOUND",
                message = "Restaurant not found.",
                status = 404,
                traceId = HttpContext.TraceIdentifier
            });
        }

        return Ok(new RestaurantSummaryDto(r.Id, r.Name, r.Area, r.DeliveryFeeEtb));
    }

    [AllowAnonymous]
    [EnableRateLimiting("reads")]
    [HttpGet("{id:int}/menu")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public ActionResult<object> BrowseMenu(int id, [FromQuery] int page = 1, [FromQuery] int limit = 20)
    {
        var restaurant = _store.Restaurants.GetValueOrDefault(id);
        if (restaurant is null) return NotFound();

        page = Math.Max(page, 1);
        limit = Math.Clamp(limit, 1, 100);

        var items = restaurant.MenuItems
            .OrderBy(m => m.Id)
            .Skip((page - 1) * limit)
            .Take(limit)
            .Select(m => new MenuItemDto(m.Id, m.RestaurantId, m.Name, m.PriceEtb));

        return Ok(new { page, limit, items });
    }

    [Authorize(Policy = "VerifiedRestaurant")]
    [HttpPost("{restaurantId:int}/menu-items")]
    [ProducesResponseType(typeof(MenuItemDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MenuItemDto>> CreateMenuItem(int restaurantId, [FromBody] CreateMenuItemRequest req)
    {
        var restaurant = _store.Restaurants.GetValueOrDefault(restaurantId);
        if (restaurant is null) return NotFound();

        var result = await _auth.AuthorizeAsync(User, restaurant, MenuOperations.Create);
        if (!result.Succeeded) return Forbid();

        var item = new MenuItem
        {
            Id = _store.NextMenuItemId(),
            RestaurantId = restaurantId,
            Name = req.Name.Trim(),
            PriceEtb = req.PriceEtb
        };
        restaurant.MenuItems.Add(item);

        var dto = new MenuItemDto(item.Id, item.RestaurantId, item.Name, item.PriceEtb);
        return CreatedAtAction(nameof(BrowseMenu), new { id = restaurantId }, dto);
    }

    [Authorize(Policy = "VerifiedRestaurant")]
    [HttpPut("{restaurantId:int}/menu-items/{itemId:int}")]
    [ProducesResponseType(typeof(MenuItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MenuItemDto>> UpdateMenuItem(
        int restaurantId,
        int itemId,
        [FromBody] UpdateMenuItemRequest req)
    {
        var restaurant = _store.Restaurants.GetValueOrDefault(restaurantId);
        if (restaurant is null) return NotFound();

        var result = await _auth.AuthorizeAsync(User, restaurant, MenuOperations.Update);
        if (!result.Succeeded) return Forbid();

        var item = restaurant.MenuItems.FirstOrDefault(m => m.Id == itemId);
        if (item is null) return NotFound();

        item.Name = req.Name.Trim();
        item.PriceEtb = req.PriceEtb;
        return Ok(new MenuItemDto(item.Id, item.RestaurantId, item.Name, item.PriceEtb));
    }
}