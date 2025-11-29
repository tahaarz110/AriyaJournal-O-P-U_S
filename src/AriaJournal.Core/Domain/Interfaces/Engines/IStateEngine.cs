// =============================================================================
// فایل: src/AriaJournal.Core/Domain/Interfaces/Engines/IStateEngine.cs
// شماره فایل: 31
// =============================================================================

namespace AriaJournal.Core.Domain.Interfaces.Engines;

/// <summary>
/// موتور مدیریت State مرکزی
/// </summary>
public interface IStateEngine
{
    /// <summary>
    /// دریافت مقدار State
    /// </summary>
    T? Get<T>(string key);

    /// <summary>
    /// تنظیم مقدار State
    /// </summary>
    void Set<T>(string key, T value);

    /// <summary>
    /// بررسی وجود کلید
    /// </summary>
    bool Has(string key);

    /// <summary>
    /// حذف کلید
    /// </summary>
    void Remove(string key);

    /// <summary>
    /// پاک کردن همه State ها
    /// </summary>
    void Clear();

    /// <summary>
    /// اشتراک در تغییرات یک کلید
    /// </summary>
    IDisposable Subscribe<T>(string key, Action<T?> callback);

    /// <summary>
    /// اشتراک در تغییرات با مقدار قبلی
    /// </summary>
    IDisposable Subscribe<T>(string key, Action<T?, T?> callback);

    /// <summary>
    /// دریافت یا ایجاد مقدار پیش‌فرض
    /// </summary>
    T GetOrDefault<T>(string key, T defaultValue);

    /// <summary>
    /// دریافت همه کلیدها
    /// </summary>
    IEnumerable<string> GetAllKeys();
}

/// <summary>
/// کلیدهای استاندارد State
/// </summary>
public static class StateKeys
{
    public const string CurrentUser = "CurrentUser";
    public const string CurrentUserId = "CurrentUserId";
    public const string CurrentAccount = "CurrentAccount";
    public const string CurrentAccountId = "CurrentAccountId";
    public const string Theme = "Theme";
    public const string Language = "Language";
    public const string IsAuthenticated = "IsAuthenticated";
    public const string LastBackupDate = "LastBackupDate";
    public const string LoadedPlugins = "LoadedPlugins";
}

// =============================================================================
// پایان فایل: src/AriaJournal.Core/Domain/Interfaces/Engines/IStateEngine.cs
// =============================================================================