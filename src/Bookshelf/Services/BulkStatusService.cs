using System.Collections.Concurrent;
using Bookshelf.Enums;
using Bookshelf.Wrapper;

namespace Bookshelf.Services;

public interface IBulkStatusService
{
    /// <summary>
    /// Initializes and stores in dictionary a new bulk status entry with new GUID id and bulk status set to "Queued".
    /// </summary>
    /// <returns>The unique identifier of the bulk status entry, or Empty if the entry could not be created.</returns>
    Guid InitializeBulkStatus();

    /// <summary>
    /// Updates in dictionary the bulk status for the given GUID.
    /// </summary>
    /// <param name="guid">The unique identifier of the bulk status entry.</param>
    /// <param name="bulkStatus">The new bulk status to cache.</param>
    /// <returns>The updated bulk status, or status NotFound if the entry could not be found.</returns>
    BulkStatus UpdateBulkStatus(Guid guid, BulkStatus bulkStatus);

    /// <summary>
    /// Retrieves from dictionary the bulk status for the given GUID.
    /// </summary>
    /// <param name="guid">The unique identifier of the bulk status entry.</param>
    /// <returns>The current bulk status.</returns>
    BulkStatus GetBulkStatus(Guid guid);
}

public class BulkStatusService : IBulkStatusService
{
    private const int DictionaryThreshold = 1000;
    private readonly ConcurrentDictionary<Guid, BulkInfo> _bulkStatusesDictionary = new();
    
    /// <inheritdoc/>
    public Guid InitializeBulkStatus()
    {
        var guid = Guid.NewGuid();
        var info = new BulkInfo(BulkStatus.Queued, DateTime.Now);
        var isAdded = _bulkStatusesDictionary.TryAdd(guid, info);
        
        if (_bulkStatusesDictionary.Count > DictionaryThreshold)
        {
            CleanOldEntries();
        }
        
        return isAdded
            ? guid
            : Guid.Empty;
    }

    /// <inheritdoc/>
    public BulkStatus UpdateBulkStatus(Guid guid, BulkStatus bulkStatus)
    {
        _bulkStatusesDictionary.TryGetValue(guid, out var info);
        if (info == null)
        {
            return BulkStatus.NotFound;
        }
        info.Status = bulkStatus;
        var isUpdated = _bulkStatusesDictionary.TryUpdate(guid, info, _bulkStatusesDictionary[guid]);
        return isUpdated
            ? bulkStatus
            : BulkStatus.NotFound;
    }

    /// <inheritdoc/>
    public BulkStatus GetBulkStatus(Guid guid)
    {
        _bulkStatusesDictionary.TryGetValue(guid, out var info);
        return info?.Status ?? BulkStatus.NotFound;
    }
    
    /// <summary>
    /// Cleans old entries from the dictionary by removing the oldest half based on creation time.
    /// </summary>
    private void CleanOldEntries()
    {
        var sortedFirstHalfOfKeysByCreatedAt = _bulkStatusesDictionary
            .OrderBy(e => e.Value.CreatedAt)
            .Take(_bulkStatusesDictionary.Count / 2)
            .Select(e => e.Key)
            .ToList();

        foreach (var key in sortedFirstHalfOfKeysByCreatedAt)
        {
            _bulkStatusesDictionary.TryRemove(key, out _);
        }
    }
}