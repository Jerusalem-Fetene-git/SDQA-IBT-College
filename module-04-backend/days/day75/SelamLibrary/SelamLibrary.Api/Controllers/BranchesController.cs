using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SelamLibrary.Api.Common;
using SelamLibrary.Api.Dtos;
using SelamLibrary.Api.Services;

namespace SelamLibrary.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/branches")]
[Tags("Branches")]
public sealed class BranchesController : ControllerBase
{
    private readonly IBookService _books;

    public BranchesController(IBookService books)
    {
        _books = books;
    }

    /// <summary>Lists all Selam Library branches across Addis Ababa.</summary>
    /// <response code="200">Returns all branches.</response>
    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<BranchDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<BranchDto>>> List(CancellationToken ct)
        => this.ToResponse(await _books.ListBranchesAsync(ct));
}