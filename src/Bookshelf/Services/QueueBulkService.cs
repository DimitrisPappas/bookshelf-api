using System.Threading.Tasks.Dataflow;
using Bookshelf.Model;

namespace Bookshelf.Services;

public interface IQueueBulkService
{
    /// <summary>
    /// Queues a bulk upsert request for processing.
    /// </summary>
    /// <param name="guid">The unique identifier for the bulk upsert operation.</param>
    /// <param name="books">The list of books to be upserted.</param>
    /// <returns></returns>
    Task QueueBulkBooksToBeUpsertedAsync(Guid guid, List<Book> books);
}

public class QueueBulkService : IQueueBulkService
{
    private readonly IProcessBulkService _processBulkService;
    private readonly BufferBlock<(Guid, List<Book>)> _buffer;
    private ActionBlock<(Guid, List<Book>)> _upsertRequest;

    /// <summary>
    /// Constructor for BulkService. Gatekeep the bulk upsert requests to ensure only one is processed at a time.
    /// </summary>
    /// <param name="processBulkService"></param>
    public QueueBulkService(IProcessBulkService processBulkService)
    {
        _processBulkService = processBulkService;

        _buffer = new BufferBlock<(Guid guid, List<Book> books)>();
        _upsertRequest = new ActionBlock<(Guid guid, List<Book> books)>(async request =>
            {
                await _processBulkService.ProcessRequestAsync(request.guid, request.books);
            },
            new ExecutionDataflowBlockOptions
            {
                MaxDegreeOfParallelism = 1,
                BoundedCapacity = 1
            });

        var linkOptions = new DataflowLinkOptions { PropagateCompletion = true };
        _buffer.LinkTo(_upsertRequest, linkOptions);
    }
    
    /// <inheritdoc/>
    public async Task QueueBulkBooksToBeUpsertedAsync(Guid guid, List<Book> books)
    {
        await _buffer.SendAsync<(Guid, List<Book>)>((guid, books));
    }
}