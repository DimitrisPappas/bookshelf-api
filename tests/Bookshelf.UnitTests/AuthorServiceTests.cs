using Bookshelf.Enums;
using Bookshelf.Model;
using Bookshelf.Repository;
using Bookshelf.Services;
using Bookshelf.Wrapper;
using Moq;

namespace Bookshelf.UnitTests;

[TestFixture]
public class AuthorServiceTests
{
    private Mock<IAuthorRepository> _authorRepositoryMock;
    private Mock<ICacheService> _cacheServiceMock;
    private IAuthorService _sut;
    
    [SetUp]
    public void Setup()
    {
        _authorRepositoryMock = new Mock<IAuthorRepository>();
        _cacheServiceMock = new Mock<ICacheService>();
        _sut = new AuthorService(_authorRepositoryMock.Object, _cacheServiceMock.Object);
    }

    #region GetAuthorsAsync

    [Test]
    public async Task GetAuthorsAsync_ListOfAuthorsIsCached_CallCache_ReturnsListOfAuthors()
    {
        // Arrange
        var cached = new List<Author>
        {
            new Author(
                1,
                "First Name 1",
                "Last Name 1",
                "Country 1",
                100
                ),
            new Author(
                2,
                "First Name 2",
                "Last Name 2",
                "Country 2",
                200
            )
        };
        
        _cacheServiceMock
            .Setup(c => c.GetCachedAuthors())
            .Returns(cached);

        // Act
        var operationResult = await _sut.GetAuthorsAsync();

        // Assert
        Assert.That(operationResult.Status, Is.EqualTo(OperationStatus.Success));
        Assert.That(operationResult.Result,  Is.Not.Null);
        Assert.That(operationResult.Result, Is.EqualTo(cached));
        Assert.That(operationResult.Result.Count, Is.EqualTo(cached.Count));
        
        // Verify
        _cacheServiceMock.Verify(c => c.GetCachedAuthors(),  Times.Once);
        _authorRepositoryMock.Verify(c => c.GetAuthorsAsync(), Times.Never);
    }

    [Test]
    public async Task GetAuthorsAsync_ListOfAuthorsIsNotCached_CallRepository_ReturnsListOfAuthors()
    {
        // Arrange
        List<Author>? cached = null;
        var repositoryStatus = OperationStatus.Success;
        var repositoryResult = new List<Author>{
            new Author(
                1,
                "First Name 1",
                "Last Name 1",
                "Country 1",
                100
            ),
            new Author(
                2,
                "First Name 2",
                "Last Name 2",
                "Country 2",
                200
            )
        };
        var repository = new OperationResult<List<Author>?>(repositoryStatus, repositoryResult);
        
        _cacheServiceMock
            .Setup(c => c.GetCachedAuthors())
            .Returns(cached);
        
        _authorRepositoryMock
            .Setup(r => r.GetAuthorsAsync())
            .ReturnsAsync(repository);

        _cacheServiceMock
            .Setup(c => c.SetCachedValue(It.IsAny<string>(), It.IsAny<List<Author>?>(), It.IsAny<long>()));
        
        // Act 
        var operationResult = await _sut.GetAuthorsAsync();
        
        // Assert
        Assert.That(operationResult.Status, Is.EqualTo(repository.Status));
        Assert.That(operationResult.Result,  Is.Not.Null);
        Assert.That(operationResult.Result, Is.EqualTo(repositoryResult));
        Assert.That(operationResult.Result.Count, Is.EqualTo(repositoryResult.Count));
        
        // Verify
        _cacheServiceMock.Verify(c => c.GetCachedAuthors(), Times.Once);
        _authorRepositoryMock.Verify(r => r.GetAuthorsAsync(), Times.Once);
        _cacheServiceMock.Verify(c => c.SetCachedValue(It.IsAny<string>(), It.IsAny<List<Author>?>(), It.IsAny<long>()),  Times.Once);
    }

