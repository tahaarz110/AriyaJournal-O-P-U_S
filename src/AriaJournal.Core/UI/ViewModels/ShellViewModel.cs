// =============================================================================
// فایل: src/AriaJournal.Core/UI/ViewModels/ShellViewModel.cs
// =============================================================================

using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.Input;
using AriaJournal.Core.Application.DTOs;
using AriaJournal.Core.Application.Services;
using AriaJournal.Core.Domain.Entities;
using AriaJournal.Core.Domain.Interfaces.Engines;
using AriaJournal.Core.UI.Views;

namespace AriaJournal.Core.UI.ViewModels;

/// <summary>
/// ViewModel صفحه اصلی
/// </summary>
public partial class ShellViewModel : BaseViewModel
{
    private readonly AuthService _authService;
    private readonly AccountService _accountService;
    private readonly IStateEngine _stateEngine;
    private readonly IEventBusEngine _eventBus;
    private readonly IPluginEngine _pluginEngine;

    private User? _currentUser;
    private AccountSummaryDto? _selectedAccount;
    private string _selectedMenuItem = "Trades";
    private ObservableCollection<AccountSummaryDto> _accounts;
    private ObservableCollection<MenuItemViewModel> _menuItems;
    private ObservableCollection<MenuItemViewModel> _pluginMenuItems;

    public ShellViewModel(
        AuthService authService,
        AccountService accountService,
        IStateEngine stateEngine,
        IEventBusEngine eventBus,
        IPluginEngine pluginEngine)
    {
        _authService = authService ?? throw new ArgumentNullException(nameof(authService));
        _accountService = accountService ?? throw new ArgumentNullException(nameof(accountService));
        _stateEngine = stateEngine ?? throw new ArgumentNullException(nameof(stateEngine));
        _eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
        _pluginEngine = pluginEngine ?? throw new ArgumentNullException(nameof(pluginEngine));

        _accounts = new ObservableCollection<AccountSummaryDto>();
        _menuItems = new ObservableCollection<MenuItemViewModel>();
        _pluginMenuItems = new ObservableCollection<MenuItemViewModel>();

        Title = "آریا ژورنال";

        InitializeMenuItems();
        SubscribeToEvents();
    }

    #region Properties

    public User? CurrentUser
    {
        get => _currentUser;
        set => SetProperty(ref _currentUser, value);
    }

    public string UserDisplayName => CurrentUser?.Username ?? "کاربر";

    public ObservableCollection<AccountSummaryDto> Accounts
    {
        get => _accounts;
        set => SetProperty(ref _accounts, value);
    }

    public AccountSummaryDto? SelectedAccount
    {
        get => _selectedAccount;
        set
        {
            if (SetProperty(ref _selectedAccount, value) && value != null)
            {
                _stateEngine.Set(StateKeys.CurrentAccountId, value.Id);
                _eventBus.Publish(new AccountSelectedEvent(value.Id));
            }
        }
    }

    public string SelectedMenuItem
    {
        get => _selectedMenuItem;
        set => SetProperty(ref _selectedMenuItem, value);
    }

    public ObservableCollection<MenuItemViewModel> MenuItems
    {
        get => _menuItems;
        set => SetProperty(ref _menuItems, value);
    }

    public ObservableCollection<MenuItemViewModel> PluginMenuItems
    {
        get => _pluginMenuItems;
        set => SetProperty(ref _pluginMenuItems, value);
    }

    #endregion

    #region Commands

    [RelayCommand]
    private void NavigateTo(string viewName)
    {
        SelectedMenuItem = viewName;
        // فعلاً فقط منو را تغییر می‌دهیم
        // بعداً می‌توان محتوای MainContent را تغییر داد
        System.Diagnostics.Debug.WriteLine($"ناوبری به: {viewName}");
    }

