//namespace AddisEats.Api;

//public class OrdersController.cs
//{

//}


using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orders;

    public OrdersController(IOrderService orders)
        => _orders = orders;

    [HttpGet("{id:int}")]
    public ActionResult<OrderDto> GetOne(int id)
    {
        var found = _orders.GetById(id);

        if (found is null)
            return NotFound();

        return found.ToDto(); // implicit 200 OK
    }

    [HttpPost]
    public ActionResult<OrderDto> Create([FromBody] CreateOrderRequest req)
    {
        var order = _orders.Place(req);

        // Always use nameof(GetOne) — never a magic string
        return CreatedAtAction(
            nameof(GetOne),
            new { id = order.Id },
            order.ToDto());
    }
}
