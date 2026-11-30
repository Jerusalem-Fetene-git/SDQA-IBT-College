using AddisEats.Api.Common;
using AddisEats.Api.Models.Dtos;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orders;

    public OrdersController(IOrderService orders)
    {
        _orders = orders;
    }

    [HttpPost]
    public ActionResult<OrderDto> Create([FromBody] CreateOrderRequest req)
    {
        // Layers 1 to 3 already passed before this line runs
        var result = _orders.Place(req);

        if (!result.IsSuccess)
            return this.ToProblemResult(result);

        return CreatedAtAction(
            nameof(GetOne),
            new { id = result.Value!.Id },
            result.Value.ToDto());
    }

    [HttpGet("{id:int}")]
    public ActionResult<OrderDto> GetOne(int id)
    {
        var result = _orders.GetById(id);

        if (!result.IsSuccess)
            return this.ToProblemResult(result);

        return Ok(result.Value!.ToDto());
    }
}