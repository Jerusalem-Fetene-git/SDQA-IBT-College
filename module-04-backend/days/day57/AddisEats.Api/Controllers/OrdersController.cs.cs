//namespace AddisEats.Api;

//public class OrdersController.cs
//{

//}

using AddisEats.Api.Models;
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orders;
    private readonly IRestaurantService _restaurants;

    public OrdersController(IOrderService orders, IRestaurantService restaurants)
    {
        _orders = orders;
        _restaurants = restaurants;
    }

    [HttpGet("{id:int}")]
    public ActionResult<OrderDto> GetOne(int id)
    {
        var found = _orders.GetById(id);
        if (found is null)
            return NotFound(BuildProblem(404, "ORDER_NOT_FOUND", "order-not-found",
                "The order was not found.", $"Order {id} does not exist."));

        return found.ToDto();
    }

    [HttpPost]
    public ActionResult<OrderDto> Create([FromBody] CreateOrderRequest req)
    {
        if (req.Qty < 1)
            return UnprocessableEntity(BuildProblem(422, "AMOUNT_INVALID", "amount-invalid",
                "Quantity must be at least 1.", "Order quantity must be 1 or greater."));

        if (string.IsNullOrWhiteSpace(req.Area))
        {
            ModelState.AddModelError(nameof(req.Area), "Area is required.");
            return ValidationProblem(ModelState);
        }

        var restaurant = _restaurants.GetById(req.RestaurantId);
        if (restaurant is null)
            return NotFound(BuildProblem(404, "RESTAURANT_NOT_FOUND", "restaurant-not-found",
                "The restaurant was not found.", $"Restaurant {req.RestaurantId} does not exist."));

        var order = _orders.Place(req, restaurant.DeliveryFeeEtb);

        return CreatedAtAction(
            nameof(GetOne),
            new { id = order.Id },
            order.ToDto());
    }

    [HttpPatch("{id:int}/status")]
    public ActionResult<OrderDto> UpdateStatus(int id, [FromBody] UpdateOrderStatusRequest req)
    {
        var existing = _orders.GetById(id);
        if (existing is null)
            return NotFound(BuildProblem(404, "ORDER_NOT_FOUND", "order-not-found",
                "The order was not found.", $"Order {id} does not exist."));

        if (existing.Status == OrderStatus.Delivered)
            return Conflict(BuildProblem(409, "ORDER_ALREADY_DELIVERED", "order-already-delivered",
                "This order cannot be modified.", $"Order {id} has already been delivered."));

        var updated = _orders.UpdateStatus(id, req.Status)!;
        return updated.ToDto();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Cancel(int id)
    {
        var existing = _orders.GetById(id);
        if (existing is null)
            return NotFound(BuildProblem(404, "ORDER_NOT_FOUND", "order-not-found",
                "The order was not found.", $"Order {id} does not exist."));

        if (existing.Status == OrderStatus.Delivered)
            return Conflict(BuildProblem(409, "ORDER_ALREADY_DELIVERED", "order-already-delivered",
                "This order cannot be cancelled.", $"Order {id} has already been delivered."));

        _orders.Delete(id);
        return NoContent(); // 204 with empty body
    }

    private ProblemDetails BuildProblem(int status, string code, string slug, string title, string detail)
    {
        var problem = new ProblemDetails
        {
            Type = $"https://addiseats.et/errors/{slug}",
            Title = title,
            Status = status,
            Detail = detail,
            Instance = HttpContext.Request.Path
        };
        problem.Extensions["code"] = code;
        return problem;
    }
}
