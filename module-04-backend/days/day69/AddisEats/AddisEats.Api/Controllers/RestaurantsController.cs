[AllowAnonymous]
[EnableRateLimiting("reads")]
[HttpGet("{id:int}")]
[ProducesResponseType(typeof(RestaurantSummaryDto), StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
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