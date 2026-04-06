using Bookshelf.Enums;
using Bookshelf.Model;
using Bookshelf.Repository;
using Bookshelf.Services;
using Moq;

namespace Bookshelf.UnitTests;

[TestFixture]
public class ProcessBulkServiceTests
{
    private Mock<IBulkRepository> _bulkRepositoryMock;
    private Mock<IBulkStatusService> _bulkStatusServiceMock;
    private IProcessBulkService _sut;

    [SetUp]
    public void SetUp()
    {
        _bulkRepositoryMock = new Mock<IBulkRepository>();
        _bulkStatusServiceMock = new Mock<IBulkStatusService>();
        _sut = new ProcessBulkService(_bulkRepositoryMock.Object, _bulkStatusServiceMock.Object);
    }
    
    [Test]
    public async Task ProcessRequestAsync_UpdateStatusAndUpsertBatches_ListOfBooksExists()
    {
        // Arrange
        var guid = Guid.NewGuid();
        var numberOfBooks = 25;
        var numberOfBatches = (int)Math.Ceiling((double)numberOfBooks / 10);
        var books = Enumerable
            .Range(1, numberOfBooks)
            .Select(i => GenerateBook(i))
            .ToList();

        _bulkStatusServiceMock
            .Setup(s => s.UpdateBulkStatus(guid, BulkStatus.InProgress))
            .Returns(BulkStatus.InProgress);
        
        _bulkRepositoryMock
            .Setup(r => r.UpsertBatchOfBooksAsync(It.IsAny<Book[]>()))
            .ReturnsAsync(true);

        _bulkStatusServiceMock
            .Setup(s => s.UpdateBulkStatus(guid, BulkStatus.Completed))
            .Returns(BulkStatus.Completed);

        // Act
        await _sut.ProcessRequestAsync(guid, books);

        // Assert
        // Verify
        _bulkStatusServiceMock.Verify(s => s.UpdateBulkStatus(guid, BulkStatus.InProgress), Times.Once);
        _bulkStatusServiceMock.Verify(s => s.UpdateBulkStatus(guid, BulkStatus.Completed), Times.Once);
        _bulkRepositoryMock.Verify(r => r.UpsertBatchOfBooksAsync(It.IsAny<Book[]>()), Times.Exactly(numberOfBatches));
        _bulkRepositoryMock.Verify(r => r.UpsertBatchOfBooksAsync(It.Is<Book[]>(b => b.Length == 10)), Times.Exactly(numberOfBatches -1));
        _bulkRepositoryMock.Verify(r => r.UpsertBatchOfBooksAsync(It.Is<Book[]>(b => b.Length < 10)), Times.Once);
    }
    
    [Test]
    public async Task ProcessRequestAsync_UpdatesStatusWithoutUpsert_EmptyList_()
    {
        // Arrange
        var guid = Guid.NewGuid();
        var books = new List<Book>();

        _bulkStatusServiceMock
            .Setup(s => s.UpdateBulkStatus(guid, BulkStatus.InProgress))
            .Returns(BulkStatus.InProgress);

        _bulkStatusServiceMock
            .Setup(s => s.UpdateBulkStatus(guid, BulkStatus.Completed))
            .Returns(BulkStatus.Completed);

        // Act
        await _sut.ProcessRequestAsync(guid, books);

        // Assert
        // Verify
        _bulkStatusServiceMock.Verify(s => s.UpdateBulkStatus(guid, BulkStatus.InProgress), Times.Once);
        _bulkStatusServiceMock.Verify(s => s.UpdateBulkStatus(guid, BulkStatus.Completed), Times.Once);
        _bulkRepositoryMock.Verify(r => r.UpsertBatchOfBooksAsync(It.IsAny<Book[]>()), Times.Never);
    }

