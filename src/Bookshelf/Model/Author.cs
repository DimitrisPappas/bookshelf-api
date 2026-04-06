using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Bookshelf.Model;

public class Author
{
    public int Id { get; set; }
    
    [JsonPropertyName("FirstName")]
    [Required(ErrorMessage = "First name is required")]
    public string FirstName { get; set; }
    
    [JsonPropertyName("LastName")]
    [Required(ErrorMessage = "Last name is required")]
    public string LastName { get; set; }

    [JsonPropertyName("Country")]
    [Required(ErrorMessage = "Country is required")]
    public string Country { get; set; }

    [JsonPropertyName("NumberOfBooksPublished")]
    [Required(ErrorMessage = "Number of books published is required")]
    [Range(0, short.MaxValue)]
    public short NumberOfBooksPublished { get; set; }

    public Author()
    {
        
    }

    [JsonConstructor]
    public Author(string firstName, string lastName, string country, short numberOfBooksPublished)
    {
        FirstName = firstName;
        LastName = lastName;
        Country = country;
        NumberOfBooksPublished = numberOfBooksPublished;
    }
    
    public Author(int id, string firstName, string lastName, string country, short numberOfBooksPublished)
    {
        Id = id;
        FirstName = firstName;
        LastName = lastName;
        Country = country;
        NumberOfBooksPublished = numberOfBooksPublished;
    }
}