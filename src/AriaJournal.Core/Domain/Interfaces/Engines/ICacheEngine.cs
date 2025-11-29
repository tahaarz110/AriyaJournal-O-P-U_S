// =============================================================================
// فایل: src/AriaJournal.Core/Domain/Interfaces/Engines/ICacheEngine.cs
// شماره فایل: 28
// =============================================================================

namespace AriaJournal.Core.Domain.Interfaces.Engines;

/// <summary>
/// موتور کش
/// </summary>
public interface ICacheEngine
{
    /// <summary>
    /// دریافت از کش
    /// </summary>
    T? Get<T>(string key);

    /// <summary>
    /// ذخیره در کش
    /// </summary>
    void Set<T>(string key, T value, TimeSpan? ttl = null);

    /// <summary>
    /// دریافت یا ایجاد
    /// </summary>
    Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, TimeSpan? ttl = null);

    /// <summary>
    /// حذف از کش
    /// </summary>
    void Remove(string key);

    /// <summary>
    /// حذف با الگو
    /// </summary>
    void RemoveByPattern(string pattern);

    /// <summary>
    /// پاک کردن کل کش
    /// </summary>
    void Clear();

    /// <summary>
    /// بررسی وجود کلید
    /// </summary>
    bool Exists(string key);

    /// <summary>
    /// تمدید TTL
    /// </summary>
    void Refresh(string key, TimeSpan ttl);
}

// =============================================================================
// پایان فایل: src/AriaJournal.Core/Domain/Interfaces/Engines/ICacheEngine.cs
// =============================================================================