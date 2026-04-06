using Bookshelf.Dtos;
using Bookshelf.Enums;
using Bookshelf.Model;
using Bookshelf.Repository;
using Bookshelf.Utility;
using Bookshelf.Wrapper;

namespace Bookshelf.Services;

public interface IBookService
{
    /// <summary>
    /// Retrieves a list of all books from the repository.
    /// </summary>
    /// <returns>A wrapper containing the operation status and a list of books.</returns>
    Task<OperationResult<List<Book>?>> GetBooksAsync();

    /// <summary>
    /// Retrieves a list of books from the repository based on the specified offset.
    /// </summary>
    /// <param name="offset">The offset to start retrieving books from.</param>
    /// <returns>A wrapper containing the operation status and a list of books.</returns>
    Task<OperationResult<List<Book>?>> GetBooksByOffset(int offset);

    /// <summary>
    /// Retrieves a book by its ID from the repository.
    /// </summary>
    /// <param name="id">The ID of the book to retrieve.</param>
    /// <returns>A wrapper containing the operation status and the book.</returns>
    Task<OperationResult<Book?>> GetBookByIdAsync(int id);

    /// <summary>
    /// Creates a new book in the repository.
    /// </summary>
    /// <param name="book">The book to create.</param>
    /// <returns>A wrapper containing the operation status and the created book.</returns>
    Task<OperationResult<Book?>> CreateBookAsync(Book book);

    /// <summary>
    /// Updates an existing book by its ID in the repository.
    /// </summary>
    /// <param name="id">The ID of the book to update.</param>
    /// <param name="book">The updated book information.</param>
    /// <returns>A wrapper containing the operation status and the updated book.</returns>
    Task<OperationResult<Book?>> UpdateBookByIdAsync(int id, Book book);

    /// <summary>
    /// Deletes a book by its ID in the repository.
    /// </summary>
    /// <param name="id">The ID of the book to delete.</param>
    /// <returns>A wrapper containing the operation status and the deleted book.</returns>
    Task<OperationResult<Book?>> DeleteBookByIdAsync(int id);

    /// <summary>
    /// Searches for books based on various search criteria from the repository.
    /// </summary>
    /// <param name="searchBookRequestDto">The search criteria for books.</param>
    /// <returns>A wrapper containing the operation status and a list of matching books.</returns>
    Task<OperationResult<List<SearchBookResponseDto>?>> SearchBooksAsync(SearchBookRequestDto searchBookRequestDto);
}

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;
    private readonly IAuthorRepository _authorRepository;
    private readonly ICacheService _cacheService;

    public BookService(
        IBookRepository bookRepository,
        IAuthorRepository authorRepository,
        ICacheService cacheService)
    {
        _bookRepository = bookRepository;
        _authorRepository = authorRepository;
        _cacheService = cacheService;
    }

    /// <inheritdoc/>
    public async Task<OperationResult<List<Book>?>> GetBooksAsync()
    {
        var operationResult = new OperationResult<List<Book>?>();
        var cachedBooks = _cacheService.GetCachedBooks();
        if (cachedBooks != null)
        {
            operationResult.Status = OperationStatus.Success;
            operationResult.Result = cachedBooks;
        }
        else
        {
            operationResult = await _bookRepository.GetBooksAsync();
            if (operationResult.Result != null)
            {
                _cacheService.SetCachedValue(
                    CacheKeyHelper.BooksKey,
                    operationResult.Result,
                    10);
            }
        }
        return operationResult;
    }

    /// <inheritdoc/>
    public async Task<OperationResult<List<Book>?>> GetBooksByOffset(int offset)
    {
        var operationResult = await _bookRepository.GetBooksByOffsetAsync(offset);
        return operationResult;
    }

    /// <inheritdoc/>
    public async Task<OperationResult<Book?>> GetBookByIdAsync(int id)
    {
        var operationResult = await _bookRepository.GetBookByIdAsync(id);
        return operationResult;
    }

    /// <inheritdoc/>
    public async Task<OperationResult<Book?>> CreateBookAsync(Book book)
    {
        var operationResult = await _bookRepository.CreateBookAsync(book);
        await _authorRepository.UpdateAuthorAfterBookModification(book.AuthorId);
        return operationResult;
    }

    /// <inheritdoc/>
    public async Task<OperationResult<Book?>> UpdateBookByIdAsync(int id, Book book)
    {
        var oldBook = await _bookRepository.GetBookByIdAsync(id);
        var operationResult = await _bookRepository.UpdateBookAsync(id, book);
        if (oldBook.Result != null)
        {
            await _authorRepository.UpdateAuthorAfterBookModification(oldBook.Result.AuthorId);
            await _authorRepository.UpdateAuthorAfterBookModification(book.AuthorId);
        }
        return operationResult;
    }

    /// <inheritdoc/>
    public async Task<OperationResult<Book?>> DeleteBookByIdAsync(int id)
    {
        var operationResult = await _bookRepository.DeleteBookAsync(id);
        if (operationResult.Result != null)
        {
            await _authorRepository.UpdateAuthorAfterBookModification(operationResult.Result.AuthorId);
        }
        return operationResult;
    }

    /// <inheritdoc/>
    public async Task<OperationResult<List<SearchBookResponseDto>?>> SearchBooksAsync(
        SearchBookRequestDto searchBookRequestDto)
    {
        var operationResult = await _bookRepository.SearchBooksAsync(searchBookRequestDto);
        return operationResult;
    }
}