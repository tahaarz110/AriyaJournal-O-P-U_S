// =============================================================================
// فایل: src/AriaJournal.Core/Infrastructure/Engines/NavigationEngine.cs
// شماره فایل: 103
// توضیح: موتور ناوبری
// =============================================================================

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using AriaJournal.Core.Domain.Interfaces.Engines;

namespace AriaJournal.Core.Infrastructure.Engines;

/// <summary>
/// پیاده‌سازی موتور ناوبری
/// </summary>
public class NavigationEngine : INavigationEngine
{
    private readonly ConcurrentDictionary<string, ViewRegistration> _viewRegistrations;
    private readonly Stack<string> _navigationHistory;
    private readonly IServiceProvider _serviceProvider;
    private ContentControl? _mainFrame;
    private string _currentView = string.Empty;
    private object? _currentParameter;

    public event EventHandler<NavigationEventArgs>? Navigated;

    public string CurrentView => _currentView;
    public bool CanGoBack => _navigationHistory.Count > 0;
    public IReadOnlyList<string> NavigationHistory => _navigationHistory.Reverse().ToList();
    public object? CurrentParameter => _currentParameter;

    public NavigationEngine(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _viewRegistrations = new ConcurrentDictionary<string, ViewRegistration>();
        _navigationHistory = new Stack<string>();
    }

    /// <summary>
    /// تنظیم Frame اصلی برای ناوبری
    /// </summary>
    public void SetMainFrame(ContentControl frame)
    {
        _mainFrame = frame ?? throw new ArgumentNullException(nameof(frame));
    }

    public async Task NavigateToAsync(string viewName, object? parameter = null)
    {
        if (string.IsNullOrWhiteSpace(viewName))
            return;

        if (!_viewRegistrations.TryGetValue(viewName, out var registration))
        {
            System.Diagnostics.Debug.WriteLine($"View '{viewName}' ثبت نشده است");
            return;
        }

        var previousView = _currentView;

        try
        {
            // ایجاد View
            FrameworkElement view;
            if (_serviceProvider.GetService(registration.ViewType) is FrameworkElement fe)
            {
                view = fe;
            }
            else
            {
                view = (FrameworkElement)Activator.CreateInstance(registration.ViewType)!;
            }

            // ایجاد و تنظیم ViewModel
            if (registration.ViewModelType != null)
            {
                var viewModel = _serviceProvider.GetService(registration.ViewModelType);
                if (viewModel != null)
                {
                    view.DataContext = viewModel;

                    // اگر ViewModel از INavigationAware پشتیبانی می‌کند
                    if (viewModel is INavigationAware navAware)
                    {
                        await navAware.OnNavigatedToAsync(parameter);
                    }

                    // اگر BaseViewModel است و InitializeAsync دارد
                    if (viewModel is UI.ViewModels.BaseViewModel baseVm)
                    {
                        await baseVm.InitializeAsync();
                    }
                }
            }

            // تنظیم FlowDirection برای RTL
            view.FlowDirection = FlowDirection.RightToLeft;

            // نمایش View در MainFrame
            if (_mainFrame != null)
            {
                // فراخوانی OnNavigatedFrom برای View قبلی
                if (_mainFrame.Content is FrameworkElement oldView && 
                    oldView.DataContext is INavigationAware oldNavAware)
                {
                    await oldNavAware.OnNavigatedFromAsync();
                }

                _mainFrame.Content = view;
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("MainFrame تنظیم نشده است");
            }

            // بروزرسانی State
            if (!string.IsNullOrEmpty(previousView) && previousView != viewName)
            {
                _navigationHistory.Push(previousView);
            }

            _currentView = viewName;
            _currentParameter = parameter;

            // رویداد ناوبری
            Navigated?.Invoke(this, new NavigationEventArgs
            {
                FromView = previousView,
                ToView = viewName,
                Parameter = parameter
            });

            System.Diagnostics.Debug.WriteLine($"ناوبری به {viewName}");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"خطا در ناوبری به {viewName}: {ex.Message}");
            throw;
        }
    }

    public async Task NavigateBackAsync()
    {
        if (!CanGoBack)
            return;

        var previousView = _navigationHistory.Pop();
        _currentView = string.Empty;
        await NavigateToAsync(previousView);
    }

    public void RegisterView(string name, Type viewType, Type? viewModelType = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("نام View نمی‌تواند خالی باشد", nameof(name));

        if (viewType == null)
            throw new ArgumentNullException(nameof(viewType));

        var registration = new ViewRegistration
        {
            Name = name,
            ViewType = viewType,
            ViewModelType = viewModelType
        };

        _viewRegistrations.AddOrUpdate(name, registration, (_, _) => registration);
        System.Diagnostics.Debug.WriteLine($"View '{name}' ثبت شد");
    }

    public void UnregisterView(string name)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            _viewRegistrations.TryRemove(name, out _);
        }
    }

    public bool IsViewRegistered(string name)
    {
        return !string.IsNullOrWhiteSpace(name) && _viewRegistrations.ContainsKey(name);
    }

    public IEnumerable<string> GetRegisteredViews()
    {
        return _viewRegistrations.Keys.ToList();
    }

    public void ClearHistory()
    {
        _navigationHistory.Clear();
    }
}

/// <summary>
/// اینترفیس برای ViewModel های آگاه از ناوبری
/// </summary>
public interface INavigationAware
{
    Task OnNavigatedToAsync(object? parameter);
    Task OnNavigatedFromAsync();
}

/// <summary>
/// کلاس ثبت View
/// </summary>
internal class ViewRegistration
{
    public string Name { get; set; } = string.Empty;
    public Type ViewType { get; set; } = null!;
    public Type? ViewModelType { get; set; }
}

// =============================================================================
// پایان فایل
// =============================================================================