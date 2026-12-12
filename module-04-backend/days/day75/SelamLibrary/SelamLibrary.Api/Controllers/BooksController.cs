using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SelamLibrary.Api.Common;
using SelamLibrary.Api.Dtos;
using SelamLibrary.Api.Services;

namespace SelamLibrary.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/books")]
[Tags("Books")]
public sealed class BooksController : ControllerBase
{
    private readonly IBookService _books;

    public BooksController(IBookService books)
    {
        _books = books;
    }

    /// <summary>Searches and pages the library catalogue across branches.</summary>
    /// <response code="200">Paged catalogue matching the filters.</response>
    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<BookDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<BookDto>>> Search([FromQuery] BookQuery query, CancellationToken ct)
        => this.ToResponse(await _books.SearchAsync(query, ct));

    /// <summary>Gets a single book by its id, including current available copies.</summary>
    /// <response code="200">The requested book.</response>
    /// <response code="404">Book not found.</response>
    [AllowAnonymous]
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(BookDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookDto>> GetById(int id, CancellationToken ct)
        => this.ToResponse(await _books.GetByIdAsync(id, ct));

    /// <summary>Adds a new book title to a library branch (Librarian only).</summary>
    /// <response code="201">Book added to the catalogue.</response>
    /// <response code="400">Invalid book details.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Caller is not a librarian.</response>
    /// <response code="404">Branch does not exist.</response>
    /// <response code="409">A book with the same ISBN already exists at this branch.</response>
    [Authorize(Roles = "Librarian")]
    [EnableRateLimiting("writes")]
    [HttpPost]
    [ProducesResponseType(typeof(BookDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BookDto>> Create([FromBody] CreateBookRequest req, CancellationToken ct)
    {
        var result = await _books.CreateAsync(req, ct);
        return this.ToCreatedResponse(result, nameof(GetById), dto => new { id = dto.Id });
    }
}