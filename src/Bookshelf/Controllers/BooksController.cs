using Bookshelf.Dtos;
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
public class BooksController : ControllerBase
{
    private IBookService _bookService;
    
    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    [Authorize(Roles = $"{RolesHelper.Developer}, {RolesHelper.User}")]
    public async Task<ActionResult<List<Book>>> GetBooksAsync()
    {
        var operationResult = await _bookService.GetBooksAsync();
        
        return operationResult.Status == OperationStatus.Success 
            ? Ok(operationResult.Result) 
            : Problem("Something went wrong - couldn't fetch list of books");
    }
    
    [HttpGet("paged")]
    [Authorize(Roles = $"{RolesHelper.Developer}, {RolesHelper.User}")]
    public async Task<ActionResult<List<Book>>> GetBooksByOffsetAsync([FromQuery] int offset)
    {
        var operationResult = await _bookService.GetBooksByOffset(offset);

        return operationResult.Status == OperationStatus.Success
            ? Ok(operationResult.Result)
            : Problem("Something went wrong - couldn't fetch list of books");
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = $"{RolesHelper.Developer}, {RolesHelper.User}")]
    public async Task<ActionResult<Book>> GetBookAsync([FromRoute] int id)
    {
        var operationResult = await _bookService.GetBookByIdAsync(id);
        
        if (operationResult.Status == OperationStatus.Success)
        {
            return Ok(operationResult.Result);
        }

        if (operationResult.Status == OperationStatus.NotFound)
        {
            return NotFound(new { message = $"Book with id {id} was not found" });
        }
        
        return Problem($"Something went wrong - couldn't fetch book with id {id}");
    }
    
    [HttpPost]
    [Authorize(Roles = RolesHelper.Developer)]
    [RequireCountry(CountryCodeHelper.Greece)]
    public async Task<ActionResult<Book>> CreateBookAsync([FromBody] Book book)
    {
        var operationResult = await _bookService.CreateBookAsync(book);
        
        if (operationResult.Status == OperationStatus.Success)
        {
            return Ok(operationResult.Result);
        }

        if (operationResult.Status == OperationStatus.Duplicate)
        {
            return Conflict(new { message = "Book already exists" });
        }

        if (operationResult.Status == OperationStatus.InvalidForeignKey)
        {
            return Problem("Couldn't create book");
        }
        
        return Problem("Something went wrong - couldn't create book");
    }

    [HttpPatch("{id:int}")]
    [Authorize(Roles = RolesHelper.Developer)]
    public async Task<ActionResult<Book>> UpdateBookAsync(
        [FromRoute] int id, 
        [FromBody] Book book)
    {
        var operationResult = await _bookService.UpdateBookByIdAsync(id, book);

        if (operationResult.Status == OperationStatus.Success)
        {
            return Ok(operationResult.Result);
        }

        if (operationResult.Status == OperationStatus.NotFound)
        {
            return NotFound(new { message = $"Book with id {id} was not found" });
        }

        if (operationResult.Status == OperationStatus.Duplicate)
        {
            return Conflict(new { message = "Book already exists" });
        }

        if (operationResult.Status == OperationStatus.InvalidForeignKey)
        {
            Problem("Couldn't create book");
        }

        return Problem("Something went wrong - couldn't update book");
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = RolesHelper.Developer)]
    [RequireCountry(CountryCodeHelper.Greece)]
    public async Task<ActionResult> DeleteBookAsync([FromRoute] int id)
    {
        var operationResult = await _bookService.DeleteBookByIdAsync(id);

        if (operationResult.Status == OperationStatus.Success)
        {
            return Ok();
        }

        if (operationResult.Status == OperationStatus.NotFound)
        {
            return NotFound(new { message = $"Book with id {id} was not found" });
        }

        return Problem($"Something went wrong - couldn't delete book with id {id}");
    }
    
    [HttpPost("search")]
    [Authorize(Roles = $"{RolesHelper.Developer}, {RolesHelper.User}")]
    public async Task<ActionResult<List<SearchBookResponseDto>>> SearchBooksAsync([FromBody] SearchBookRequestDto searchBookRequestDto)
    {
        var operationResult = await _bookService.SearchBooksAsync(searchBookRequestDto);

        return operationResult.Status == OperationStatus.Success 
            ? Ok(operationResult.Result) 
            : Problem("Something went wrong - couldn't search books");
    }
}