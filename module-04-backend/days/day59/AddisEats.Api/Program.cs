using AddisEats.Api.Common;
using AddisEats.Api.Filters;
using AddisEats.Api.Middleware;
using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(o =>
{
    o.Filters.Add<AuditActionFilter>();
});
builder.Services.AddProblemDetails();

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

// 1. Outermost: catches unhandled exceptions from everything below
app.UseMiddleware<ExceptionHandlingMiddleware>();

// 2. Correlation id before any logging so every downstream log carries it
app.UseMiddleware<CorrelationIdMiddleware>();

// 3. Request timing wraps routing, auth, filters, and controllers
app.UseMiddleware<RequestTimingMiddleware>();

app.UseStatusCodePages();

// if (app.Environment.IsDevelopment())
// {
//     app.UseSwagger();      // Day 60
//     app.UseSwaggerUI();    // Day 60
// }

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// app.UseCors("frontend");   // Day 55
app.UseRouting();
// app.UseRateLimiter();      // Day 63
// app.UseAuthentication();   // Day 61 — MUST come before UseAuthorization
app.UseAuthorization();       // Day 62

// Isolated /admin branch protected by ApiKeyMiddleware
app.Map("/admin", adminBranch =>
{
    adminBranch.UseMiddleware<ApiKeyMiddleware>();
    adminBranch.Run(async ctx =>
    {
        ctx.Response.ContentType = "application/json";
        await ctx.Response.WriteAsJsonAsync(new
        {
            area = "admin",
            status = "authorized",
            path = ctx.Request.Path.Value ?? "/",
            correlationId = ctx.TraceIdentifier
        });
    });
});

// Terminal endpoint execution
app.MapControllers();

app.Run();