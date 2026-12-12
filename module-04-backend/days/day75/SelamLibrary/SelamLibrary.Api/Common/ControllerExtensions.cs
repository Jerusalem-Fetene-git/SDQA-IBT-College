using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;

namespace SelamLibrary.Api.Common;

public static class ControllerExtensions
{
    public static ActionResult<T> ToResponse<T>(this ControllerBase controller, Result<T> result)
    {
        if (result.IsSuccess)
            return controller.Ok(result.Value);

        return controller.ToErrorResponse(result.Error!);
    }

    public static ActionResult<T> ToCreatedResponse<T>(
        this ControllerBase controller,
        Result<T> result,
        string actionName,
        Func<T, object> routeValuesFactory)
    {
        if (result.IsSuccess)
            return controller.CreatedAtAction(actionName, routeValuesFactory(result.Value!), result.Value);

        return controller.ToErrorResponse(result.Error!);
    }

    public static ObjectResult ToErrorResponse(this ControllerBase controller, Error error)
    {
        var problem = new ProblemDetails
        {
            Title = error.Message,
            Status = error.Status
        };
        problem.Extensions["code"] = error.Code;
        problem.Extensions["traceId"] = controller.HttpContext.TraceIdentifier;

        var result = new ObjectResult(problem)
        {
            StatusCode = error.Status
        };
        result.ContentTypes.Add("application/problem+json");
        return result;
    }

    public static int CurrentUserId(this ControllerBase controller)
    {
        var raw = controller.User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(raw, out var id)
            ? id
            : throw new InvalidOperationException("Authenticated user id claim is missing.");
    }
}