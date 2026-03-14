using Books.Application.Interfaces.Services;
using Books.Infrastructure.Configuration;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Books.Infrastructure.Services;

public class MemoryCachingService : ICachingService
{
    private readonly IMemoryCache _memoryCache;
    private readonly CacheSettings _cacheSettings;
    public MemoryCachingService(IMemoryCache memoryCache, IOptions<CacheSettings> cacheOptions)
    {
        _memoryCache = memoryCache;
        _cacheSettings = cacheOptions.Value;
    }
    public Task<T?> GetAsync<T>(string key)
    {
        if (_memoryCache.TryGetValue(key, out T value))
        {
            return Task.FromResult<T?>(value);
        }
        return Task.FromResult<T?>(default);
    }

    public Task RemoveAsync(string key)
    {
        _memoryCache.Remove(key);
        return Task.CompletedTask;
    }

    public Task SetAsync<T>(string key, T value, TimeSpan? exp)
    {
        if(_cacheSettings.expireDate > TimeSpan.Zero)
        {   exp ??= _cacheSettings.expireDate; }
        else
        { exp ??= TimeSpan.FromMinutes(5); }
        var options = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = exp
            };
        _memoryCache.Set(key, value, options);
        return Task.CompletedTask;
    }
}
