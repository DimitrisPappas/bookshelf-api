using Bookshelf.Dtos;
using Bookshelf.Enums;
using Bookshelf.Services;

namespace Bookshelf.UnitTests;

[TestFixture]
public class BookValidationServiceTests
{
    private IBookValidationService _sut;

    [SetUp]
    public void Setup()
    {
        _sut = new BookValidationService();
    }

    [Test]
    public void AcceptValidBooks_AllValidRequest_ReturnsAllBooks()
    {
        // Arrange
        var requests = new List<BulkBookDtoRequest>
        {
            new BulkBookDtoRequest(
                "Title 1",
                new DateTime(2020, 1, 1),
                BookCategory.Mystery,
                1000,
                1
            ),
            new BulkBookDtoRequest(
                "Title 2",
                new DateTime(2021, 5, 10),
                BookCategory.Science,
                150,
                2
            )
        };

        // Act
        var result = _sut.AcceptValidBooks(requests);

        // Assert
        Assert.That(result, Is.Not.Null, "Result should not be null.");
        Assert.That(result, Is.Not.Empty, "Result should not be empty.");
        Assert.That(result.Count, Is.EqualTo(requests.Count), "Should return both valid books.");
        Assert.That(result.All(b => !string.IsNullOrEmpty(b.Title)), Is.True, "Returned books should have titles.");
        Assert.That(result.All(b => b.AuthorId > 0), Is.True, "Returned books should have authors.");
    }
    
    [Test]
    public void AcceptValidBooks_SomeValidRequest_ReturnsValidBooksOnly()
    {
        // Arrange
        var requests = new List<BulkBookDtoRequest>
        {
            new BulkBookDtoRequest(
                "Title 1",
                new DateTime(2020, 1, 1),
                BookCategory.Mystery,
                1000,
                1
            ),
            new BulkBookDtoRequest(
                "",
                new DateTime(2021, 5, 10),
                BookCategory.Science,
                150,
                2
            ),
            new BulkBookDtoRequest(
                "Title 3",
                new DateTime(2021, 5, 10),
                BookCategory.Science,
                150,
                null
            )
        };

        // Act
        var result = _sut.AcceptValidBooks(requests);

        // Assert
        Assert.That(result, Is.Not.Null, "Result should not be null.");
        Assert.That(result, Is.Not.Empty, "Result should not be empty.");
        Assert.That(result.Count, Is.EqualTo(1), "Should return only one valid book.");
    }

    [Test]
    public void AcceptValidBooks_InvalidRequest_ReturnsEmptyList()
    {
        // Arrange
        var requests = new List<BulkBookDtoRequest>
        {
            new BulkBookDtoRequest(
                "",
                new DateTime(2020, 1, 1),
                BookCategory.Mystery,
                1000,
                1
            ),
            new BulkBookDtoRequest(
                "Null Category",
                new DateTime(2021, 5, 10),
                null,
                150,
                2
            ),
            new BulkBookDtoRequest(
                "Negative number of pages",
                new DateTime(2021, 5, 10),
                BookCategory.Science,
                -100,
                10
            ),
            new BulkBookDtoRequest(
                "Null author id",
                new DateTime(2021, 5, 10),
                BookCategory.Cooking,
                111,
                null
            )
        };

        // Act
        var result = _sut.AcceptValidBooks(requests);

        // Assert
        Assert.That(result, Is.Not.Null, "Result should not be null.");
        Assert.That(result, Is.Empty, "Result should be empty.");
    }

    [Test]
    public void AcceptValidBooks_EmptyRequest_ReturnsEmptyList()
    {
        // Arrange
        var requests = new List<BulkBookDtoRequest>();
        
        // Act
        var result = _sut.AcceptValidBooks(requests);
        
        // Assert
        Assert.That(result, Is.Not.Null, "Result should not be null.");
        Assert.That(result, Is.Empty, "Result should be empty.");
    }
}