    [Test]
    public async Task GetAuthorsAsync_ListOfAuthorsIsNotCached_CallRepository_ReturnsEmptyList()
    {
        // Arrange
        List<Author>? cached = null;
        var repositoryStatus = OperationStatus.Success;
        var repositoryResult = new List<Author>();
        var repository = new OperationResult<List<Author>?>(repositoryStatus, repositoryResult);
        
        _cacheServiceMock
            .Setup(c => c.GetCachedAuthors())
            .Returns(cached);
        
        _authorRepositoryMock
            .Setup(r => r.GetAuthorsAsync())
            .ReturnsAsync(repository);

        _cacheServiceMock
            .Setup(c => c.SetCachedValue(It.IsAny<string>(), It.IsAny<List<Author>?>(), It.IsAny<long>()));
        
        // Act 
        var operationResult = await _sut.GetAuthorsAsync();
        
        // Assert
        Assert.That(operationResult.Status, Is.EqualTo(repositoryStatus));
        Assert.That(operationResult.Result,  Is.Not.Null);
        Assert.That(operationResult.Result, Is.Empty);
        Assert.That(operationResult.Result, Is.EqualTo(repositoryResult));
        Assert.That(operationResult.Result.Count, Is.EqualTo(repositoryResult.Count));
        
        // Verify
        _cacheServiceMock.Verify(c => c.GetCachedAuthors(), Times.Once);
        _authorRepositoryMock.Verify(r => r.GetAuthorsAsync(), Times.Once);
        _cacheServiceMock.Verify(c => c.SetCachedValue(It.IsAny<string>(), It.IsAny<List<Author>?>(), It.IsAny<long>()),  Times.Once);
    }

    [Test]
    public async Task GetAuthorsAsync_ListOfAuthorsIsNotCached_CallRepository_ReturnsNull()
    {
        // Arrange
        List<Author>? cached = null;
        var repositoryStatus =  OperationStatus.Failure;
        List<Author>? repositoryResult = null;
        var repository = new OperationResult<List<Author>?>(repositoryStatus, repositoryResult);
        
        _cacheServiceMock
            .Setup(c => c.GetCachedAuthors())
            .Returns(cached);
        
        _authorRepositoryMock
            .Setup(r => r.GetAuthorsAsync())
            .ReturnsAsync(repository);

        _cacheServiceMock
            .Setup(c => c.SetCachedValue(It.IsAny<string>(), It.IsAny<List<Author>?>(), It.IsAny<long>()));
        
        // Act 
        var operationResult = await _sut.GetAuthorsAsync();
        
        // Assert
        Assert.That(operationResult.Status, Is.EqualTo(repositoryStatus));
        Assert.That(operationResult.Result,  Is.Null);
        Assert.That(operationResult.Result, Is.EqualTo(repositoryResult));
        Assert.That(operationResult.Result, Is.EqualTo(null));
        
        // Verify
        _cacheServiceMock.Verify(c => c.GetCachedAuthors(), Times.Once);
        _authorRepositoryMock.Verify(r => r.GetAuthorsAsync(), Times.Once);
        _cacheServiceMock.Verify(c => c.SetCachedValue(It.IsAny<string>(), It.IsAny<List<Author>?>(), It.IsAny<long>()),  Times.Never);
    }

    #endregion

    #region GetAuthorByIdAsync
    
    [Test]
    public async Task GetAuthorByIdAsync_RepositoryReturnsSuccess_ReturnsAuthorAndSuccess()
    {
        // Arrange
        var authorId = 1;
        var expectedAuthor = new Author(
            1,
            "First Name 1",
            "Last Name 1",
            "Country 1",
            100);
        var repository = new OperationResult<Author?>(OperationStatus.Success, expectedAuthor);
        
        _authorRepositoryMock
            .Setup(r => r.GetAuthorByIdAsync(authorId))
            .ReturnsAsync(repository);

        // Act
        var operationResult = await _sut.GetAuthorByIdAsync(authorId);

        // Assert
        Assert.That(operationResult.Status, Is.EqualTo(OperationStatus.Success));
        Assert.That(operationResult.Result, Is.Not.Null);
        Assert.That(operationResult.Result.Id, Is.EqualTo(authorId));
        Assert.That(operationResult.Result.FirstName, Is.EqualTo(expectedAuthor.FirstName));
        Assert.That(operationResult.Result.LastName, Is.EqualTo(expectedAuthor.LastName));
        Assert.That(operationResult.Result.Country, Is.EqualTo(expectedAuthor.Country));
        Assert.That(operationResult.Result.NumberOfBooksPublished, Is.EqualTo(expectedAuthor.NumberOfBooksPublished));
        Assert.That(operationResult.Result, Is.EqualTo(expectedAuthor));
        
        // Verify 
        _authorRepositoryMock.Verify(r => r.GetAuthorByIdAsync(authorId), Times.Once);
    }
    
