using System.Text.Json;
using AddisEats.Api.Common;
using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _log;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> log)
    {
        _next = next;
        _log = log;
    }

    public async Task InvokeAsync(HttpContext ctx)
    {
        try
        {
            await _next(ctx);
        }
        catch (Exception ex)
        {
            await WriteProblemAsync(ctx, ex);
        }
    }

    private async Task WriteProblemAsync(HttpContext ctx, Exception ex)
    {
        var (status, code, title) = ex switch
        {
            ArgumentException => (StatusCodes.Status400BadRequest, ErrorCodes.BadArgument, ex.Message),
            UnauthorizedAccessException => (StatusCodes.Status403Forbidden, ErrorCodes.Forbidden, "Not permitted."),
            NotFoundException e => (StatusCodes.Status404NotFound, e.Code, e.Message),
            PaymentDeclinedException e => (StatusCodes.Status402PaymentRequired, ErrorCodes.PaymentDeclined, e.Message),
            GatewayUnreachableException => (StatusCodes.Status503ServiceUnavailable, ErrorCodes.UpstreamDown, "Try again shortly."),
            _ => (StatusCodes.Status500InternalServerError, ErrorCodes.InternalError, "An unexpected error occurred.")
        };

        _log.LogError(
            ex,
            "Unhandled {Code} on {Method} {Path} for {Trace}",
            code,
            ctx.Request.Method,
            ctx.Request.Path,
            ctx.TraceIdentifier);

        var slug = code.ToLowerInvariant().Replace('_', '-');
        var problem = new ProblemDetails
        {
            Type = $"https://addiseats.et/errors/{slug}",
            Title = title,
            Status = status
        };

        // Never expose stack traces, ex.Message (on 500), or internal details to the client
        problem.Extensions["code"] = code;
        problem.Extensions["traceId"] = ctx.TraceIdentifier;

        ctx.Response.StatusCode = status;
        ctx.Response.ContentType = "application/problem+json";

        await JsonSerializer.SerializeAsync(ctx.Response.Body, problem, JsonOptions);
    }
}