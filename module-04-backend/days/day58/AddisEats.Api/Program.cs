using AddisEats.Api.Common;
using AddisEats.Api.Middleware;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();

// Shape automatic 400 validation errors to match ProblemDetails + catalogue code
builder.Services.Configure<ApiBehaviorOptions>(o =>
{
    o.InvalidModelStateResponseFactory = ctx =>
    {
        var pd = new ValidationProblemDetails(ctx.ModelState)
        {
            Status = StatusCodes.Status400BadRequest,
            Type = "https://addiseats.et/errors/validation-failed"
        };

        pd.Extensions["code"] = ErrorCodes.ValidationFailed;
        pd.Extensions["traceId"] = ctx.HttpContext.TraceIdentifier;

        return new BadRequestObjectResult(pd);
    };
});

builder.Services.AddSingleton<IOrderService, InMemoryOrderService>();

var app = builder.Build();

// MUST be registered FIRST in the pipeline so it wraps everything downstream
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseStatusCodePages();
app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();