    [TestCase(OperationStatus.NotFound)]
    [TestCase(OperationStatus.Failure)]
    public async Task GetAuthorByIdAsync_RepositoryReturnsNotFoundOrFailure_ReturnsNullAndNotFoundOrFailure(OperationStatus operationStatus)
    {
        // Arrange
        var authorId = 2;
        var expectedAuthor = new Author(
            1,
            "First Name 1",
            "Last Name 1",
            "Country 1",
            100);
        var repository = new OperationResult<Author?>(operationStatus, null);
        
        _authorRepositoryMock
            .Setup(r => r.GetAuthorByIdAsync(authorId))
            .ReturnsAsync(repository);

        // Act
        var operationResult = await _sut.GetAuthorByIdAsync(authorId);

        // Assert
        Assert.That(operationResult.Status, Is.EqualTo(operationStatus));
        Assert.That(operationResult.Result, Is.Null);
        
        // Verify 
        _authorRepositoryMock.Verify(r => r.GetAuthorByIdAsync(authorId), Times.Once);
    }

    #endregion

    #region CreateAuthorAsync

    [Test]
    public async Task CreateAuthorAsync_RepositoryReturnsSuccess_ReturnsAuthorAndSuccess()
    {
        // Arrange
        var authorToBeCreated = new Author(
            1,
            "First Name 1",
            "Last Name 1",
            "Country 1",
            100);
        var repository = new OperationResult<Author?>(OperationStatus.Success, authorToBeCreated);

        _authorRepositoryMock
            .Setup(r => r.CreateAuthorAsync(authorToBeCreated))
            .ReturnsAsync(repository);

        // Act
        var operationResult = await _sut.CreateAuthorAsync(authorToBeCreated);

        // Assert
        Assert.That(operationResult.Status, Is.EqualTo(OperationStatus.Success));
        Assert.That(operationResult.Result, Is.Not.Null);
        Assert.That(operationResult.Result.Id, Is.EqualTo(authorToBeCreated.Id));
        Assert.That(operationResult.Result.FirstName, Is.EqualTo(authorToBeCreated.FirstName));
        Assert.That(operationResult.Result.LastName, Is.EqualTo(authorToBeCreated.LastName));
        Assert.That(operationResult.Result.Country, Is.EqualTo(authorToBeCreated.Country));
        Assert.That(operationResult.Result.NumberOfBooksPublished, Is.EqualTo(authorToBeCreated.NumberOfBooksPublished));
        Assert.That(operationResult.Result, Is.EqualTo(authorToBeCreated));

        // Verify
        _authorRepositoryMock.Verify(r => r.CreateAuthorAsync(authorToBeCreated), Times.Once);
    }

    [TestCase(OperationStatus.Duplicate)]
    [TestCase(OperationStatus.Failure)]
    public async Task CreateAuthorAsync_RepositoryReturnsDuplicateOrFailure_ReturnsNullAndDuplicateOrFailure(OperationStatus operationStatus)
    {
        // Arrange
        var authorToBeCreated = new Author(
            1,
            "First Name 1",
            "Last Name 1",
            "Country 1",
            100);
        var repository = new OperationResult<Author?>(operationStatus, null);

        _authorRepositoryMock
            .Setup(r => r.CreateAuthorAsync(authorToBeCreated))
            .ReturnsAsync(repository);

        // Act
        var operationResult = await _sut.CreateAuthorAsync(authorToBeCreated);

        // Assert
        Assert.That(operationResult.Status, Is.EqualTo(operationStatus));
        Assert.That(operationResult.Result, Is.Null);

        // Verify
        _authorRepositoryMock.Verify(r => r.CreateAuthorAsync(authorToBeCreated), Times.Once);
    }

    #endregion

    #region UpdateAuthorByIdAsync

