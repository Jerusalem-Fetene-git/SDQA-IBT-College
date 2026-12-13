using System.Security.Claims;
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
public class OrdersController : ControllerBase
{
    private readonly InMemoryStore _store;
    private readonly IAuthorizationService _auth;
    private readonly PhotoService _photos;

    public OrdersController(InMemoryStore store, IAuthorizationService auth, PhotoService photos)
    {
        _store = store;
        _auth = auth;
        _photos = photos;
    }

    [Authorize(Roles = "Customer")]
    [EnableRateLimiting("orders")]
    [HttpPost]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public ActionResult<OrderDto> PlaceOrder([FromBody] CreateOrderRequest req)
    {
        var restaurant = _store.Restaurants.FirstOrDefault(r => r.Id == req.RestaurantId);
        if (restaurant is null) return NotFound();

        decimal serverComputedTotal = 0m;
        foreach (var line in req.Items)
        {
            var menuItem = restaurant.MenuItems.FirstOrDefault(m => m.Id == line.MenuItemId);
            if (menuItem is null)
                return BadRequest(new { title = "Invalid menu item in order.", status = 400, traceId = HttpContext.TraceIdentifier });

            serverComputedTotal += menuItem.PriceEtb * line.Quantity;
        }

        var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var order = new Order
        {
            Id = _store.Orders.Max(o => o.Id) + 1,
            CustomerId = customerId,
            RestaurantId = restaurant.Id,
            RestaurantOwnerId = restaurant.OwnerId,
            Status = OrderStatus.Pending,
            TotalEtb = serverComputedTotal,
            IsPaid = false,
            PaymentMethod = "Telebirr",
            PaymentReference = $"TB-{Random.Shared.Next(10000, 99999)}"
        };
        _store.Orders.Add(order);

        return CreatedAtAction(nameof(GetOne), new { id = order.Id }, ToDto(order));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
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
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteOrder(int id)
    {
        var order = _store.Orders.GetValueOrDefault(id);
        if (order is null) return NotFound();

        var can = await _auth.AuthorizeAsync(User, order, OrderOperations.Cancel);
        if (!can.Succeeded) return Forbid();

        _store.Orders.TryRemove(id, out _);
        return NoContent();
    }
    [Authorize(Roles = "Customer,Restaurant")]
    [EnableRateLimiting("orders")]
    [HttpPost("{id:int}/cancel")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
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
    [EnableRateLimiting("orders")]
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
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
    [ProducesResponseType(typeof(PaymentDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PaymentDetailDto>> ViewPayment(int id)
    {
        var order = _store.Orders.FirstOrDefault(o => o.Id == id);
        if (order is null) return NotFound();

        var result = await _auth.AuthorizeAsync(User, order, OrderOperations.ViewPayment);
        if (!result.Succeeded) return Forbid();

        return Ok(new PaymentDetailDto(order.Id, order.TotalEtb, order.IsPaid, order.PaymentMethod, order.PaymentReference));
    }

    [Authorize(Roles = "Courier")]
    [HttpPost("{id:int}/confirmation-photo")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    [ProducesResponseType(typeof(PhotoUploadResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
    public async Task<ActionResult<PhotoUploadResponseDto>> UploadConfirmation(
        int id,
        IFormFile? file,
        [FromForm] string? caption,
        CancellationToken ct)
    {
        var order = _store.Orders.FirstOrDefault(o => o.Id == id);
        if (order is null) return NotFound();

        var can = await _auth.AuthorizeAsync(User, order, OrderOperations.UploadConfirmation);
        if (!can.Succeeded) return Forbid();

        var upload = await _photos.SavePhotoAsync(file, caption, ct);
        if (!upload.Succeeded)
        {
            return StatusCode(upload.Error!.StatusCode, new
            {
                code = upload.Error.Code,
                message = upload.Error.Message,
                status = upload.Error.StatusCode,
                traceId = HttpContext.TraceIdentifier
            });
        }

        var previousStoredName = order.ConfirmationPhoto?.StoredName;
        try
        {
            order.ConfirmationPhoto = upload.Photo;
        }
        catch
        {
            await _photos.DeletePhotoAsync(upload.Photo!.StoredName, ct);
            throw;
        }

        await _photos.DeletePhotoAsync(previousStoredName, ct);

        var url = Url.Action(nameof(GetConfirmation), new { id }) ?? $"/api/v1/orders/{id}/confirmation-photo";
        var dto = new PhotoUploadResponseDto(
            upload.Photo!.OriginalName,
            upload.Photo.VerifiedContentType,
            upload.Photo.SizeBytes,
            upload.Photo.Caption,
            url);

        return CreatedAtAction(nameof(GetConfirmation), new { id }, dto);
    }

    [HttpGet("{id:int}/confirmation-photo")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetConfirmation(int id, CancellationToken ct)
    {
        var order = _store.Orders.FirstOrDefault(o => o.Id == id);
        if (order?.ConfirmationPhoto is null) return NotFound();

        var can = await _auth.AuthorizeAsync(User, order, OrderOperations.Read);
        if (!can.Succeeded) return Forbid();

        var stream = await _photos.OpenPhotoAsync(order.ConfirmationPhoto, ct);
        if (stream is null) return NotFound();

        Response.Headers.CacheControl = "private, no-store";
        return File(stream, order.ConfirmationPhoto.VerifiedContentType);
    }

    private static OrderDto ToDto(Order o) =>
        new(o.Id, o.CustomerId, o.RestaurantId, o.CourierId, o.Status.ToString(), o.TotalEtb, o.IsPaid);
}