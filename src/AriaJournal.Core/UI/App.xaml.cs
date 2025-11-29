// =============================================================================
// فایل: src/AriaJournal.Core/UI/App.xaml.cs
// شماره فایل: 77
// توضیح: کد پشت فایل App.xaml - نقطه شروع برنامه
// =============================================================================

using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using AriaJournal.Core.Application.Services;
using AriaJournal.Core.Domain.Interfaces;
using AriaJournal.Core.Domain.Interfaces.Engines;
using AriaJournal.Core.Infrastructure.Data;
using AriaJournal.Core.Infrastructure.Engines;
using AriaJournal.Core.Infrastructure.Repositories;
using AriaJournal.Core.UI.ViewModels;
using AriaJournal.Core.UI.Views;

namespace AriaJournal.Core.UI;

/// <summary>
/// کلاس اصلی برنامه
/// </summary>
public partial class App : System.Windows.Application
{
    private IServiceProvider _serviceProvider = null!;
    private IServiceCollection _services = null!;

    /// <summary>
    /// دسترسی به ServiceProvider
    /// </summary>
    public static IServiceProvider Services { get; private set; } = null!;

    /// <summary>
    /// پنجره اصلی برنامه
    /// </summary>
    public static Window? MainAppWindow { get; private set; }

    /// <summary>
    /// نقطه ورود برنامه
    /// </summary>
    [STAThread]
    public static void Main()
    {
        var app = new App();
        app.InitializeComponent();
        app.Run();
    }

    protected override async void OnStartup(StartupEventArgs e)
    {
      
       // اضافه کردن Global Exception Handler
    AppDomain.CurrentDomain.UnhandledException += (s, args) =>
    {
        var ex = args.ExceptionObject as Exception;
        MessageBox.Show($"خطای غیرمنتظره:\n{ex?.Message}\n\n{ex?.InnerException?.Message}", "خطا", MessageBoxButton.OK, MessageBoxImage.Error);
    };

    DispatcherUnhandledException += (s, args) =>
    {
        MessageBox.Show($"خطای UI:\n{args.Exception.Message}\n\n{args.Exception.InnerException?.Message}", "خطا", MessageBoxButton.OK, MessageBoxImage.Error);
        args.Handled = true;
    };


        base.OnStartup(e);

        try
        {
            // پیکربندی سرویس‌ها
            _services = new ServiceCollection();
            ConfigureServices(_services);
            _serviceProvider = _services.BuildServiceProvider();
            Services = _serviceProvider;

            // راه‌اندازی موتورها
            await InitializeEnginesAsync();

            // نمایش پنجره ورود
            await ShowLoginWindowAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"خطا در راه‌اندازی برنامه:\n{ex.Message}",
                "خطا",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            
            Shutdown(1);
        }
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        try
        {
            // خاموش کردن پلاگین‌ها
            var pluginEngine = _serviceProvider.GetService<IPluginEngine>();
            if (pluginEngine != null)
            {
                await pluginEngine.ShutdownAllAsync();
            }

            // Dispose کردن DbContext
            var dbContext = _serviceProvider.GetService<AriaDbContext>();
            dbContext?.Dispose();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"خطا در خروج: {ex.Message}");
        }