    [Test]
    public async Task UpdateAuthorByIdAsync_RepositoryReturnsSuccess_ReturnsAuthorAndSuccess()
    {
        // Arrange
        var authorId = 1;
        var authorToBeUpdated = new Author(
            1,
            "First Name 1",
            "Last Name 1",
            "Country 1",
            100);
        var updatedAuthor = new Author(
            1,
            "Updated First Name",
            "Updated Last Name",
            "Updated Country",
            200);
        var repository = new OperationResult<Author?>(OperationStatus.Success, updatedAuthor);

        _authorRepositoryMock
            .Setup(r => r.UpdateAuthorAsync(authorId, authorToBeUpdated))
            .ReturnsAsync(repository);

        // Act
        var operationResult = await _sut.UpdateAuthorByIdAsync(authorId, authorToBeUpdated);

        // Assert
        Assert.That(operationResult.Status, Is.EqualTo(OperationStatus.Success));
        Assert.That(operationResult.Result, Is.Not.Null);
        Assert.That(operationResult.Result.Id, Is.EqualTo(updatedAuthor.Id));
        Assert.That(operationResult.Result.FirstName, Is.EqualTo(updatedAuthor.FirstName));
        Assert.That(operationResult.Result.LastName, Is.EqualTo(updatedAuthor.LastName));
        Assert.That(operationResult.Result.Country, Is.EqualTo(updatedAuthor.Country));
        Assert.That(operationResult.Result.NumberOfBooksPublished, Is.EqualTo(updatedAuthor.NumberOfBooksPublished));
        Assert.That(operationResult.Result, Is.EqualTo(updatedAuthor));

        // Verify
        _authorRepositoryMock.Verify(r => r.UpdateAuthorAsync(authorId, authorToBeUpdated), Times.Once);
    }

    [TestCase(OperationStatus.NotFound)]
    [TestCase(OperationStatus.Duplicate)]
    [TestCase(OperationStatus.Failure)]
    public async Task UpdateAuthorByIdAsync_RepositoryReturnsNotFoundOrNotFoundOrDuplicateOrFailure(OperationStatus operationStatus)
    {
        // Arrange
        var authorId = 2;
        var authorToBeUpdated = new Author(
            1,
            "First Name 1",
            "Last Name 1",
            "Country 1",
            100);
        var repository = new OperationResult<Author?>(operationStatus, null);

        _authorRepositoryMock
            .Setup(r => r.UpdateAuthorAsync(authorId, authorToBeUpdated))
            .ReturnsAsync(repository);

        // Act
        var operationResult = await _sut.UpdateAuthorByIdAsync(authorId, authorToBeUpdated);

        // Assert
        Assert.That(operationResult.Status, Is.EqualTo(operationStatus));
        Assert.That(operationResult.Result, Is.Null);

        // Verify
        _authorRepositoryMock.Verify(r => r.UpdateAuthorAsync(authorId, authorToBeUpdated), Times.Once);
    }

    #endregion

    #region DeleteAuthorByIdAsync

    [Test]
    public async Task DeleteAuthorByIdAsync_RepositoryReturnsSuccess_ReturnsTrueAndSuccess()
    {
        // Arrange
        var authorId = 1;
        var repository = new OperationResult<bool>(OperationStatus.Success, true);

        _authorRepositoryMock
            .Setup(r => r.DeleteAuthorAsync(authorId))
            .ReturnsAsync(repository);

        // Act
        var operationResult = await _sut.DeleteAuthorByIdAsync(authorId);

        // Assert
        Assert.That(operationResult.Status, Is.EqualTo(OperationStatus.Success));
        Assert.That(operationResult.Result, Is.True);

        // Verify
        _authorRepositoryMock.Verify(r => r.DeleteAuthorAsync(authorId), Times.Once);
    }

    [TestCase(OperationStatus.NotFound)]
    [TestCase(OperationStatus.Failure)]
    public async Task DeleteAuthorByIdAsync_RepositoryReturnsSuccess_ReturnsTrueAndSuccess(OperationStatus operationStatus)
    {
        // Arrange
        var authorId = 1;
        var repository = new OperationResult<bool>(operationStatus, false);

        _authorRepositoryMock
            .Setup(r => r.DeleteAuthorAsync(authorId))
            .ReturnsAsync(repository);

        // Act
        var operationResult = await _sut.DeleteAuthorByIdAsync(authorId);

        // Assert
        Assert.That(operationResult.Status, Is.EqualTo(operationStatus));
        Assert.That(operationResult.Result, Is.False);

        // Verify
        _authorRepositoryMock.Verify(r => r.DeleteAuthorAsync(authorId), Times.Once);
    }

    #endregion
}