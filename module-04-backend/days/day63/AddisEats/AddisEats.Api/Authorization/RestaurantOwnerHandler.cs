using System.Security.Claims;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace AddisEats.Api.Authorization;

public class RestaurantOwnerHandler : AuthorizationHandler<OperationAuthorizationRequirement, Restaurant>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext ctx,
        OperationAuthorizationRequirement req,
        Restaurant restaurant)
    {
        var userId = ctx.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!ctx.User.IsInRole("Restaurant") || restaurant.OwnerId.ToString() != userId)
            return Task.CompletedTask;

        if (req.Name == nameof(MenuOperations.Create) ||
            req.Name == nameof(MenuOperations.Update))
        {
            ctx.Succeed(req);
        }

        return Task.CompletedTask;
    }
}