using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SelamLibrary.Api.Common;
using SelamLibrary.Api.Dtos;
using SelamLibrary.Api.Services;

namespace SelamLibrary.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/me")]
[Tags("Me")]
public sealed class MeController : ControllerBase
{
    private readonly ILoanService _loans;

    public MeController(ILoanService loans)
    {
        _loans = loans;
    }

    /// <summary>Lists the authenticated caller's own loans, newest first.</summary>
    /// <response code="200">Paged list of the caller's loans.</response>
    /// <response code="401">Authentication required.</response>
    [HttpGet("loans")]
    [ProducesResponseType(typeof(PagedResult<LoanDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PagedResult<LoanDto>>> MyLoans([FromQuery] LoanQuery query, CancellationToken ct)
        => this.ToResponse(await _loans.ForMemberAsync(this.CurrentUserId(), query, ct));
}