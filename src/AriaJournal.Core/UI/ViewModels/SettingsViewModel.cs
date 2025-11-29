// =============================================================================
// فایل: src/AriaJournal.Core/UI/ViewModels/SettingsViewModel.cs
// شماره فایل: 96
// توضیح: ViewModel تنظیمات
// =============================================================================

using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;
using AriaJournal.Core.Application.DTOs;
using AriaJournal.Core.Application.Services;
using AriaJournal.Core.Domain.Entities;
using AriaJournal.Core.Domain.Interfaces;
using AriaJournal.Core.Domain.Interfaces.Engines;

namespace AriaJournal.Core.UI.ViewModels;

/// <summary>
/// ViewModel تنظیمات
/// </summary>
public partial class SettingsViewModel : BaseViewModel
{
    private readonly AuthService _authService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEventBusEngine _eventBus;
    private readonly IBackupEngine _backupEngine;

    private int _themeIndex;
    private int _languageIndex;
    private string _selectedDateFormat = "yyyy/MM/dd";
    private int _priceDecimalsIndex = 3;
    private string _itemsPerPage = "50";
    private bool _autoBackup = true;
    private string _backupInterval = "7";
    private string _backupPath = string.Empty;
    private string _currentPassword = string.Empty;
    private string _newPassword = string.Empty;
    private string _confirmPassword = string.Empty;

    public SettingsViewModel(
        AuthService authService,
        IUnitOfWork unitOfWork,
        IEventBusEngine eventBus,
        IBackupEngine backupEngine)
    {
        _authService = authService ?? throw new ArgumentNullException(nameof(authService));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
        _backupEngine = backupEngine ?? throw new ArgumentNullException(nameof(backupEngine));

        Title = "تنظیمات";

        DateFormats = new ObservableCollection<string>
        {
            "yyyy/MM/dd",
            "dd/MM/yyyy",
            "MM/dd/yyyy",
            "yyyy-MM-dd"
        };

        BackupPath = _backupEngine.BackupPath;
    }

    #region Properties

    public ObservableCollection<string> DateFormats { get; }

    public int ThemeIndex
    {
        get => _themeIndex;
        set
        {
            if (SetProperty(ref _themeIndex, value))
            {
                ApplyTheme();
            }
        }
    }

    public int LanguageIndex
    {
        get => _languageIndex;
        set => SetProperty(ref _languageIndex, value);
    }

    public string SelectedDateFormat
    {
        get => _selectedDateFormat;
        set => SetProperty(ref _selectedDateFormat, value);
    }

    public int PriceDecimalsIndex
    {
        get => _priceDecimalsIndex;
        set => SetProperty(ref _priceDecimalsIndex, value);
    }

    public string ItemsPerPage
    {
        get => _itemsPerPage;
        set => SetProperty(ref _itemsPerPage, value);
    }

    public bool AutoBackup
    {
        get => _autoBackup;
        set => SetProperty(ref _autoBackup, value);
    }

    public string BackupInterval
    {
        get => _backupInterval;
        set => SetProperty(ref _backupInterval, value);
    }

    public string BackupPath
    {
        get => _backupPath;
        set => SetProperty(ref _backupPath, value);
    }

    public string CurrentPassword
    {
        get => _currentPassword;
        set => SetProperty(ref _currentPassword, value);
    }

    public string NewPassword
    {
        get => _newPassword;
        set => SetProperty(ref _newPassword, value);
    }

    public string ConfirmPassword
    {
        get => _confirmPassword;
        set => SetProperty(ref _confirmPassword, value);
    }

    #endregion

    #region Commands

