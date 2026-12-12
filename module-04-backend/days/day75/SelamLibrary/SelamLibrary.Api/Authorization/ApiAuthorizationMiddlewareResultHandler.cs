using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Microsoft.AspNetCore.Mvc;
using SelamLibrary.Api.Common;

namespace SelamLibrary.Api.Authorization;

public sealed class ApiAuthorizationMiddlewareResultHandler : IAuthorizationMiddlewareResultHandler
{
    private readonly AuthorizationMiddlewareResultHandler _defaultHandler = new();

    public async Task HandleAsync(
        RequestDelegate next,
        HttpContext context,
        AuthorizationPolicy policy,
        PolicyAuthorizationResult authorizeResult)
    {
        if (authorizeResult.Challenged)
        {
            context.Response.StatusCode = Errors.Unauthorized.Status;
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Title = Errors.Unauthorized.Message,
                Status = Errors.Unauthorized.Status,
                Extensions =
                {
                    ["code"] = Errors.Unauthorized.Code,
                    ["traceId"] = context.TraceIdentifier
                }
            });
            return;
        }

        if (authorizeResult.Forbidden)
        {
            context.Response.StatusCode = Errors.Forbidden.Status;
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Title = Errors.Forbidden.Message,
                Status = Errors.Forbidden.Status,
                Extensions =
                {
                    ["code"] = Errors.Forbidden.Code,
                    ["traceId"] = context.TraceIdentifier
                }
            });
            return;
        }

        await _defaultHandler.HandleAsync(next, context, policy, authorizeResult);
    }
}