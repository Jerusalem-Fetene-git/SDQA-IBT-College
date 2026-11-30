using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Common;

public static class ResultExtensions
{
    public static ActionResult ToProblemResult<T>(
        this ControllerBase controller,
        Result<T> result)
    {
        var error = result.Error
            ?? throw new InvalidOperationException("Cannot convert a successful result to a problem response.");

        var slug = error.Code.ToLowerInvariant().Replace('_', '-');

        return controller.Problem(
            type: $"https://addiseats.et/errors/{slug}",
            title: error.Message,
            statusCode: error.Status,
            extensions: new Dictionary<string, object?>
            {
                ["code"] = error.Code,
                ["traceId"] = controller.HttpContext.TraceIdentifier
            });
    }
}