using System.Threading.Tasks.Dataflow;
using Bookshelf.Enums;
using Bookshelf.Model;
using Bookshelf.Repository;

namespace Bookshelf.Services;

public interface IProcessBulkService
{
    /// <summary>
    /// Processes the bulk upsert of one request by dividing the books into batches and upserting them in parallel.
    /// </summary>
    /// <param name="guid">The unique identifier for the bulk upsert operation.</param>
    /// <param name="books">The list of books to be upserted.</param>
    Task ProcessRequestAsync(Guid guid, List<Book> books);
}

public class ProcessBulkService : IProcessBulkService
{
    private readonly IBulkRepository _bulkRepository;
    private readonly IBulkStatusService _bulkStatusService;
    
    public ProcessBulkService(
        IBulkRepository bulkRepository,
        IBulkStatusService bulkStatusService)
    {
        _bulkRepository = bulkRepository;
        _bulkStatusService = bulkStatusService;
    }
    
    /// <inheritdoc/>
    public async Task ProcessRequestAsync(Guid guid, List<Book> books)
    {
        var status = _bulkStatusService.UpdateBulkStatus(guid, BulkStatus.InProgress);
        if (status == BulkStatus.NotFound)
        {
            return;
        }
        
        var batch = new BatchBlock<Book>(10);
        var upsertProcess = new ActionBlock<Book[]>(async batchOfBooks =>
            {
                await _bulkRepository.UpsertBatchOfBooksAsync(batchOfBooks);
            }, 
            new ExecutionDataflowBlockOptions
            {
                MaxDegreeOfParallelism = 4,
                BoundedCapacity = 4
            });
        
        var linkInner = new DataflowLinkOptions {PropagateCompletion = true};
        batch.LinkTo(upsertProcess, linkInner);

        foreach (var book in books)
        {
            await batch.SendAsync(book);
        }
        batch.Complete();
        
        await upsertProcess.Completion;
        _bulkStatusService.UpdateBulkStatus(guid, BulkStatus.Completed);
        await _bulkRepository.UpdateAuthorsAfterBulkUpsertAsync();
    }
}