    [Test]
    public async Task ProcessRequestAsync_UpsertsFullBatchesOnly_WhenExactMultipleOfBatchSizeAndEnsureNonEmptyBatchCreation()
    {
        // Arrange
        var guid = Guid.NewGuid();
        var numberOfBooks = 20;
        var numberOfBatches = (int)Math.Ceiling((double)numberOfBooks / 10);
        var books = Enumerable
            .Range(1, numberOfBooks)
            .Select(i => GenerateBook(i))
            .ToList();

        _bulkStatusServiceMock
            .Setup(s => s.UpdateBulkStatus(guid, BulkStatus.InProgress))
            .Returns(BulkStatus.InProgress);
        
        _bulkRepositoryMock
            .Setup(r => r.UpsertBatchOfBooksAsync(It.IsAny<Book[]>()))
            .ReturnsAsync(true);

        _bulkStatusServiceMock
            .Setup(s => s.UpdateBulkStatus(guid, BulkStatus.Completed))
            .Returns(BulkStatus.Completed);

        // Act
        await _sut.ProcessRequestAsync(guid, books);

        // Assert
        // Verify
        _bulkStatusServiceMock.Verify(s => s.UpdateBulkStatus(guid, BulkStatus.InProgress), Times.Once);
        _bulkStatusServiceMock.Verify(s => s.UpdateBulkStatus(guid, BulkStatus.Completed), Times.Once);
        _bulkRepositoryMock.Verify(r => r.UpsertBatchOfBooksAsync(It.Is<Book[]>(b => b.Length == 10)), Times.Exactly(numberOfBatches));
        _bulkRepositoryMock.Verify(r => r.UpsertBatchOfBooksAsync(It.Is<Book[]>(b => b.Length < 10)), Times.Never);
    }
    
    [Test]
    public async Task ProcessRequestAsync_SkipsFailedBatchAndContinuesWithTheRestBatches_WhenUpsertBatchFails()
    {
        // Arrange
        var guid = Guid.NewGuid();
        var numberOfBooks = 15;
        var numberOfBatches = (int)Math.Ceiling((double)numberOfBooks / 10);
        var books = Enumerable
            .Range(1, numberOfBooks)
            .Select(i => GenerateBook(i))
            .ToList();
        
        _bulkStatusServiceMock
            .Setup(s => s.UpdateBulkStatus(guid, BulkStatus.InProgress))
            .Returns(BulkStatus.InProgress);
        
        var callRepositoryCounter = 0;
        _bulkRepositoryMock
            .Setup(r => r.UpsertBatchOfBooksAsync(It.IsAny<Book[]>()))
            .ReturnsAsync(() =>
            {
                callRepositoryCounter++;
                return callRepositoryCounter != 1;
            });

        _bulkStatusServiceMock
            .Setup(s => s.UpdateBulkStatus(guid, BulkStatus.Completed))
            .Returns(BulkStatus.Completed);

        // Act
        await _sut.ProcessRequestAsync(guid, books);

        // Assert
        // Verify
        _bulkStatusServiceMock.Verify(s => s.UpdateBulkStatus(guid, BulkStatus.InProgress), Times.Once);
        _bulkStatusServiceMock.Verify(s => s.UpdateBulkStatus(guid, BulkStatus.Completed), Times.Once);
        _bulkRepositoryMock.Verify(r => r.UpsertBatchOfBooksAsync(It.IsAny<Book[]>()), Times.Exactly(numberOfBatches));
    }
    
    [Test]
    public async Task ProcessRequestAsync_SkipUpsert_WhenUnknownGuidAndBulkStatusNotFound()
    {
        // Arrange
        var unknownGuid = Guid.NewGuid();

        _bulkStatusServiceMock
            .Setup(s => s.UpdateBulkStatus(unknownGuid, BulkStatus.InProgress))
            .Returns(BulkStatus.NotFound);

        // Act
        await _sut.ProcessRequestAsync(unknownGuid, It.IsAny<List<Book>>());

        // Assert
        // Verify
        _bulkStatusServiceMock.Verify(s => s.UpdateBulkStatus(unknownGuid, BulkStatus.InProgress), Times.Once);
        _bulkStatusServiceMock.Verify(s => s.UpdateBulkStatus(unknownGuid, BulkStatus.Completed), Times.Never);
        _bulkRepositoryMock.Verify(r => r.UpsertBatchOfBooksAsync(It.IsAny<Book[]>()), Times.Never);
    }

    private Book GenerateBook(int i)
    {
        return new Book
        {
            Id = i,
            Title = $"Book {i}",
            PublicationDate = DateTime.Now,
            Category = BookCategory.Fantasy,
            NumberOfPages = i,
            AuthorId = (i % 2) + 1
        };
    }
}