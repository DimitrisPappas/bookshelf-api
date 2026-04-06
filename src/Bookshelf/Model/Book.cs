using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Bookshelf.Enums;

namespace Bookshelf.Model;

public class Book
{
    public int Id { get; set; }
    
    [JsonPropertyName("Title")]
    [Required(ErrorMessage = "Title is required")]
    public string Title { get; set; }
    
    [JsonPropertyName("PublicationDate")]
    [Required(ErrorMessage = "Publication date is required")]
    public DateTime PublicationDate { get; set; }

    [JsonPropertyName("Category")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    [Required(ErrorMessage = "Category is required")]
    public BookCategory Category { get; set; }

    [JsonPropertyName("NumberOfPages")]
    [Required(ErrorMessage = "Number of pages is required")]
    [Range(1, int.MaxValue)]
    public int NumberOfPages { get; set; }
    
    [JsonPropertyName("AuthorId")]
    [Required(ErrorMessage = "Author id is required")]
    public int AuthorId { get; set; }

    public Book()
    {
        
    }

    [JsonConstructor]
    public Book(string title, DateTime publicationDate, BookCategory category, int numberOfPages, int authorId)
    {
        Title = title;
        PublicationDate = publicationDate;
        Category = category;
        NumberOfPages = numberOfPages;
        AuthorId = authorId;
    }

    public Book(int id, string title, DateTime publicationDate, BookCategory category, int numberOfPages, int authorId)
    {
        Id = id;
        Title = title;
        PublicationDate = publicationDate;
        Category = category;
        NumberOfPages = numberOfPages;
        AuthorId = authorId;
    }
}