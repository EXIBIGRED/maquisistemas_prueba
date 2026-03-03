namespace ProductoAPI.Infrastructure.Services;

using System.Collections.Concurrent;
using Microsoft.Extensions.Caching.Memory;
using ProductoAPI.Domain.Interfaces;

/// <summary>
/// Servicio de caché para los estados de productos
/// Implementa caché de 5 minutos
/// </summary>
public class ProductoStatusCacheService : IProductoStatusCache
{
    private const string CacheKey = "ProductoStatus_Dictionary";
    private const int CacheDurationMinutes = 5;
    private readonly IMemoryCache _cache;

    public ProductoStatusCacheService(IMemoryCache cache)
    {
        _cache = cache ?? throw new ArgumentNullException(nameof(cache));
    }

    public async Task<Dictionary<int, string>> GetStatusDictionaryAsync(CancellationToken cancellationToken = default)
    {
        if (_cache.TryGetValue(CacheKey, out Dictionary<int, string>? cachedDictionary))
        {
            return cachedDictionary!;
        }

        // Si no está en caché, obtenerlo
        var statusDictionary = new Dictionary<int, string>
        {
            { 0, "Inactive" },
            { 1, "Active" }
        };

        //Setear en caché por 5 minutos
        var cacheOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(CacheDurationMinutes),
            SlidingExpiration = TimeSpan.FromMinutes(1)
        };

        _cache.Set(CacheKey, statusDictionary, cacheOptions);

        return await Task.FromResult(statusDictionary);
    }

    public string GetStatusName(int status, Dictionary<int, string> dictionary)
    {
        return dictionary.TryGetValue(status, out var statusName) ? statusName : "Unknown";
    }
}
