using Bookshelf.Enums;

namespace Bookshelf.Dtos;

public class SearchBookResponseDto
{
    public string? Title { get; set; }
    public DateTime? PublicationDate { get; set; }
    public BookCategory? Category { get; set; }
    public int? NumberOfPages { get; set; }
    public string? AuthorFirstName { get; set; }
    public string? AuthorLastName { get; set; }

    public SearchBookResponseDto()
    {
        
    }

    public SearchBookResponseDto(string? title, DateTime? publicationDate, BookCategory? category, int? numberOfPages, string? authorFirstName, string? authorLastName)
    {
        Title = title;
        PublicationDate = publicationDate;
        Category = category;
        NumberOfPages = numberOfPages;
        AuthorFirstName = authorFirstName;
        AuthorLastName = authorLastName;
    }
}