    [RelayCommand]
    private async Task SaveAsync()
    {
        await ExecuteAsync(async () =>
        {
            var userId = _authService.CurrentUser?.Id;
            if (!userId.HasValue) return;

            var settingsRepo = _unitOfWork.Repository<Settings>();
            var settings = await settingsRepo.FirstOrDefaultAsync(s => s.UserId == userId.Value);

            if (settings == null)
            {
                settings = new Settings { UserId = userId.Value };
                await settingsRepo.AddAsync(settings);
            }

            settings.Theme = ThemeIndex == 0 ? "Dark" : "Light";
            settings.Language = LanguageIndex == 0 ? "fa" : "en";
            settings.DateFormat = SelectedDateFormat;
            settings.PriceDecimals = PriceDecimalsIndex + 2;
            settings.ItemsPerPage = int.TryParse(ItemsPerPage, out var items) ? items : 50;
            settings.AutoBackup = AutoBackup;
            settings.AutoBackupInterval = int.TryParse(BackupInterval, out var interval) ? interval : 7;
            settings.BackupPath = BackupPath;
            settings.UpdatedAt = DateTime.Now;

            settingsRepo.Update(settings);
            await _unitOfWork.SaveChangesAsync();

            _backupEngine.SetBackupPath(BackupPath);

            ShowSuccess("تنظیمات با موفقیت ذخیره شد");

        }, "خطا در ذخیره تنظیمات");
    }

    [RelayCommand]
    private void SelectBackupPath()
    {
        // استفاده از OpenFileDialog برای انتخاب پوشه (با ترفند)
        var dialog = new Microsoft.Win32.OpenFolderDialog
        {
            Title = "مسیر ذخیره فایل‌های پشتیبان را انتخاب کنید",
            InitialDirectory = BackupPath
        };

        if (dialog.ShowDialog() == true)
        {
            BackupPath = dialog.FolderName;
        }
    }

    [RelayCommand]
    private async Task ChangePasswordAsync()
    {
        ClearMessages();

        if (string.IsNullOrWhiteSpace(CurrentPassword))
        {
            ShowError("رمز عبور فعلی را وارد کنید");
            return;
        }

        if (string.IsNullOrWhiteSpace(NewPassword))
        {
            ShowError("رمز عبور جدید را وارد کنید");
            return;
        }

        if (NewPassword.Length < 6)
        {
            ShowError("رمز عبور جدید باید حداقل ۶ کاراکتر باشد");
            return;
        }

        if (NewPassword != ConfirmPassword)
        {
            ShowError("رمز عبور جدید و تکرار آن یکسان نیستند");
            return;
        }

        await ExecuteAsync(async () =>
        {
            var userId = _authService.CurrentUser?.Id ?? 0;
            var dto = new ChangePasswordDto
            {
                CurrentPassword = CurrentPassword,
                NewPassword = NewPassword,
                ConfirmNewPassword = ConfirmPassword
            };

            var result = await _authService.ChangePasswordAsync(userId, dto);

            if (result.IsSuccess)
            {
                ShowSuccess("رمز عبور با موفقیت تغییر کرد");
                CurrentPassword = string.Empty;
                NewPassword = string.Empty;
                ConfirmPassword = string.Empty;
            }
            else
            {
                ShowError(result.Error.Message);
            }
        }, "خطا در تغییر رمز عبور");
    }

    #endregion

    #region Private Methods

    private void ApplyTheme()
    {
        var themeName = ThemeIndex == 0 ? "Dark" : "Light";
        App.ChangeTheme(themeName);
        _eventBus.Publish(new ThemeChangedEvent(themeName));
    }

    private async Task LoadSettingsAsync()
    {
        var userId = _authService.CurrentUser?.Id;
        if (!userId.HasValue) return;

        await ExecuteAsync(async () =>
        {
            var settingsRepo = _unitOfWork.Repository<Settings>();
            var settings = await settingsRepo.FirstOrDefaultAsync(s => s.UserId == userId.Value);

            if (settings != null)
            {
                ThemeIndex = settings.Theme == "Light" ? 1 : 0;
                LanguageIndex = settings.Language == "en" ? 1 : 0;
                SelectedDateFormat = settings.DateFormat;
                PriceDecimalsIndex = Math.Max(0, settings.PriceDecimals - 2);
                ItemsPerPage = settings.ItemsPerPage.ToString();
                AutoBackup = settings.AutoBackup;
                BackupInterval = settings.AutoBackupInterval.ToString();
                BackupPath = settings.BackupPath ?? _backupEngine.BackupPath;
            }
        });
    }

    #endregion

    public override async Task InitializeAsync()
    {
        await LoadSettingsAsync();
    }
}

// =============================================================================
// پایان فایل
// =============================================================================