using System.Text.Json;
using Bookshelf.Dtos;
using Bookshelf.Enums;

namespace Bookshelf.Utility;

public class GenerateRequests
{
    /// <summary>
    /// Generates and stores a fixed list of BulkBookDtoRequest into a file
    /// </summary>
    public static void GenerateJsonListOfBooks(int booksCount)
    {
        const string filepath = "jsonBooks.json";
        var books = new List<BulkBookDtoRequest>();
        for (var i = 1; i<=booksCount; i++)
        {
            var book = new BulkBookDtoRequest(
                title: "Title #" + i,
                publicationDate: Convert.ToDateTime("2000-01-01"),
                category: BookCategory.Fantasy,
                numberOfPages: i,
                authorId:i%2 + 1);
            books.Add(book);
        }
        var json = JsonSerializer.Serialize(
            books, 
            new JsonSerializerOptions
            {
                WriteIndented = true
            });
        File.WriteAllText(filepath, json);
    }
    
    public static void GenerateJsonListOfBooks2(int booksCount)
    {
        const string filepath = "jsonBooks2.json";
        var books = new List<BulkBookDtoRequest>();
        for (var i = 1; i<=booksCount; i++)
        {
            var book = new BulkBookDtoRequest(
                title: "Title @" + i,
                publicationDate: Convert.ToDateTime("2000-01-01"),
                category: BookCategory.Fantasy,
                numberOfPages: i,
                authorId:i%2 + 1);
            books.Add(book);
        }
        var json = JsonSerializer.Serialize(
            books, 
            new JsonSerializerOptions
            {
                WriteIndented = true
            });
        File.WriteAllText(filepath, json);
    }
}