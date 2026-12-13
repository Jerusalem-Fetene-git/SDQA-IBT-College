using AddisEats.Api.Authorization;
using AddisEats.Api.Models;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AddisEats.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/menu-items")]
public class MenuItemsController : ControllerBase
{
    private readonly InMemoryStore _store;
    private readonly IAuthorizationService _auth;
    private readonly PhotoService _photos;

    public MenuItemsController(InMemoryStore store, IAuthorizationService auth, PhotoService photos)
    {
        _store = store;
        _auth = auth;
        _photos = photos;
    }

    [Authorize(Policy = "VerifiedRestaurant")]
    [HttpPost("{id:int}/photo")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    [ProducesResponseType(typeof(PhotoUploadResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
    public async Task<ActionResult<PhotoUploadResponseDto>> UploadPhoto(
        int id,
        IFormFile? file,
        [FromForm] string? caption,
        CancellationToken ct)
    {
        //var restaurant = _store.Restaurants.FirstOrDefault(r => r.MenuItems.Any(m => m.Id == id));
        var restaurant = _store.Restaurants.Values.FirstOrDefault(r => r.MenuItems.Any(m => m.Id == id));
        var menuItem = restaurant?.MenuItems.FirstOrDefault(m => m.Id == id);
        if (restaurant is null || menuItem is null) return NotFound();

        // Resource authorization: confirm this verified restaurant owns the menu item
        var can = await _auth.AuthorizeAsync(User, restaurant, MenuOperations.Update);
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

        // Write file first, update row second; rollback file if row update fails; delete old file after
        var previousStoredName = menuItem.Photo?.StoredName;
        try
        {
            menuItem.Photo = upload.Photo;
        }
        catch
        {
            await _photos.DeletePhotoAsync(upload.Photo!.StoredName, ct);
            throw;
        }

        await _photos.DeletePhotoAsync(previousStoredName, ct);

        var url = Url.Action(nameof(GetPhoto), new { id }) ?? $"/api/v1/menu-items/{id}/photo";
        var dto = new PhotoUploadResponseDto(
            upload.Photo!.OriginalName,
            upload.Photo.VerifiedContentType,
            upload.Photo.SizeBytes,
            upload.Photo.Caption,
            url);

        return CreatedAtAction(nameof(GetPhoto), new { id }, dto);
    }

    [AllowAnonymous]
    [EnableRateLimiting("reads")]
    [HttpGet("{id:int}/photo")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPhoto(int id, CancellationToken ct)
    {
       // var menuItem = _store.Restaurants.SelectMany(r => r.MenuItems).FirstOrDefault(m => m.Id == id);
        var menuItem = _store.Restaurants.Values.SelectMany(r => r.MenuItems).FirstOrDefault(m => m.Id == id);
        if (menuItem?.Photo is null) return NotFound();

        var stream = await _photos.OpenPhotoAsync(menuItem.Photo, ct);
        if (stream is null) return NotFound();

        Response.Headers.CacheControl = "public, max-age=604800"; // 7 days — public menu image
        return File(stream, menuItem.Photo.VerifiedContentType);
    }
}