    [RelayCommand]
    private void Logout()
    {
        try
        {
            _authService.LogoutAsync().Wait();

            // باز کردن پنجره لاگین
            var loginView = App.GetService<LoginView>();
            var loginViewModel = App.GetService<LoginViewModel>();
            loginView.DataContext = loginViewModel;
            loginView.Show();

            // بستن پنجره فعلی
            foreach (Window window in System.Windows.Application.Current.Windows)
            {
                if (window is ShellView)
                {
                    window.Close();
                    break;
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"خطا در خروج: {ex.Message}");
        }
    }

    [RelayCommand]
    private void OpenSettings()
    {
        SelectedMenuItem = "Settings";
    }

    [RelayCommand]
    private void OpenBackup()
    {
        SelectedMenuItem = "Backup";
    }

    [RelayCommand]
    private void ManageAccounts()
    {
        SelectedMenuItem = "Accounts";
    }

    [RelayCommand]
    private void NewTrade()
    {
        SelectedMenuItem = "TradeEntry";
    }

    [RelayCommand]
    private async Task RefreshAccountsAsync()
    {
        await LoadAccountsAsync();
    }

    #endregion

    #region Private Methods

    private void InitializeMenuItems()
    {
        MenuItems.Clear();

        MenuItems.Add(new MenuItemViewModel
        {
            Name = "Trades",
            Title = "معاملات",
            Icon = "📊",
            Order = 1
        });

        MenuItems.Add(new MenuItemViewModel
        {
            Name = "TradeEntry",
            Title = "ثبت معامله",
            Icon = "➕",
            Order = 2
        });

        MenuItems.Add(new MenuItemViewModel
        {
            Name = "Accounts",
            Title = "حساب‌ها",
            Icon = "🏦",
            Order = 3
        });
    }

    private void LoadPluginMenuItems()
    {
        PluginMenuItems.Clear();

        try
        {
            var plugins = _pluginEngine.GetEnabledPlugins()
                .Where(p => p.ShowInMenu)
                .OrderBy(p => p.MenuOrder);

            foreach (var plugin in plugins)
            {
                PluginMenuItems.Add(new MenuItemViewModel
                {
                    Name = plugin.PluginId,
                    Title = plugin.MenuTitle,
                    Icon = plugin.MenuIcon,
                    Order = plugin.MenuOrder,
                    IsPlugin = true
                });
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"خطا در بارگذاری منوی پلاگین‌ها: {ex.Message}");
        }
    }

    private async Task LoadAccountsAsync()
    {
        if (CurrentUser == null) return;

        try
        {
            var result = await _accountService.GetAccountSummariesAsync(CurrentUser.Id);

            if (result.IsSuccess)
            {
                Accounts.Clear();
                foreach (var account in result.Value)
                {
                    Accounts.Add(account);
                }

                // انتخاب حساب پیش‌فرض
                if (SelectedAccount == null)
                {
                    SelectedAccount = Accounts.FirstOrDefault(a => a.IsDefault)
                        ?? Accounts.FirstOrDefault();
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"خطا در بارگذاری حساب‌ها: {ex.Message}");
        }
    }

    private void SubscribeToEvents()
    {
        _eventBus.Subscribe<AccountChangedEvent>(async e =>
        {
            await LoadAccountsAsync();
        });

        _eventBus.Subscribe<PluginLoadedEvent>(e =>
        {
            LoadPluginMenuItems();
        });

        _eventBus.Subscribe<PluginUnloadedEvent>(e =>
        {
            LoadPluginMenuItems();
        });
    }

    #endregion

    public override async Task InitializeAsync()
    {
        CurrentUser = _authService.CurrentUser;
        OnPropertyChanged(nameof(UserDisplayName));

        await LoadAccountsAsync();
        LoadPluginMenuItems();

        // صفحه پیش‌فرض
        SelectedMenuItem = "Trades";
    }

    public override void Cleanup()
    {
        // پاکسازی
    }
}

/// <summary>
/// ViewModel آیتم منو
/// </summary>
public class MenuItemViewModel
{
    public string Name { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public int Order { get; set; }
    public bool IsPlugin { get; set; }
    public bool IsSelected { get; set; }
}