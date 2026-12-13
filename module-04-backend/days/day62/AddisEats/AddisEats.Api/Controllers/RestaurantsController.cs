using AddisEats.Api.Authorization;
using AddisEats.Api.Models;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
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
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<object>> BrowseRestaurants()
    {
        return Ok(_store.Restaurants.Select(r => new { r.Id, r.Name }));
    }

    [AllowAnonymous]
    [HttpGet("{id:int}/menu")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<IEnumerable<MenuItem>> BrowseMenu(int id)
    {
        var restaurant = _store.Restaurants.FirstOrDefault(r => r.Id == id);
        if (restaurant is null) return NotFound();

        return Ok(restaurant.MenuItems);
    }

    [Authorize(Policy = "VerifiedRestaurant")]
    [HttpPost("{restaurantId:int}/menu-items")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MenuItem>> CreateMenuItem(int restaurantId, [FromBody] CreateMenuItemRequest req)
    {
        var restaurant = _store.Restaurants.FirstOrDefault(r => r.Id == restaurantId);
        if (restaurant is null) return NotFound();

        var result = await _auth.AuthorizeAsync(User, restaurant, MenuOperations.Create);
        if (!result.Succeeded) return Forbid();

        var nextId = _store.Restaurants.SelectMany(r => r.MenuItems).DefaultIfEmpty().Max(m => m?.Id ?? 0) + 1;
        var item = new MenuItem
        {
            Id = nextId,
            RestaurantId = restaurantId,
            Name = req.Name,
            Price = req.Price
        };
        restaurant.MenuItems.Add(item);

        return CreatedAtAction(nameof(BrowseMenu), new { id = restaurantId }, item);
    }

    [Authorize(Policy = "VerifiedRestaurant")]
    [HttpPut("{restaurantId:int}/menu-items/{itemId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MenuItem>> UpdateMenuItem(
        int restaurantId,
        int itemId,
        [FromBody] UpdateMenuItemRequest req)
    {
        var restaurant = _store.Restaurants.FirstOrDefault(r => r.Id == restaurantId);
        if (restaurant is null) return NotFound();

        var result = await _auth.AuthorizeAsync(User, restaurant, MenuOperations.Update);
        if (!result.Succeeded) return Forbid();

        var item = restaurant.MenuItems.FirstOrDefault(m => m.Id == itemId);
        if (item is null) return NotFound();

        item.Name = req.Name;
        item.Price = req.Price;
        return Ok(item);
    }
}