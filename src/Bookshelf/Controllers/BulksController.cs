using Bookshelf.Dtos;
using Bookshelf.Enums;
using Bookshelf.Services;
using Bookshelf.Utility;
using Bookshelf.Validations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bookshelf.Controllers;

[ApiController]
[Route("[controller]")]
public class BulksController : ControllerBase
{
    private readonly IQueueBulkService _queueBulkService;
    private readonly IBulkStatusService _bulkStatusService;
    private readonly IBookValidationService _bookValidationService;

    public BulksController(
        IQueueBulkService queueBulkService, 
        IBulkStatusService bulkStatusService, 
        IBookValidationService bookValidationService)
    {
        _queueBulkService = queueBulkService;
        _bulkStatusService = bulkStatusService;
        _bookValidationService = bookValidationService;
    }
    
    [HttpPost]
    [Authorize(Roles = RolesHelper.Developer)]
    [RequireCountry(CountryCodeHelper.Greece)]
    public ActionResult<Guid> UpsertBooks([FromBody] List<BulkBookDtoRequest> booksRequest)
    {
        var guid = _bulkStatusService.InitializeBulkStatus();

        if (guid == Guid.Empty)
        {
            return Problem("Something went wrong - couldn't initialize process");
        }
        
        var books = _bookValidationService.AcceptValidBooks(booksRequest);
        _queueBulkService.QueueBulkBooksToBeUpsertedAsync(guid, books);
        return Ok(new { guid = guid });
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = RolesHelper.Developer)]
    [RequireCountry(CountryCodeHelper.Greece)]
    public ActionResult<BulkStatus> GetBulkBookStatus([FromRoute] Guid id)
    {
        var bulkStatus = _bulkStatusService.GetBulkStatus(id);
        
        if (bulkStatus == BulkStatus.NotFound)
        {
            return NotFound(new { message = $"Bulk operation with id {id} not found" });
        }
        
        return Ok(new {status = bulkStatus});
    }
}