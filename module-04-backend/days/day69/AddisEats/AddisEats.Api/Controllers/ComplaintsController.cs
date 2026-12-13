using System.Security.Claims;
using AddisEats.Api.Authorization;
using AddisEats.Api.Events;
using AddisEats.Api.Models;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/orders/{orderId:int}/complaints")]
public class ComplaintsController : ControllerBase
{
    private readonly InMemoryStore _store;
    private readonly IAuthorizationService _auth;
    private readonly IEventBus _events;

    public ComplaintsController(InMemoryStore store, IAuthorizationService auth, IEventBus events)
    {
        _store = store;
        _auth = auth;
        _events = events;
    }

    [Authorize(Roles = "Customer")]
    [HttpPost]
    [ProducesResponseType(typeof(ComplaintDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ComplaintDto>> CreateComplaint(
        int orderId,
        [FromBody] CreateComplaintRequest req)
    {
        var order = _store.Orders.FirstOrDefault(o => o.Id == orderId);
        if (order is null) return NotFound();

        var can = await _auth.AuthorizeAsync(User, order, OrderOperations.FileComplaint);
        if (!can.Succeeded) return Forbid();

        var customerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var complaint = new OrderComplaint
        {
            Id = _store.Complaints.DefaultIfEmpty().Max(c => c?.Id ?? 0) + 1,
            OrderId = order.Id,
            CustomerId = customerId,
            Text = req.Text.Trim(),
            Status = "Unclassified",
            Category = "Other",
            SupportQueue = "GeneralSupport",
            CreatedAtUtc = DateTime.UtcNow
        };
        _store.Complaints.Add(complaint);

        // Raise event and return 201 immediately — nothing waits for the model
        _events.Raise(new ComplaintRaisedEvent(complaint.Id, HttpContext.TraceIdentifier));

        var dto = ToDto(complaint);
        return CreatedAtAction(nameof(GetComplaint), new { orderId, complaintId = complaint.Id }, dto);
    }

    [HttpGet("{complaintId:int}")]
    [ProducesResponseType(typeof(ComplaintDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ComplaintDto>> GetComplaint(int orderId, int complaintId)
    {
        var order = _store.Orders.FirstOrDefault(o => o.Id == orderId);
        var complaint = _store.Complaints.FirstOrDefault(c => c.Id == complaintId && c.OrderId == orderId);
        if (order is null || complaint is null) return NotFound();

        var can = await _auth.AuthorizeAsync(User, order, OrderOperations.Read);
        if (!can.Succeeded) return Forbid();

        return Ok(ToDto(complaint));
    }

    private static ComplaintDto ToDto(OrderComplaint c) =>
        new(c.Id, c.OrderId, c.Status, c.Category, c.Confidence, c.SupportQueue, c.CacheHit, c.CreatedAtUtc);
}