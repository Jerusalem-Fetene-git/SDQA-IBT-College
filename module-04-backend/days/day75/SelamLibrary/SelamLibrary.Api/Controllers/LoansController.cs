using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SelamLibrary.Api.Authorization;
using SelamLibrary.Api.Common;
using SelamLibrary.Api.Dtos;
using SelamLibrary.Api.Services;

namespace SelamLibrary.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/loans")]
[Tags("Loans")]
public sealed class LoansController : ControllerBase
{
    private readonly ILoanService _loans;
    private readonly IAuthorizationService _auth;

    public LoansController(ILoanService loans, IAuthorizationService auth)
    {
        _loans = loans;
        _auth = auth;
    }

    /// <summary>Requests to borrow an available copy of a book (Member only).</summary>
    /// <response code="201">Loan created and notification queued.</response>
    /// <response code="400">Validation failed or member active loan limit reached.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Only members may borrow books.</response>
    /// <response code="404">Book not found.</response>
    /// <response code="409">No copies available (concurrency race lost or out of stock).</response>
    /// <response code="429">Write rate limit exceeded.</response>
    [Authorize(Roles = "Member")]
    [EnableRateLimiting("writes")]
    [HttpPost]
    [ProducesResponseType(typeof(LoanDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<LoanDto>> Create([FromBody] CreateLoanRequest req, CancellationToken ct)
    {
        var result = await _loans.BorrowAsync(req, this.CurrentUserId(), ct);
        return this.ToCreatedResponse(result, nameof(GetById), dto => new { id = dto.Id });
    }

    /// <summary>Gets a single loan record (loan owner or librarian only).</summary>
    /// <response code="200">The requested loan.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Caller does not own this loan and is not a librarian.</response>
    /// <response code="404">Loan not found.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(LoanDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LoanDto>> GetById(int id, CancellationToken ct)
    {
        var loan = await _loans.GetEntityAsync(id, ct);
        if (loan is null)
            return this.ToErrorResponse(Errors.LoanNotFound);

        var can = await _auth.AuthorizeAsync(User, loan, LoanOperations.Read);
        if (!can.Succeeded)
            return this.ToErrorResponse(Errors.NotYourLoan);

        return this.ToResponse(await _loans.ToDtoAsync(loan, ct));
    }

    /// <summary>Approves a requested loan for pickup (Librarian only).</summary>
    /// <response code="200">Loan approved.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Librarian role required.</response>
    /// <response code="404">Loan not found.</response>
    /// <response code="409">Illegal workflow transition from current state.</response>
    [Authorize(Roles = "Librarian")]
    [HttpPatch("{id:int}/approve")]
    [ProducesResponseType(typeof(LoanDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LoanDto>> Approve(int id, CancellationToken ct)
    {
        var loan = await _loans.GetEntityAsync(id, ct);
        if (loan is null)
            return this.ToErrorResponse(Errors.LoanNotFound);

        var can = await _auth.AuthorizeAsync(User, loan, LoanOperations.Approve);
        if (!can.Succeeded)
            return this.ToErrorResponse(Errors.Forbidden);

        return this.ToResponse(await _loans.ApproveAsync(loan, ct));
    }

    /// <summary>Marks an approved or requested loan as physically checked out (Librarian only).</summary>
    /// <response code="200">Loan checked out.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Librarian role required.</response>
    /// <response code="404">Loan not found.</response>
    /// <response code="409">Illegal workflow transition from current state.</response>
    [Authorize(Roles = "Librarian")]
    [HttpPatch("{id:int}/checkout")]
    [ProducesResponseType(typeof(LoanDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LoanDto>> Checkout(int id, CancellationToken ct)
    {
        var loan = await _loans.GetEntityAsync(id, ct);
        if (loan is null)
            return this.ToErrorResponse(Errors.LoanNotFound);

        var can = await _auth.AuthorizeAsync(User, loan, LoanOperations.Checkout);
        if (!can.Succeeded)
            return this.ToErrorResponse(Errors.Forbidden);

        return this.ToResponse(await _loans.CheckoutAsync(loan, ct));
    }

    /// <summary>Marks a checked-out loan as returned, freeing the copy (Librarian only).</summary>
    /// <response code="200">Loan returned.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Librarian role required.</response>
    /// <response code="404">Loan not found.</response>
    /// <response code="409">Illegal workflow transition from current state.</response>
    [Authorize(Roles = "Librarian")]
    [HttpPatch("{id:int}/return")]
    [ProducesResponseType(typeof(LoanDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LoanDto>> Return(int id, CancellationToken ct)
    {
        var loan = await _loans.GetEntityAsync(id, ct);
        if (loan is null)
            return this.ToErrorResponse(Errors.LoanNotFound);

        var can = await _auth.AuthorizeAsync(User, loan, LoanOperations.Return);
        if (!can.Succeeded)
            return this.ToErrorResponse(Errors.Forbidden);

        return this.ToResponse(await _loans.ReturnAsync(loan, ct));
    }

    /// <summary>Cancels a requested or approved loan before checkout (owner or librarian).</summary>
    /// <response code="200">Loan cancelled and copy freed.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Caller does not own this loan and is not a librarian.</response>
    /// <response code="404">Loan not found.</response>
    /// <response code="409">Loan cannot be cancelled in its current state.</response>
    [HttpPatch("{id:int}/cancel")]
    [ProducesResponseType(typeof(LoanDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LoanDto>> Cancel(int id, CancellationToken ct)
    {
        var loan = await _loans.GetEntityAsync(id, ct);
        if (loan is null)
            return this.ToErrorResponse(Errors.LoanNotFound);

        var can = await _auth.AuthorizeAsync(User, loan, LoanOperations.Cancel);
        if (!can.Succeeded)
            return this.ToErrorResponse(Errors.NotYourLoan);

        return this.ToResponse(await _loans.CancelAsync(loan, ct));
    }
}