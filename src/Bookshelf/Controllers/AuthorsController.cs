using Bookshelf.Enums;
using Bookshelf.Model;
using Bookshelf.Services;
using Bookshelf.Utility;
using Bookshelf.Validations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bookshelf.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthorsController : ControllerBase
{
    private readonly IAuthorService _authorService;

    public AuthorsController(
        IAuthorService authorService)
    {
        _authorService = authorService;
    }
    
    [HttpGet]
    [Authorize(Roles = $"{RolesHelper.Developer}, {RolesHelper.User}")]
    public async Task<ActionResult<List<Author>>> GetAuthorsAsync()
    {
        var operationResult = await _authorService.GetAuthorsAsync();

        return operationResult.Status == OperationStatus.Success 
            ? Ok(operationResult.Result) 
            : Problem("Something went wrong - couldn't fetch authors");
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = $"{RolesHelper.Developer}, {RolesHelper.User}")]
    public async Task<ActionResult<Author>> GetAuthorAsync([FromRoute] int id)
    {
        var operationResult = await _authorService.GetAuthorByIdAsync(id);

        if (operationResult.Status == OperationStatus.Success)
        {
            return Ok(operationResult.Result);
        }

        if (operationResult.Status == OperationStatus.NotFound)
        {
            return NotFound(new { message = $"Author with id {id} was not found" });
        }

        return Problem($"Something went wrong - couldn't fetch author with id {id}");
    }

    [HttpPost]
    [Authorize(Roles = RolesHelper.Developer)]
    [RequireCountry(CountryCodeHelper.Greece)]
    public async Task<ActionResult<Author>> CreateAuthorAsync([FromBody] Author author)
    {
        var operationResult = await _authorService.CreateAuthorAsync(author);
        
        if (operationResult.Status == OperationStatus.Success)
        {
            return Ok(operationResult.Result);
        }

        if (operationResult.Status == OperationStatus.Duplicate)
        {
            return Conflict(new { message = "Author already exists" });
        }

        return Problem("Something went wrong - couldn't create author");
    }

    [HttpPatch("{id:int}")]
    [Authorize(Roles = RolesHelper.Developer)]
    public async Task<ActionResult<Author>> UpdateAuthorAsync(
        [FromRoute] int id,
        [FromBody] Author author)
    {
        var operationResult = await _authorService.UpdateAuthorByIdAsync(id, author);

        if (operationResult.Status == OperationStatus.Success)
        {
            return Ok(operationResult.Result);
        }

        if (operationResult.Status == OperationStatus.NotFound)
        {
            return NotFound(new { message = $"Author with id {id} was not found" });
        }

        if (operationResult.Status == OperationStatus.Duplicate)
        {
            return Conflict(new { message = "Author already exists" });
        }

        return Problem($"Something went wrong - couldn't update author with id {id}");
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = RolesHelper.Developer)]
    [RequireCountry(CountryCodeHelper.Greece)]
    public async Task<ActionResult> DeleteAuthorAsync([FromRoute] int id)
    {
        var operationResult = await _authorService.DeleteAuthorByIdAsync(id);

        if (operationResult.Status == OperationStatus.Success)
        {
            return Ok();
        }

        if (operationResult.Status == OperationStatus.NotFound)
        {
            return NotFound(new { message = $"Author with id {id} was not found" });
        }

        return Problem($"Something went wrong - couldn't delete author with id {id}");
    }
}