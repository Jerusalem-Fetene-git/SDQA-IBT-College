using System.Diagnostics;

namespace AddisEats.Api.Middleware;

public class RequestTimingMiddleware
{
    private const long SlowRequestThresholdMs = 1000;

    private readonly RequestDelegate _next;
    private readonly ILogger<RequestTimingMiddleware> _log;

    public RequestTimingMiddleware(
        RequestDelegate next,
        ILogger<RequestTimingMiddleware> log)
    {
        _next = next;
        _log = log;
    }

    public async Task InvokeAsync(HttpContext ctx)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            await _next(ctx);
        }
        finally
        {
            sw.Stop();
            var ms = sw.ElapsedMilliseconds;
            var level = ms > SlowRequestThresholdMs
                ? LogLevel.Warning
                : LogLevel.Information;

            _log.Log(
                level,
                "{Method} {Path} -> {Status} in {Ms}ms",
                ctx.Request.Method,
                ctx.Request.Path,
                ctx.Response.StatusCode,
                ms);
        }
    }
}