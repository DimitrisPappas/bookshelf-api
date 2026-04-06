using Bookshelf.Enums;
using Bookshelf.Model;
using Bookshelf.Repository;
using Bookshelf.Services;
using Bookshelf.Wrapper;
using Moq;

namespace Bookshelf.UnitTests;

[TestFixture]
public class BookServiceTests
{
    private Mock<IBookRepository> _bookRepositoryMock;
    private Mock<IAuthorRepository> _authorRepositoryMock;
    private Mock<ICacheService> _cacheServiceMock;
    private IBookService _sut;

    [SetUp]
    public void Setup()
    {
        _bookRepositoryMock = new Mock<IBookRepository>();
        _authorRepositoryMock = new Mock<IAuthorRepository>();
        _cacheServiceMock = new Mock<ICacheService>();
        _sut = new BookService(
            _bookRepositoryMock.Object, 
            _authorRepositoryMock.Object, 
            _cacheServiceMock.Object);
    }

    [Test]
    public async Task GetBooksAsync_ListOfBooksIsCached_CallCache_ReturnsListOfBooks()
    {
        // Arrange
        var cached = new List<Book>
        {
            new Book(
                1,
                "Title 1",
                DateTime.Now.AddYears(-10),
                BookCategory.Fantasy,
                12345,
                1),
            new Book(
                2,
                "Title 2",
                DateTime.Now.AddMonths(-1),
                BookCategory.Scifi,
                999,
                1),
            new Book(
                3,
                "Title 3",
                DateTime.Now.AddMinutes(-1),
                BookCategory.Cooking,
                120,
                2)
        };
        
        _cacheServiceMock
            .Setup(c => c.GetCachedBooks())
            .Returns(cached);
        
        // Act 
        var operationResult = await _sut.GetBooksAsync();
        
        // Assert
        Assert.That(operationResult.Status, Is.EqualTo(OperationStatus.Success));
        Assert.That(operationResult.Result, Is.Not.Null);
        Assert.That(operationResult.Result, Is.EqualTo(cached));
        Assert.That(operationResult.Result.Count, Is.EqualTo(cached.Count));
        
        // Verify 
        _cacheServiceMock.Verify(c => c.GetCachedBooks(), Times.Once);
        _bookRepositoryMock.Verify(r => r.GetBooksAsync(), Times.Never);
    }
    
    [Test]
    public async Task GetBooksAsync_ListOfBooksIsNotCached_CallRepository_ReturnsListOfBooks()
    {
        // Arrange
        List<Book>?  cached = null;
        var repositoryStatus = OperationStatus.Success;
        var repositoryResult = new List<Book>
        {
            new Book(
                1,
                "Title 1",
                DateTime.Now.AddYears(-10),
                BookCategory.Fantasy,
                12345,
                1),
            new Book(
                2,
                "Title 2",
                DateTime.Now.AddMonths(-1),
                BookCategory.Scifi,
                999,
                1),
            new Book(
                3,
                "Title 3",
                DateTime.Now.AddMinutes(-1),
                BookCategory.Cooking,
                120,
                2)
        };
        var repository = new OperationResult<List<Book>?>(repositoryStatus, repositoryResult);
        
        _cacheServiceMock
            .Setup(c => c.GetCachedBooks())
            .Returns(cached);
        
        _bookRepositoryMock
            .Setup(r => r.GetBooksAsync())
            .ReturnsAsync(repository);

        _cacheServiceMock
            .Setup(c => c.SetCachedValue(It.IsAny<string>(), It.IsAny<List<Book>?>(), It.IsAny<long>()));
        
        // Act 
        var operationResult = await _sut.GetBooksAsync();
        
        // Assert
        Assert.That(operationResult.Status, Is.EqualTo(repositoryStatus));
        Assert.That(operationResult.Result, Is.Not.Null);
        Assert.That(operationResult.Result, Is.EqualTo(repositoryResult));
        Assert.That(operationResult.Result.Count, Is.EqualTo(repositoryResult.Count));
        
        // Verify 
        _cacheServiceMock.Verify(c => c.GetCachedBooks(), Times.Once);
        _bookRepositoryMock.Verify(r => r.GetBooksAsync(), Times.Once);
        _cacheServiceMock.Verify(c => c.SetCachedValue(It.IsAny<string>(), It.IsAny<List<Book>?>(), It.IsAny<long>()),  Times.Once);
    }
    
    [Test]
    public async Task GetBooksAsync_ListOfBooksIsNotCached_CallRepository_ReturnsEmptyList()
    {
        // Arrange
        List<Book>?  cached = null;
        var repositoryStatus = OperationStatus.Success;
        var repositoryResult = new List<Book>();
        var repository = new OperationResult<List<Book>?>(repositoryStatus, repositoryResult);
        
        _cacheServiceMock
            .Setup(c => c.GetCachedBooks())
            .Returns(cached);
        
        _bookRepositoryMock
            .Setup(r => r.GetBooksAsync())
            .ReturnsAsync(repository);

        _cacheServiceMock
            .Setup(c => c.SetCachedValue(It.IsAny<string>(), It.IsAny<List<Book>?>(), It.IsAny<long>()));
        
        // Act 
        var operationResult = await _sut.GetBooksAsync();
        
        // Assert
        Assert.That(operationResult.Status, Is.EqualTo(repositoryStatus));
        Assert.That(operationResult.Result, Is.Not.Null);
        Assert.That(operationResult.Result, Is.Empty);
        Assert.That(operationResult.Result, Is.EqualTo(repositoryResult));
        Assert.That(operationResult.Result.Count, Is.EqualTo(repositoryResult.Count));
        
        // Verify 
        _cacheServiceMock.Verify(c => c.GetCachedBooks(), Times.Once);
        _bookRepositoryMock.Verify(r => r.GetBooksAsync(), Times.Once);
        _cacheServiceMock.Verify(c => c.SetCachedValue(It.IsAny<string>(), It.IsAny<List<Book>?>(), It.IsAny<long>()),  Times.Once);
    }
    
    [Test]
    public async Task GetBooksAsync_ListOfBooksIsNotCached_CallRepository_ReturnsNull()
    {
        // Arrange
        List<Book>? cached = null;
        var repositoryStatus =  OperationStatus.Failure;
        List<Book>? repositoryResult = null;
        var repository = new OperationResult<List<Book>?>(repositoryStatus, repositoryResult);
        
        _cacheServiceMock
            .Setup(c => c.GetCachedBooks())
            .Returns(cached);
        
        _bookRepositoryMock
            .Setup(r => r.GetBooksAsync())
            .ReturnsAsync(repository);

        _cacheServiceMock
            .Setup(c => c.SetCachedValue(It.IsAny<string>(), It.IsAny<List<Book>?>(), It.IsAny<long>()));
        
        // Act 
        var operationResult = await _sut.GetBooksAsync();
        
        // Assert
        Assert.That(operationResult.Status, Is.EqualTo(repositoryStatus));
        Assert.That(operationResult.Result, Is.Null);
        Assert.That(operationResult.Result, Is.EqualTo(repositoryResult));
        Assert.That(operationResult.Result, Is.EqualTo(null));
        
        // Verify
        _cacheServiceMock.Verify(c => c.GetCachedBooks(), Times.Once);
        _bookRepositoryMock.Verify(r => r.GetBooksAsync(), Times.Once);
        _cacheServiceMock.Verify(c => c.SetCachedValue(It.IsAny<string>(), It.IsAny<List<Book>?>(), It.IsAny<long>()), Times.Never);
    }
}
