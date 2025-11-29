// =============================================================================
// فایل: src/AriaJournal.Core/Infrastructure/Engines/CacheEngine.cs
// شماره فایل: 50
// =============================================================================

using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using AriaJournal.Core.Domain.Interfaces.Engines;

namespace AriaJournal.Core.Infrastructure.Engines;

/// <summary>
/// پیاده‌سازی موتور کش
/// </summary>
public class CacheEngine : ICacheEngine
{
    private readonly ConcurrentDictionary<string, CacheEntry> _cache;
    private readonly TimeSpan _defaultTtl;
    private readonly Timer _cleanupTimer;

    public CacheEngine()
    {
        _cache = new ConcurrentDictionary<string, CacheEntry>();
        _defaultTtl = TimeSpan.FromMinutes(30);
        
        // پاکسازی خودکار هر ۵ دقیقه
        _cleanupTimer = new Timer(Cleanup, null, TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5));
    }

    public T? Get<T>(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return default;

        if (_cache.TryGetValue(key, out var entry))
        {
            if (entry.ExpiresAt > DateTime.UtcNow)
            {
                return (T)entry.Value;
            }

            // منقضی شده - حذف کن
            _cache.TryRemove(key, out _);
        }

        return default;
    }

    public void Set<T>(string key, T value, TimeSpan? ttl = null)
    {
        if (string.IsNullOrWhiteSpace(key))
            return;

        var entry = new CacheEntry
        {
            Value = value!,
            ExpiresAt = DateTime.UtcNow.Add(ttl ?? _defaultTtl)
        };

        _cache.AddOrUpdate(key, entry, (_, _) => entry);
    }

    public async Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, TimeSpan? ttl = null)
    {
        var cached = Get<T>(key);
        if (cached != null)
        {
            return cached;
        }

        var value = await factory();
        Set(key, value, ttl);
        return value;
    }

    public void Remove(string key)
    {
        if (!string.IsNullOrWhiteSpace(key))
        {
            _cache.TryRemove(key, out _);
        }
    }

    public void RemoveByPattern(string pattern)
    {
        if (string.IsNullOrWhiteSpace(pattern))
            return;

        var regex = new Regex(pattern.Replace("*", ".*"), RegexOptions.IgnoreCase);
        var keysToRemove = _cache.Keys.Where(k => regex.IsMatch(k)).ToList();

        foreach (var key in keysToRemove)
        {
            _cache.TryRemove(key, out _);
        }
    }

    public void Clear()
    {
        _cache.Clear();
    }

    public bool Exists(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return false;

        if (_cache.TryGetValue(key, out var entry))
        {
            return entry.ExpiresAt > DateTime.UtcNow;
        }

        return false;
    }

    public void Refresh(string key, TimeSpan ttl)
    {
        if (_cache.TryGetValue(key, out var entry))
        {
            entry.ExpiresAt = DateTime.UtcNow.Add(ttl);
        }
    }

    private void Cleanup(object? state)
    {
        var expiredKeys = _cache
            .Where(kvp => kvp.Value.ExpiresAt <= DateTime.UtcNow)
            .Select(kvp => kvp.Key)
            .ToList();

        foreach (var key in expiredKeys)
        {
            _cache.TryRemove(key, out _);
        }
    }

    private class CacheEntry
    {
        public object Value { get; set; } = null!;
        public DateTime ExpiresAt { get; set; }
    }
}

// =============================================================================
// پایان فایل: src/AriaJournal.Core/Infrastructure/Engines/CacheEngine.cs
// =============================================================================