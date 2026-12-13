using System.Security.Claims;
using AddisEats.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace AddisEats.Api.Authorization;

public class OrderCourierHandler : AuthorizationHandler<OperationAuthorizationRequirement, Order>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext ctx,
        OperationAuthorizationRequirement req,
        Order order)
    {
        var userId = ctx.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!ctx.User.IsInRole("Courier") || order.CourierId?.ToString() != userId)
            return Task.CompletedTask;
                // In OrderCourierHandler.cs:
if (req.Name == nameof(OrderOperations.Read) ||
    req.Name == nameof(OrderOperations.UpdateStatus) ||
    req.Name == nameof(OrderOperations.UploadConfirmation))
{
    ctx.Succeed(req);
}

        if (req.Name == nameof(OrderOperations.Read) ||
            req.Name == nameof(OrderOperations.UpdateStatus))
        {
            ctx.Succeed(req);
        }

        return Task.CompletedTask;
    }


}