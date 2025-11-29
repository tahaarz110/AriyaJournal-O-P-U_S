// =============================================================================
// فایل: src/AriaJournal.Core/Domain/Interfaces/Engines/INavigationEngine.cs
// شماره فایل: 32
// =============================================================================

namespace AriaJournal.Core.Domain.Interfaces.Engines;

/// <summary>
/// موتور ناوبری بین صفحات
/// </summary>
public interface INavigationEngine
{
    /// <summary>
    /// ناوبری به صفحه
    /// </summary>
    Task NavigateToAsync(string viewName, object? parameter = null);

    /// <summary>
    /// بازگشت به صفحه قبل
    /// </summary>
    Task NavigateBackAsync();

    /// <summary>
    /// نام View فعلی
    /// </summary>
    string CurrentView { get; }

    /// <summary>
    /// آیا امکان بازگشت وجود دارد
    /// </summary>
    bool CanGoBack { get; }

    /// <summary>
    /// ثبت View
    /// </summary>
    void RegisterView(string name, Type viewType, Type? viewModelType = null);

    /// <summary>
    /// حذف ثبت View
    /// </summary>
    void UnregisterView(string name);

    /// <summary>
    /// بررسی ثبت View
    /// </summary>
    bool IsViewRegistered(string name);

    /// <summary>
    /// دریافت لیست View های ثبت‌شده
    /// </summary>
    IEnumerable<string> GetRegisteredViews();

    /// <summary>
    /// پاک کردن تاریخچه ناوبری
    /// </summary>
    void ClearHistory();

    /// <summary>
    /// تاریخچه ناوبری
    /// </summary>
    IReadOnlyList<string> NavigationHistory { get; }

    /// <summary>
    /// پارامتر View فعلی
    /// </summary>
    object? CurrentParameter { get; }

    /// <summary>
    /// Event تغییر صفحه
    /// </summary>
    event EventHandler<NavigationEventArgs>? Navigated;
}

/// <summary>
/// آرگومان‌های Event ناوبری
/// </summary>
public class NavigationEventArgs : EventArgs
{
    public string FromView { get; set; } = string.Empty;
    public string ToView { get; set; } = string.Empty;
    public object? Parameter { get; set; }
}

/// <summary>
/// اطلاعات ثبت View
/// </summary>
public class ViewRegistration
{
    public string Name { get; set; } = string.Empty;
    public Type ViewType { get; set; } = null!;
    public Type? ViewModelType { get; set; }
}

// =============================================================================
// پایان فایل: src/AriaJournal.Core/Domain/Interfaces/Engines/INavigationEngine.cs
// =============================================================================