using System.Text.Json.Serialization;
using Bookshelf.Enums;
using Bookshelf.Validations;

namespace Bookshelf.Dtos;

[MinLessThanMaxPagesValidation]
public class SearchBookRequestDto
{
    [JsonPropertyName("Title")]
    public string? Title { get; set; } = "";
    
    [JsonPropertyName("Category")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public BookCategory? Category { get; set; }
    
    [JsonPropertyName("Author")]
    public string? Author { get; set; } = "";
    
    [JsonPropertyName("MinNumberOfPages")]
    public int? MinNumberOfPages { get; set; } = null; 
    
    [JsonPropertyName("MaxNumberOfPages")]
    public int? MaxNumberOfPages { get; set; } = null;
    
    [JsonPropertyName("PublicationYear")]
    public short? PublicationYear { get; set; } = null;

    public SearchBookRequestDto()
    {
        
    }

    public SearchBookRequestDto(string? title, BookCategory? category, string? author, int? minNumberOfPages, int? maxNumberOfPages, short? publicationYear)
    {
        Title = title;
        Category = category;
        Author = author;
        MinNumberOfPages = minNumberOfPages;
        MaxNumberOfPages = maxNumberOfPages;
        PublicationYear = publicationYear;
    }
}