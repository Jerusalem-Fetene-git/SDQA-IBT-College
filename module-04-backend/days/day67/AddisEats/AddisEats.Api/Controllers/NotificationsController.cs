using System.Security.Claims;
using AddisEats.Api.Models;
using AddisEats.Api.Notifications;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly InMemoryStore _store;

    public NotificationsController(InMemoryStore store)
    {
        _store = store;
    }

    [HttpPut("preferences")]
    [ProducesResponseType(typeof(NotificationPreference), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<NotificationPreference> UpdateOrderStatusPreference([FromBody] UpdateNotificationPreferenceRequest req)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var pref = _store.NotificationPreferences.FirstOrDefault(p => p.UserId == userId && p.Kind == "OrderStatus");

        if (pref is null)
        {
            pref = new NotificationPreference
            {
                UserId = userId,
                Kind = "OrderStatus",
                Email = req.Email,
                Sms = req.Sms
            };
            _store.NotificationPreferences.Add(pref);
        }
        else
        {
            pref.Email = req.Email;
            pref.Sms = req.Sms;
        }

        return Ok(pref);
    }

    [HttpGet("sent")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<IEnumerable<SentNotificationRecord>> GetMySentNotifications()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return Ok(_store.SentNotifications.Where(s => s.RecipientUserId == userId));
    }

    [Authorize(Roles = "Restaurant")]
    [HttpGet("dead-letters")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public ActionResult<IEnumerable<DeadLetterNotification>> GetDeadLetters() =>
        Ok(_store.DeadLetters);
}