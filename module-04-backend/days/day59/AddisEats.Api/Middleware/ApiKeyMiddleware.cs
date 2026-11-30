using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Middleware;

public class ApiKeyMiddleware
{
    private const string HeaderName = "X-Api-Key";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly RequestDelegate _next;

    public ApiKeyMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext ctx)
    {
        if (!ctx.Request.Headers.TryGetValue(HeaderName, out var apiKey) ||
            string.IsNullOrWhiteSpace(apiKey))
        {
            // Short-circuit: do NOT call _next(ctx)
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
            ctx.Response.ContentType = "application/problem+json";

            var problem = new ProblemDetails
            {
                Type = "https://addiseats.et/errors/unauthorized",
                Title = "Missing X-Api-Key header.",
                Status = StatusCodes.Status401Unauthorized
            };
            problem.Extensions["code"] = "API_KEY_MISSING";
            problem.Extensions["traceId"] = ctx.TraceIdentifier;

            await JsonSerializer.SerializeAsync(ctx.Response.Body, problem, JsonOptions);
            return;
        }

        await _next(ctx);
    }
}