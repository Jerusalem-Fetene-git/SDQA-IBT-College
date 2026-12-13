using System.Security.Claims;
using AddisEats.Api.Authorization;
using AddisEats.Api.Models;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly InMemoryStore _store;
    private readonly IAuthorizationService _auth;

    public OrdersController(InMemoryStore store, IAuthorizationService auth)
    {
        _store = store;
        _auth = auth;
    }

    [Authorize(Roles = "Customer")]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<OrderDto> PlaceOrder([FromBody] CreateOrderRequest req)
    {
        var restaurant = _store.Restaurants.FirstOrDefault(r => r.Id == req.RestaurantId);
        if (restaurant is null) return NotFound();

        var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var order = new Order
        {
            Id = _store.Orders.Max(o => o.Id) + 1,
            CustomerId = customerId,
            RestaurantId = restaurant.Id,
            RestaurantOwnerId = restaurant.OwnerId,
            Status = OrderStatus.Pending,
            TotalAmount = req.TotalAmount,
            PaymentMethod = "Telebirr",
            PaymentReference = $"TB-{Random.Shared.Next(10000, 99999)}"
        };
        _store.Orders.Add(order);

        return CreatedAtAction(nameof(GetOne), new { id = order.Id }, ToDto(order));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDto>> GetOne(int id)
    {
        var order = _store.Orders.FirstOrDefault(o => o.Id == id);
        if (order is null) return NotFound();

        var result = await _auth.AuthorizeAsync(User, order, OrderOperations.Read);
        if (!result.Succeeded) return Forbid();

        return Ok(ToDto(order));
    }

    [Authorize(Roles = "Customer,Restaurant")]
    [HttpPost("{id:int}/cancel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDto>> Cancel(int id)
    {
        var order = _store.Orders.FirstOrDefault(o => o.Id == id);
        if (order is null) return NotFound();

        var result = await _auth.AuthorizeAsync(User, order, OrderOperations.Cancel);
        if (!result.Succeeded) return Forbid();

        order.Status = OrderStatus.Cancelled;
        return Ok(ToDto(order));
    }

    [Authorize(Roles = "Restaurant,Courier")]
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDto>> UpdateStatus(int id, [FromBody] UpdateOrderStatusRequest req)
    {
        var order = _store.Orders.FirstOrDefault(o => o.Id == id);
        if (order is null) return NotFound();

        var result = await _auth.AuthorizeAsync(User, order, OrderOperations.UpdateStatus);
        if (!result.Succeeded) return Forbid();

        order.Status = req.Status;
        return Ok(ToDto(order));
    }

    [Authorize(Roles = "Customer,Restaurant")]
    [HttpGet("{id:int}/payment")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PaymentDetailDto>> ViewPayment(int id)
    {
        var order = _store.Orders.FirstOrDefault(o => o.Id == id);
        if (order is null) return NotFound();

        var result = await _auth.AuthorizeAsync(User, order, OrderOperations.ViewPayment);
        if (!result.Succeeded) return Forbid();

        return Ok(new PaymentDetailDto(order.Id, order.TotalAmount, order.PaymentMethod, order.PaymentReference));
    }

    private static OrderDto ToDto(Order o) =>
        new(o.Id, o.CustomerId, o.RestaurantId, o.CourierId, o.Status.ToString(), o.TotalAmount);
}