using Bookshelf.Model;
using Bookshelf.Utility;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;

namespace Bookshelf.Services;

public interface ICacheService
{
    /// <summary>
    /// Gets a cached string by key.
    /// </summary>
    /// <param name="key">The key of the cached string.</param>
    /// <returns>The cached string, or empty string if not found.</returns>
    string GetCachedString(string key);

    /// <summary>
    /// Gets a cached list of Author by key.
    /// </summary>
    /// <returns>The cached list of Author, or null if not found.</returns>
    List<Author>? GetCachedAuthors();

    /// <summary>
    /// Gets a cached list of Book by key.
    /// </summary>
    /// <returns>The cached list of Book, or null if not found.</returns>
    List<Book>? GetCachedBooks();

    /// <summary>
    /// Sets a cached value with a sliding expiration time, or does nothing if value is null.
    /// </summary>
    /// <param name="key">The key of the cached value.</param>
    /// <param name="value">The value to cache.</param>
    /// <param name="expirationTimeInSeconds">The time in seconds before the cached value expires.</param>
    void SetCachedValue<T>(string key, T value, long expirationTimeInSeconds);
    
    /// <summary>
    /// Gets a string from Redis cache by key.
    /// </summary>
    /// <param name="key">The key of the cached string.</param>
    /// <returns>The cached string, or empty string if not found.</returns>
    Task<string> GetRedisStringAsync(string key);

    /// <summary>
    /// Sets a string in Redis cache with a sliding expiration time.
    /// </summary>
    /// <param name="key">The key of the cached string.</param>
    /// <param name="value">The value to cache.</param>
    /// <param name="expirationTimeInHours">The time in hours before the cached value expires.</param>
    Task SetRedisStringAsync(string key, string value, long expirationTimeInHours);
}

public class CacheService : ICacheService
{
    private readonly IMemoryCache _memoryCache;
    private readonly IDistributedCache _redisCache;

    public CacheService(IMemoryCache memoryCache, IDistributedCache redisCache)
    {
        _memoryCache = memoryCache;
        _redisCache = redisCache;
    }
    
    ///<inheritdoc/>
    public string GetCachedString(string key)
    {
        _memoryCache.TryGetValue<string>(key, out var cachedItem);
        return cachedItem ?? string.Empty;
    }
    
    ///<inheritdoc/>
    public List<Author>? GetCachedAuthors()
    {
        _memoryCache.TryGetValue<List<Author>?>(CacheKeyHelper.AuthorsKey, out var cachedItem);
        return cachedItem;
    }
    
    ///<inheritdoc/>
    public List<Book>? GetCachedBooks()
    {
        _memoryCache.TryGetValue<List<Book>?>(CacheKeyHelper.BooksKey, out var cachedItem);
        return cachedItem;
    }

    ///<inheritdoc/>
    public void SetCachedValue<T>(string key, T value, long expirationTimeInSeconds)
    {
        var options = new MemoryCacheEntryOptions
        {
            SlidingExpiration = TimeSpan.FromSeconds(expirationTimeInSeconds)
        };
        _memoryCache.Set(key, value, options);
    }
    
    ///<inheritdoc/>
    public async Task<string> GetRedisStringAsync(string key)
    {
        return await _redisCache.GetStringAsync(key) ?? string.Empty;
    }

    ///<inheritdoc/>
    public async Task SetRedisStringAsync(string key, string value, long expirationTimeInHours)
    {
        var options = new DistributedCacheEntryOptions
        {
            SlidingExpiration = TimeSpan.FromHours(expirationTimeInHours)
        };
        await _redisCache.SetStringAsync(key, value, options);
    }
}