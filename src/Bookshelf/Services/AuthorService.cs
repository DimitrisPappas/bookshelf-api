using Bookshelf.Enums;
using Bookshelf.Model;
using Bookshelf.Repository;
using Bookshelf.Utility;
using Bookshelf.Wrapper;

namespace Bookshelf.Services;

public interface IAuthorService
{
    /// <summary>
    /// Retrieves a list of all authors from the repository.
    /// </summary>
    /// <returns>A wrapper containing the operation status and the list of authors.</returns>
    Task<OperationResult<List<Author>?>> GetAuthorsAsync();

    /// <summary>
    /// Retrieves an author by their ID from the repository.
    /// </summary>
    /// <param name="id">The ID of the author to retrieve.</param>
    /// <returns>A wrapper containing the operation status and the author.</returns>
    Task<OperationResult<Author?>> GetAuthorByIdAsync(int id);

    /// <summary>
    /// Creates a new author in the repository.
    /// </summary>
    /// <param name="author">The author to create.</param>
    /// <returns>A wrapper containing the operation status and the created author.</returns>
    Task<OperationResult<Author?>> CreateAuthorAsync(Author author);

    /// <summary>
    /// Updates an existing author by their ID in the repository.
    /// </summary>
    /// <param name="id">The ID of the author to update.</param>
    /// <param name="author">The updated author information.</param>
    /// <returns>A wrapper containing the operation status and the updated author.</returns>
    Task<OperationResult<Author?>> UpdateAuthorByIdAsync(int id, Author author);

    /// <summary>
    /// Deletes an author by their ID in the repository.
    /// </summary>
    /// <param name="id">The ID of the author to delete.</param>
    /// <returns>A wrapper containing the operation status and a boolean indicating success.</returns>
    Task<OperationResult<bool>> DeleteAuthorByIdAsync(int id);
}

public class AuthorService : IAuthorService
{
    private readonly IAuthorRepository _authorRepository;
    private readonly ICacheService _cacheService;

    public AuthorService(
        IAuthorRepository authorRepository,
        ICacheService cacheService)
    {
        _authorRepository = authorRepository;
        _cacheService = cacheService;
    }

    /// <inheritdoc/>>
    public async Task<OperationResult<List<Author>?>> GetAuthorsAsync()
    {
        var operationResult = new OperationResult<List<Author>?>();
        var cachedAuthors = _cacheService.GetCachedAuthors();
        if (cachedAuthors != null)
        {
            operationResult.Status = OperationStatus.Success;
            operationResult.Result = cachedAuthors;
        }
        else
        {
            operationResult = await _authorRepository.GetAuthorsAsync();
            if (operationResult.Result != null)
            {
                _cacheService.SetCachedValue(
                    CacheKeyHelper.AuthorsKey, 
                    operationResult.Result, 
                    20);
            }
        }
        return operationResult;
    }
    
    /// <inheritdoc/>>
    public async Task<OperationResult<Author?>> GetAuthorByIdAsync(int id)
    {
        var operationResult = await _authorRepository.GetAuthorByIdAsync(id);
        return operationResult;
    }

    /// <inheritdoc/>>
    public async Task<OperationResult<Author?>> CreateAuthorAsync(Author author)
    {
        var operationResult = await _authorRepository.CreateAuthorAsync(author);
        return operationResult;
    }

    /// <inheritdoc/>>
    public async Task<OperationResult<Author?>> UpdateAuthorByIdAsync(int id, Author author)
    {
        var operationResult = await _authorRepository.UpdateAuthorAsync(id, author);
        return operationResult;
    }

    /// <inheritdoc/>>
    public async Task<OperationResult<bool>> DeleteAuthorByIdAsync(int id)
    {
       var operationResult = await _authorRepository.DeleteAuthorAsync(id);
       return operationResult;
    }
}