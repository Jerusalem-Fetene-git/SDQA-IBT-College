using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AddisEats.Api.Filters;

// Why this cannot be middleware: Middleware only sees the raw HTTP request before routing and model binding,
// whereas an action filter runs inside MVC and sees the resolved action name and its bound C# arguments.
public class AuditActionFilter : IActionFilter
{
    private readonly ILogger<AuditActionFilter> _log;

    public AuditActionFilter(ILogger<AuditActionFilter> log)
    {
        _log = log;
    }

    public void OnActionExecuting(ActionExecutingContext ctx)
    {
        var action = ctx.ActionDescriptor.DisplayName;
        var args = string.Join(
            ", ",
            ctx.ActionArguments.Select(kv => $"{kv.Key}={JsonSerializer.Serialize(kv.Value)}"));

        _log.LogInformation("Audit executing {Action} with args [{Args}]", action, args);
    }

    public void OnActionExecuted(ActionExecutedContext ctx)
    {
        if (ctx.Result is ObjectResult result)
        {
            _log.LogInformation(
                "Audit executed {Action} -> {StatusCode}",
                ctx.ActionDescriptor.DisplayName,
                result.StatusCode);
        }
    }
}