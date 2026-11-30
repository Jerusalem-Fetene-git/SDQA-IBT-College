using Microsoft.AspNetCore.Mvc;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/diagnostics")]
public class DiagnosticsController : ControllerBase
{
    [HttpGet("throw")]
    public IActionResult ThrowUnhandled()
    {
        throw new InvalidOperationException(
            "Simulated database connection failure: Server=10.0.0.5;Database=AddisEatsProd;");
    }

    [HttpGet("slow")]
    public async Task<IActionResult> SlowOperation()
    {
        // Triggers RequestTimingMiddleware Warning (> 1000ms)
        await Task.Delay(1200);
        return Ok(new { status = "completed", delayMs = 1200 });
    }
}