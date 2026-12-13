using System.Security.Claims;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace AddisEats.Api.Authorization;

public class OrderRestaurantHandler : AuthorizationHandler<OperationAuthorizationRequirement, Order>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext ctx,
        OperationAuthorizationRequirement req,
        Order order)
    {
        var userId = ctx.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!ctx.User.IsInRole("Restaurant") || order.RestaurantOwnerId.ToString() != userId)
            return Task.CompletedTask;

        if (req.Name == nameof(OrderOperations.Read) ||
            req.Name == nameof(OrderOperations.UpdateStatus) ||
            req.Name == nameof(OrderOperations.ViewPayment))
        {
            ctx.Succeed(req);
        }
        else if (req.Name == nameof(OrderOperations.Cancel) &&
                 order.Status != OrderStatus.Delivered)
        {
            ctx.Succeed(req);
        }

        return Task.CompletedTask;
    }
}