        base.OnExit(e);
    }

    /// <summary>
    /// پیکربندی سرویس‌ها با DI
    /// </summary>
    private void ConfigureServices(IServiceCollection services)
    {
        // DbContext
        services.AddDbContext<AriaDbContext>(options =>
        {
            var dbPath = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "AriaJournal",
                "aria.db");
            
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(dbPath)!);
            options.UseSqlite($"Data Source={dbPath}");
        }, ServiceLifetime.Scoped);

        // Repositories
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Engines - Singleton
        services.AddSingleton<ICacheEngine, CacheEngine>();
        services.AddSingleton<IEventBusEngine, EventBusEngine>();
        services.AddSingleton<IStateEngine, StateEngine>();
        services.AddSingleton<ISchemaEngine>(sp =>
        {
            var cache = sp.GetRequiredService<ICacheEngine>();
            return new SchemaEngine(cache);
        });
        services.AddSingleton<INavigationEngine>(sp => new NavigationEngine(sp));

        // Engines - Scoped
        services.AddScoped<IDataEngine, DataEngine>();
        services.AddScoped<IAuthEngine>(sp =>
        {
            var unitOfWork = sp.GetRequiredService<IUnitOfWork>();
            var eventBus = sp.GetRequiredService<IEventBusEngine>();
            var state = sp.GetRequiredService<IStateEngine>();
            var cache = sp.GetRequiredService<ICacheEngine>();
            return new AuthEngine(unitOfWork, eventBus, state, cache);
        });
        services.AddScoped<IMigrationEngine>(sp =>
        {
            var context = sp.GetRequiredService<AriaDbContext>();
            return new MigrationEngine(context);
        });
        services.AddScoped<IBackupEngine>(sp =>
        {
            var context = sp.GetRequiredService<AriaDbContext>();
            var eventBus = sp.GetRequiredService<IEventBusEngine>();
            return new BackupEngine(context, eventBus);
        });
        services.AddScoped<IPluginEngine>(sp =>
        {
            var context = sp.GetRequiredService<AriaDbContext>();
            var eventBus = sp.GetRequiredService<IEventBusEngine>();
            return new PluginEngine(context, eventBus);
        });

        // UIRenderer و RuleEngine (نیاز به یکدیگر دارند)
        services.AddSingleton<IRuleEngine>(sp =>
        {
            var schema = sp.GetRequiredService<ISchemaEngine>();
            return new RuleEngine(schema);
        });
        services.AddSingleton<IUIRendererEngine>(sp =>
        {
            var schema = sp.GetRequiredService<ISchemaEngine>();
            var rule = sp.GetRequiredService<IRuleEngine>();
            var renderer = new UIRendererEngine(schema, rule);
            
            // تنظیم UIRenderer در RuleEngine
            if (rule is RuleEngine ruleEngine)
            {
                ruleEngine.SetUIRenderer(renderer);
            }
            
            return renderer;
        });

        // Application Services
        services.AddScoped<AuthService>();
        services.AddScoped<AccountService>();
        services.AddScoped<TradeService>();
        services.AddScoped<FieldDefinitionService>();

        // ViewModels
        services.AddTransient<LoginViewModel>();
        services.AddTransient<ShellViewModel>();
        services.AddTransient<TradeListViewModel>();
        services.AddTransient<TradeEntryViewModel>();
        services.AddTransient<AccountListViewModel>();
        services.AddTransient<SettingsViewModel>();
        services.AddTransient<BackupViewModel>();

        // Views
        services.AddTransient<LoginView>();
        services.AddTransient<ShellView>();
        services.AddTransient<TradeListView>();
        services.AddTransient<TradeEntryView>();
        services.AddTransient<AccountListView>();
        services.AddTransient<SettingsView>();
        services.AddTransient<BackupView>();
    }

    /// <summary>
    /// راه‌اندازی موتورها
    /// </summary>
    private async Task InitializeEnginesAsync()
    {
        // Schema Engine
        var schemaEngine = _serviceProvider.GetRequiredService<ISchemaEngine>();
        await schemaEngine.InitializeAsync();

        // Migration Engine
        using var scope = _serviceProvider.CreateScope();
        var migrationEngine = scope.ServiceProvider.GetRequiredService<IMigrationEngine>();
        var migrationResult = await migrationEngine.MigrateAsync();
        
        if (migrationResult.IsFailure)
        {
            throw new Exception($"خطا در مایگریشن دیتابیس: {migrationResult.Error.Message}");
        }

        // Plugin Engine
        var pluginEngine = scope.ServiceProvider.GetRequiredService<IPluginEngine>();
        pluginEngine.LoadPlugins("plugins");
        await pluginEngine.InitializePluginsAsync(_serviceProvider);

        // ثبت View ها در Navigation Engine
        RegisterViews();
    }

    /// <summary>
    /// ثبت View ها برای ناوبری
    /// </summary>
    private void RegisterViews()
    {
        var navEngine = _serviceProvider.GetRequiredService<INavigationEngine>();

        navEngine.RegisterView("Login", typeof(LoginView), typeof(LoginViewModel));
        navEngine.RegisterView("Shell", typeof(ShellView), typeof(ShellViewModel));
        navEngine.RegisterView("Trades", typeof(TradeListView), typeof(TradeListViewModel));
        navEngine.RegisterView("TradeEntry", typeof(TradeEntryView), typeof(TradeEntryViewModel));
        navEngine.RegisterView("Accounts", typeof(AccountListView), typeof(AccountListViewModel));
        navEngine.RegisterView("Settings", typeof(SettingsView), typeof(SettingsViewModel));
        navEngine.RegisterView("Backup", typeof(BackupView), typeof(BackupViewModel));

        // ثبت View های پلاگین‌ها
        var pluginEngine = _serviceProvider.GetRequiredService<IPluginEngine>();
        foreach (var plugin in pluginEngine.GetEnabledPlugins())
        {
            if (plugin.MainViewType != null)
            {
                navEngine.RegisterView(plugin.PluginId, plugin.MainViewType);
            }
        }
    }

    /// <summary>
    /// نمایش پنجره ورود
    /// </summary>
    private async Task ShowLoginWindowAsync()
  {
    try
    {
        var loginView = _serviceProvider.GetRequiredService<LoginView>();
        var loginViewModel = _serviceProvider.GetRequiredService<LoginViewModel>();
        
        loginView.DataContext = loginViewModel;
        await loginViewModel.InitializeAsync();

        MainAppWindow = loginView;
        loginView.Show();
    }
    catch (Exception ex)
    {
        MessageBox.Show(
            $"خطا در نمایش پنجره ورود:\n{ex.Message}\n\nInner: {ex.InnerException?.Message}\n\nStack: {ex.StackTrace}",
            "خطا",
            MessageBoxButton.OK,
            MessageBoxImage.Error);
        throw;
    }
  }

    /// <summary>
    /// تغییر تم برنامه
    /// </summary>
    public static void ChangeTheme(string themeName)
    {
        var themeUri = themeName.ToLower() switch
        {
            "light" => new Uri("Resources/LightTheme.xaml", UriKind.Relative),
            _ => new Uri("Resources/DarkTheme.xaml", UriKind.Relative)
        };

        var currentApp = Current as App;
        if (currentApp == null) return;

        // حذف تم قبلی
        var existingTheme = currentApp.Resources.MergedDictionaries
            .FirstOrDefault(d => d.Source?.ToString().Contains("Theme") == true);
        
        if (existingTheme != null)
        {
            currentApp.Resources.MergedDictionaries.Remove(existingTheme);
        }

        // افزودن تم جدید
        currentApp.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = themeUri });
    }

    /// <summary>
    /// دریافت سرویس
    /// </summary>
    public static T GetService<T>() where T : class
    {
        return Services.GetRequiredService<T>();
    }

    /// <summary>
    /// ایجاد Scope جدید
    /// </summary>
    public static IServiceScope CreateScope()
    {
        return Services.CreateScope();
    }
}

// =============================================================================
// پایان فایل
// =============================================================================