using Bookshelf.Enums;
using Bookshelf.Services;

namespace Bookshelf.UnitTests;

[TestFixture]
public class BulkStatusServiceTests
{
    private IBulkStatusService _sut;
    
    [SetUp]
    public void Setup()
    {
        _sut = new BulkStatusService();
    }
    
    [Test]
    public void InitializeBulkStatus_CleansOldEntries_WhenExceedingThreshold()
    {
        // Arrange 
        const int totalEntriesToAdd = 1001;
        var guids = new List<Guid>(totalEntriesToAdd);
        
        // Act - Assert
        for (var i = 0; i < totalEntriesToAdd; i++)
        {
            // Act
            var guid = _sut.InitializeBulkStatus();
            guids.Add(guid);
            
            // Assert
            Assert.That(guid, !Is.EqualTo(Guid.Empty), "Should return a non-empty guid.");
        }
        
        var remainingCountAfterCleanup = guids.Count(g => _sut.GetBulkStatus(g) != BulkStatus.NotFound);

        const int removedCount = totalEntriesToAdd / 2;
        const int expectedRemaining = totalEntriesToAdd - removedCount;

        // Assert
        Assert.That(remainingCountAfterCleanup, Is.EqualTo(expectedRemaining));
    }
}