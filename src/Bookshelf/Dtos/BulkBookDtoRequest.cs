using Bookshelf.Enums;

namespace Bookshelf.Dtos;

public class BulkBookDtoRequest
{
    public string? Title { get; set; }
    public DateTime? PublicationDate { get; set; }
    public BookCategory?  Category { get; set; }
    public int? NumberOfPages { get; set; }
    public int? AuthorId { get; set; }

    public BulkBookDtoRequest(string? title, DateTime? publicationDate, BookCategory? category, int? numberOfPages, int? authorId)
    {
        Title = title;
        PublicationDate = publicationDate;
        Category = category;
        NumberOfPages = numberOfPages;
        AuthorId = authorId;
    }

    public BulkBookDtoRequest()
    {
    }
}