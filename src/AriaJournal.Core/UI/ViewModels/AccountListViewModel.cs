// =============================================================================
// فایل: src/AriaJournal.Core/UI/ViewModels/AccountListViewModel.cs
// شماره فایل: 93
// توضیح: ViewModel لیست حساب‌ها
// =============================================================================

using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using AriaJournal.Core.Application.DTOs;
using AriaJournal.Core.Application.Services;
using AriaJournal.Core.Domain.Interfaces.Engines;

namespace AriaJournal.Core.UI.ViewModels;

/// <summary>
/// ViewModel لیست حساب‌های معاملاتی
/// </summary>
public partial class AccountListViewModel : BaseViewModel
{
    private readonly AccountService _accountService;
    private readonly AuthService _authService;
    private readonly INavigationEngine _navigationEngine;
    private readonly IEventBusEngine _eventBus;

    private ObservableCollection<AccountDto> _accounts;
    private AccountDto? _selectedAccount;
    private bool _isDialogOpen;
    private bool _isEditMode;
    private AccountCreateDto _editingAccount;

    public AccountListViewModel(
        AccountService accountService,
        AuthService authService,
        INavigationEngine navigationEngine,
        IEventBusEngine eventBus)
    {
        _accountService = accountService ?? throw new ArgumentNullException(nameof(accountService));
        _authService = authService ?? throw new ArgumentNullException(nameof(authService));
        _navigationEngine = navigationEngine ?? throw new ArgumentNullException(nameof(navigationEngine));
        _eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));

        _accounts = new ObservableCollection<AccountDto>();
        _editingAccount = new AccountCreateDto();

        Title = "حساب‌های معاملاتی";

        SubscribeToEvents();
    }

    #region Properties

    public ObservableCollection<AccountDto> Accounts
    {
        get => _accounts;
        set => SetProperty(ref _accounts, value);
    }

    public AccountDto? SelectedAccount
    {
        get => _selectedAccount;
        set => SetProperty(ref _selectedAccount, value);
    }

    public bool IsEmpty => !IsBusy && Accounts.Count == 0;

    public bool IsDialogOpen
    {
        get => _isDialogOpen;
        set => SetProperty(ref _isDialogOpen, value);
    }

    public bool IsEditMode
    {
        get => _isEditMode;
        set
        {
            if (SetProperty(ref _isEditMode, value))
            {
                OnPropertyChanged(nameof(DialogTitle));
            }
        }
    }

    public string DialogTitle => IsEditMode ? "ویرایش حساب" : "ایجاد حساب جدید";

    public AccountCreateDto EditingAccount
    {
        get => _editingAccount;
        set => SetProperty(ref _editingAccount, value);
    }

    #endregion

    #region Commands

    [RelayCommand]
    private void NewAccount()
    {
        EditingAccount = new AccountCreateDto
        {
            Currency = "USD",
            Leverage = 100,
            Type = Domain.Enums.AccountType.Demo
        };
        IsEditMode = false;
        IsDialogOpen = true;
    }

    [RelayCommand]
    private void EditAccount(AccountDto? account)
    {
        if (account == null) return;

        EditingAccount = new AccountCreateDto
        {
            Name = account.Name,
            Type = account.Type,
            BrokerName = account.BrokerName,
            AccountNumber = account.AccountNumber,
            InitialBalance = account.InitialBalance,
            Currency = account.Currency,
            Leverage = account.Leverage,
            Description = account.Description,
            IsDefault = account.IsDefault
        };

        SelectedAccount = account;
        IsEditMode = true;
        IsDialogOpen = true;
    }

    [RelayCommand]
    private async Task SaveAccountAsync()
    {
        if (!ValidateAccount()) return;

        await ExecuteAsync(async () =>
        {
            var userId = _authService.CurrentUser?.Id ?? 0;

            if (IsEditMode && SelectedAccount != null)
            {
                var updateDto = new AccountUpdateDto
                {
                    Id = SelectedAccount.Id,
                    Name = EditingAccount.Name,
                    Type = EditingAccount.Type,
                    BrokerName = EditingAccount.BrokerName,
                    AccountNumber = EditingAccount.AccountNumber,
                    InitialBalance = EditingAccount.InitialBalance,
                    Currency = EditingAccount.Currency,
                    Leverage = EditingAccount.Leverage,
                    Description = EditingAccount.Description,
                    IsDefault = EditingAccount.IsDefault,
                    IsActive = true
                };

                var result = await _accountService.UpdateAsync(updateDto);
                if (result.IsSuccess)
                {
                    ShowSuccess("حساب با موفقیت بروزرسانی شد");
                    IsDialogOpen = false;
                    await LoadAccountsAsync();
                }
                else
                {
                    ShowError(result.Error.Message);
                }
            }
            else
            {
                var result = await _accountService.CreateAsync(userId, EditingAccount);
                if (result.IsSuccess)
                {
                    ShowSuccess("حساب با موفقیت ایجاد شد");
                    IsDialogOpen = false;
                    await LoadAccountsAsync();
                }
                else
                {
                    ShowError(result.Error.Message);
                }
            }
        }, "خطا در ذخیره حساب");
    }

    [RelayCommand]
    private void CancelDialog()
    {
        IsDialogOpen = false;
        ClearMessages();
    }

    [RelayCommand]
    private async Task DeleteAccountAsync(AccountDto? account)
    {
        if (account == null) return;

        var result = System.Windows.MessageBox.Show(
            $"آیا از حذف حساب «{account.Name}» مطمئن هستید؟\nتمام معاملات این حساب نیز حذف خواهند شد.",
            "تأیید حذف",
            System.Windows.MessageBoxButton.YesNo,
            System.Windows.MessageBoxImage.Warning);

        if (result == System.Windows.MessageBoxResult.Yes)
        {
            await ExecuteAsync(async () =>
            {
                var deleteResult = await _accountService.DeleteAsync(account.Id);
                if (deleteResult.IsSuccess)
                {
                    ShowSuccess("حساب با موفقیت حذف شد");
                    await LoadAccountsAsync();
                }
                else
                {
                    ShowError(deleteResult.Error.Message);
                }
            }, "خطا در حذف حساب");
        }
    }

    [RelayCommand]
    private async Task SetDefaultAsync(AccountDto? account)
    {
        if (account == null || account.IsDefault) return;

        await ExecuteAsync(async () =>
        {
            var userId = _authService.CurrentUser?.Id ?? 0;
            var result = await _accountService.SetDefaultAsync(userId, account.Id);

            if (result.IsSuccess)
            {
                ShowSuccess($"حساب «{account.Name}» به عنوان پیش‌فرض تنظیم شد");
                await LoadAccountsAsync();
            }
            else
            {
                ShowError(result.Error.Message);
            }
        }, "خطا در تنظیم حساب پیش‌فرض");
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        await LoadAccountsAsync();
    }

    #endregion

    #region Private Methods

    private async Task LoadAccountsAsync()
    {
        var userId = _authService.CurrentUser?.Id;
        if (!userId.HasValue) return;

        await ExecuteAsync(async () =>
        {
            var result = await _accountService.GetUserAccountsAsync(userId.Value);

            if (result.IsSuccess)
            {
                Accounts.Clear();
                foreach (var account in result.Value)
                {
                    Accounts.Add(account);
                }
                OnPropertyChanged(nameof(IsEmpty));
            }
            else
            {
                ShowError(result.Error.Message);
            }
        });
    }

    private bool ValidateAccount()
    {
        ClearMessages();

        if (string.IsNullOrWhiteSpace(EditingAccount.Name))
        {
            ShowError("نام حساب را وارد کنید");
            return false;
        }

        if (string.IsNullOrWhiteSpace(EditingAccount.BrokerName))
        {
            ShowError("نام بروکر را وارد کنید");
            return false;
        }

        if (EditingAccount.InitialBalance < 0)
        {
            ShowError("موجودی اولیه نمی‌تواند منفی باشد");
            return false;
        }

        return true;
    }

    private void SubscribeToEvents()
    {
        _eventBus.Subscribe<AccountChangedEvent>(async _ => await LoadAccountsAsync());
    }

    #endregion

    public override async Task InitializeAsync()
    {
        await LoadAccountsAsync();
    }
}

// =============================================================================
// پایان فایل: src/AriaJournal.Core/UI/ViewModels/AccountListViewModel.cs
// =============================================================================