using System.ComponentModel.DataAnnotations;
using Bookshelf.Dtos;
using Bookshelf.Model;

namespace Bookshelf.Services;

public interface IBookValidationService
{
    /// <summary>
    /// Validates and accepts only the valid books from the bulk request.
    /// </summary>
    /// <param name="booksRequest">The list of books of type BulkBookDtoRequest requested to validate.</param>
    /// <returns>A list of valid books.</returns>
    List<Book> AcceptValidBooks(List<BulkBookDtoRequest> booksRequest);
}

public class BookValidationService : IBookValidationService
{
    /// <inheritdoc/>>
    public List<Book> AcceptValidBooks(List<BulkBookDtoRequest> booksRequest)
    {
        var books = booksRequest
            .Select(request => IsValidBook(request))
            .OfType<Book>()
            .ToList();
        return books;
    }
    
    /// <summary>
    /// Validates if the book request has all required fields and creates a Book object.
    /// </summary>
    /// <param name="request">The book request to validate.</param>
    /// <returns>A valid Book object or null if the request is invalid.</returns>
    private static Book? IsValidBook(BulkBookDtoRequest request)
    {
        try
        {
            var book = new Book(
                request.Title ?? throw new NullReferenceException(),
                request.PublicationDate ?? throw new NullReferenceException(),
                request.Category ?? throw new NullReferenceException(),
                request.NumberOfPages ?? throw new NullReferenceException(),
                request.AuthorId ?? throw new NullReferenceException());
            var isValidBook = Validator.TryValidateObject(
                book,
                new ValidationContext(book),
                new List<ValidationResult>(),
                true);
            return isValidBook 
                ? book
                : null;
        }
        catch (NullReferenceException e)
        {
            Console.WriteLine("Invalid book: " + e);
            return null;
        }
    }
}