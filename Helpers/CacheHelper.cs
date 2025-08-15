using System.Text.Json;
using Microsoft.Extensions.Logging;
using Knjiznica_MAUI.Constants;
using Microsoft.Extensions.Logging.Abstractions;

namespace Knjiznica_MAUI.Helpers
{
    public static class CacheHelper
    {
        private static readonly ILogger _logger =
            Application.Current?.Handler?.MauiContext?.Services?.GetService<ILogger<CacheHelper>>()
            ?? NullLogger<CacheHelper>.Instance;

        private static readonly Dictionary<string, CacheItem> _memoryCache = new();
        private static readonly object _lockObject = new();

        /// <summary>
        /// Shrani objekt v cache
        /// </summary>
        public static void Set<T>(string key, T value, TimeSpan? expiration = null)
        {
            try
            {
                lock (_lockObject)
                {
                    var expirationTime = expiration ?? TimeSpan.FromMinutes(AppConstants.Cache.DEFAULT_CACHE_DURATION_MINUTES);
                    var cacheItem = new CacheItem
                    {
                        Value = value,
                        ExpirationTime = DateTime.Now.Add(expirationTime),
                        CreatedTime = DateTime.Now
                    };

                    _memoryCache[key] = cacheItem;
                    _logger.LogDebug($"Cache set: {key}, Expires: {cacheItem.ExpirationTime}");

                    // Cleanup old items if cache is too large
                    if (_memoryCache.Count > AppConstants.Cache.MAX_CACHE_SIZE)
                    {
                        CleanupExpiredItems();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Napaka pri shranjevanju v cache: {key}");
            }
        }

        /// <summary>
        /// Pridobi objekt iz cache-a
        /// </summary>
        public static T? Get<T>(string key)
        {
            try
            {
                lock (_lockObject)
                {
                    if (!_memoryCache.TryGetValue(key, out var cacheItem))
                    {
                        _logger.LogDebug($"Cache miss: {key}");
                        return default;
                    }

                    if (DateTime.Now > cacheItem.ExpirationTime)
                    {
                        _memoryCache.Remove(key);
                        _logger.LogDebug($"Cache expired: {key}");
                        return default;
                    }

                    _logger.LogDebug($"Cache hit: {key}");
                    return (T?)cacheItem.Value;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Napaka pri branju iz cache: {key}");
                return default;
            }
        }

        /// <summary>
        /// Preveri, ali cache vsebuje določen ključ
        /// </summary>
        public static bool Contains(string key)
        {
            try
            {
                lock (_lockObject)
                {
                    if (!_memoryCache.TryGetValue(key, out var cacheItem))
                        return false;

                    if (DateTime.Now > cacheItem.ExpirationTime)
                    {
                        _memoryCache.Remove(key);
                        return false;
                    }

                    return true;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Napaka pri preverjanju cache: {key}");
                return false;
            }
        }

        /// <summary>
        /// Odstrani element iz cache-a
        /// </summary>
        public static void Remove(string key)
        {
            try
            {
                lock (_lockObject)
                {
                    if (_memoryCache.Remove(key))
                    {
                        _logger.LogDebug($"Cache removed: {key}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Napaka pri odstranjevanju iz cache: {key}");
            }
        }

        /// <summary>
        /// Počisti celoten cache
        /// </summary>
        public static void Clear()
        {
            try
            {
                lock (_lockObject)
                {
                    var count = _memoryCache.Count;
                    _memoryCache.Clear();
                    _logger.LogInformation($"Cache cleared: {count} items removed");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Napaka pri čiščenju cache");
            }
        }

        /// <summary>
        /// Počisti potekle elemente iz cache-a
        /// </summary>
        public static void CleanupExpiredItems()
        {
            try
            {
                lock (_lockObject)
                {
                    var expiredKeys = _memoryCache
                        .Where(kvp => DateTime.Now > kvp.Value.ExpirationTime)
                        .Select(kvp => kvp.Key)
                        .ToList();

                    foreach (var key in expiredKeys)
                    {
                        _memoryCache.Remove(key);
                    }

                    if (expiredKeys.Any())
                    {
                        _logger.LogDebug($"Cache cleanup: {expiredKeys.Count} expired items removed");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Napaka pri čiščenju cache");
            }
        }

        /// <summary>
        /// Shrani podatke v lokalno datoteko
        /// </summary>
        public static async Task SetPersistentAsync<T>(string key, T value)
        {
            try
            {
                var json = JsonSerializer.Serialize(value, new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                var fileName = GetCacheFileName(key);
                var filePath = Path.Combine(FileSystem.CacheDirectory, fileName);

                await File.WriteAllTextAsync(filePath, json);
                _logger.LogDebug($"Persistent cache set: {key} -> {filePath}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Napaka pri shranjevanju v persistent cache: {key}");
            }
        }

        /// <summary>
        /// Pridobi podatke iz lokalne datoteke
        /// </summary>
        public static async Task<T?> GetPersistentAsync<T>(string key, TimeSpan? maxAge = null)
        {
            try
            {
                var fileName = GetCacheFileName(key);
                var filePath = Path.Combine(FileSystem.CacheDirectory, fileName);

                if (!File.Exists(filePath))
                {
                    _logger.LogDebug($"Persistent cache miss: {key}");
                    return default;
                }

                // Check file age if maxAge is specified
                if (maxAge.HasValue)
                {
                    var fileInfo = new FileInfo(filePath);
                    if (DateTime.Now - fileInfo.LastWriteTime > maxAge.Value)
                    {
                        File.Delete(filePath);
                        _logger.LogDebug($"Persistent cache expired: {key}");
                        return default;
                    }
                }

                var json = await File.ReadAllTextAsync(filePath);
                var result = JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                _logger.LogDebug($"Persistent cache hit: {key}");
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Napaka pri branju iz persistent cache: {key}");
                return default;
            }
        }

        /// <summary>
        /// Odstrani persistent cache datoteko
        /// </summary>
        public static async Task RemovePersistentAsync(string key)
        {
            try
            {
                var fileName = GetCacheFileName(key);
                var filePath = Path.Combine(FileSystem.CacheDirectory, fileName);

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    _logger.LogDebug($"Persistent cache removed: {key}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Napaka pri odstranjevanju persistent cache: {key}");
            }
        }

        /// <summary>
        /// Počisti vse persistent cache datoteke
        /// </summary>
        public static async Task ClearPersistentAsync()
        {
            try
            {
                var cacheDirectory = FileSystem.CacheDirectory;
                var cacheFiles = Directory.GetFiles(cacheDirectory, "cache_*.json");

                foreach (var file in cacheFiles)
                {
                    File.Delete(file);
                }

                _logger.LogInformation($"Persistent cache cleared: {cacheFiles.Length} files removed");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Napaka pri čiščenju persistent cache");
            }
        }

        /// <summary>
        /// Get-or-set pattern za cache
        /// </summary>
        public static async Task<T> GetOrSetAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null)
        {
            var cached = Get<T>(key);
            if (cached != null)
            {
                return cached;
            }

            var value = await factory();
            Set(key, value, expiration);
            return value;
        }

        /// <summary>
        /// Get-or-set pattern za persistent cache
        /// </summary>
        public static async Task<T> GetOrSetPersistentAsync<T>(string key, Func<Task<T>> factory, TimeSpan? maxAge = null)
        {
            var cached = await GetPersistentAsync<T>(key, maxAge);
            if (cached != null)
            {
                return cached;
            }

            var value = await factory();
            await SetPersistentAsync(key, value);
            return value;
        }

        /// <summary>
        /// Vrne informacije o cache-u
        /// </summary>
        public static CacheInfo GetCacheInfo()
        {
            lock (_lockObject)
            {
                return new CacheInfo
                {
                    ItemCount = _memoryCache.Count,
                    ExpiredItemCount = _memoryCache.Count(kvp => DateTime.Now > kvp.Value.ExpirationTime),
                    OldestItem = _memoryCache.Values.Any() ?
                        _memoryCache.Values.Min(v => v.CreatedTime) :
                        DateTime.MinValue,
                    NewestItem = _memoryCache.Values.Any() ?
                        _memoryCache.Values.Max(v => v.CreatedTime) :
                        DateTime.MinValue
                };
            }
        }

        private static string GetCacheFileName(string key)
        {
            // Sanitize key for filename
            var sanitizedKey = string.Concat(key.Where(c => char.IsLetterOrDigit(c) || c == '_' || c == '-'));
            return $"cache_{sanitizedKey}.json";
        }

        private class CacheItem
        {
            public object? Value { get; set; }
            public DateTime ExpirationTime { get; set; }
            public DateTime CreatedTime { get; set; }
        }
    }

    public class CacheInfo
    {
        public int ItemCount { get; set; }
        public int ExpiredItemCount { get; set; }
        public DateTime OldestItem { get; set; }
        public DateTime NewestItem { get; set; }
    }
}