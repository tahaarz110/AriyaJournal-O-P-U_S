// =============================================================================
// فایل: src/AriaJournal.Core/UI/ViewModels/BackupViewModel.cs
// شماره فایل: 99
// توضیح: ViewModel پشتیبان‌گیری
// =============================================================================

using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using AriaJournal.Core.Domain.Interfaces.Engines;

namespace AriaJournal.Core.UI.ViewModels;

/// <summary>
/// ViewModel پشتیبان‌گیری
/// </summary>
public partial class BackupViewModel : BaseViewModel
{
    private readonly IBackupEngine _backupEngine;

    private ObservableCollection<BackupItemViewModel> _backups;
    private BackupItemViewModel? _selectedBackup;
    private string _busyMessage = string.Empty;

    public BackupViewModel(IBackupEngine backupEngine)
    {
        _backupEngine = backupEngine ?? throw new ArgumentNullException(nameof(backupEngine));
        _backups = new ObservableCollection<BackupItemViewModel>();

        Title = "پشتیبان‌گیری";
    }

    #region Properties

    public ObservableCollection<BackupItemViewModel> Backups
    {
        get => _backups;
        set => SetProperty(ref _backups, value);
    }

    public BackupItemViewModel? SelectedBackup
    {
        get => _selectedBackup;
        set => SetProperty(ref _selectedBackup, value);
    }

    public string BackupPath => _backupEngine.BackupPath;

    public int BackupsCount => Backups.Count;

    public string LastBackupDate
    {
        get
        {
            if (Backups.Count == 0) return "ندارد";
            return Backups.First().CreatedAt.ToString("yyyy/MM/dd HH:mm");
        }
    }

    public bool HasBackups => Backups.Count > 0;
    public bool IsEmpty => !IsBusy && Backups.Count == 0;

    public string BusyMessage
    {
        get => _busyMessage;
        set => SetProperty(ref _busyMessage, value);
    }

    #endregion

    #region Commands

    [RelayCommand]
    private async Task CreateBackupAsync()
    {
        var result = System.Windows.MessageBox.Show(
            "آیا می‌خواهید نسخه پشتیبان رمزنگاری شود؟",
            "ایجاد پشتیبان",
            System.Windows.MessageBoxButton.YesNoCancel,
            System.Windows.MessageBoxImage.Question);

        if (result == System.Windows.MessageBoxResult.Cancel)
            return;

        string? password = null;
        if (result == System.Windows.MessageBoxResult.Yes)
        {
            // نمایش دیالوگ رمز عبور
            password = ShowPasswordDialog("رمز عبور برای رمزنگاری پشتیبان:");
            if (password == null) return;
        }

        BusyMessage = "در حال ایجاد پشتیبان...";
        await ExecuteAsync(async () =>
        {
            var backupResult = await _backupEngine.CreateBackupAsync(password);

            if (backupResult.IsSuccess)
            {
                ShowSuccess($"پشتیبان با موفقیت ایجاد شد:\n{backupResult.Value.FileName}");
                await LoadBackupsAsync();
            }
            else
            {
                ShowError(backupResult.Error.Message);
            }
        }, "خطا در ایجاد پشتیبان");
    }

    [RelayCommand]
    private async Task RestoreAsync(BackupItemViewModel? backup)
    {
        if (backup == null) return;

        var confirm = System.Windows.MessageBox.Show(
            "⚠️ هشدار: بازیابی پشتیبان، تمام اطلاعات فعلی را جایگزین می‌کند.\n\nآیا مطمئن هستید؟",
            "تأیید بازیابی",
            System.Windows.MessageBoxButton.YesNo,
            System.Windows.MessageBoxImage.Warning);

        if (confirm != System.Windows.MessageBoxResult.Yes)
            return;

        string? password = null;
        if (backup.IsEncrypted)
        {
            password = ShowPasswordDialog("رمز عبور فایل پشتیبان:");
            if (password == null) return;
        }

        BusyMessage = "در حال بازیابی...";
        await ExecuteAsync(async () =>
        {
            var restoreResult = await _backupEngine.RestoreAsync(backup.FilePath, password);

            if (restoreResult.IsSuccess)
            {
                System.Windows.MessageBox.Show(
                    "بازیابی با موفقیت انجام شد.\nبرنامه باید مجدداً راه‌اندازی شود.",
                    "موفقیت",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Information);

                // راه‌اندازی مجدد برنامه
                System.Windows.Application.Current.Shutdown();
                System.Diagnostics.Process.Start(Environment.ProcessPath!);
            }
            else
            {
                ShowError(restoreResult.Error.Message);
            }
        }, "خطا در بازیابی");
    }

    [RelayCommand]
    private async Task DeleteBackupAsync(BackupItemViewModel? backup)
    {
        if (backup == null) return;

        var confirm = System.Windows.MessageBox.Show(
            $"آیا از حذف پشتیبان «{backup.FileName}» مطمئن هستید؟",
            "تأیید حذف",
            System.Windows.MessageBoxButton.YesNo,
            System.Windows.MessageBoxImage.Question);

        if (confirm != System.Windows.MessageBoxResult.Yes)
            return;

        await ExecuteAsync(async () =>
        {
            var deleteResult = await _backupEngine.DeleteBackupAsync(backup.FilePath);

            if (deleteResult.IsSuccess)
            {
                ShowSuccess("پشتیبان حذف شد");
                await LoadBackupsAsync();
            }
            else
            {
                ShowError(deleteResult.Error.Message);
            }
        }, "خطا در حذف پشتیبان");
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        await LoadBackupsAsync();
    }

    #endregion

    #region Private Methods

    private async Task LoadBackupsAsync()
    {
        await ExecuteAsync(async () =>
        {
            var backups = _backupEngine.GetBackups();

            Backups.Clear();
            foreach (var backup in backups)
            {
                Backups.Add(new BackupItemViewModel
                {
                    FileName = backup.FileName,
                    FilePath = backup.FilePath,
                    FileSize = backup.FileSize,
                    CreatedAt = backup.CreatedAt,
                    IsEncrypted = backup.IsEncrypted
                });
            }

            OnPropertyChanged(nameof(BackupsCount));
            OnPropertyChanged(nameof(LastBackupDate));
            OnPropertyChanged(nameof(HasBackups));
            OnPropertyChanged(nameof(IsEmpty));

            await Task.CompletedTask;
        });
    }

    private string? ShowPasswordDialog(string message)
    {
        // استفاده از InputBox ساده
        // در نسخه واقعی باید دیالوگ مناسب‌تری طراحی شود
        return Microsoft.VisualBasic.Interaction.InputBox(message, "رمز عبور", "");
    }

    #endregion

    public override async Task InitializeAsync()
    {
        await LoadBackupsAsync();
    }
}

/// <summary>
/// ViewModel آیتم پشتیبان
/// </summary>
public class BackupItemViewModel
{
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsEncrypted { get; set; }

    public string FileSizeDisplay
    {
        get
        {
            if (FileSize < 1024)
                return $"{FileSize} B";
            if (FileSize < 1024 * 1024)
                return $"{FileSize / 1024.0:N1} KB";
            return $"{FileSize / (1024.0 * 1024):N1} MB";
        }
    }
}

// =============================================================================
// پایان فایل: src/AriaJournal.Core/UI/ViewModels/BackupViewModel.cs
// =============================================================================