// =============================================================================
// فایل: src/AriaJournal.Core/Application/Services/AccountService.cs
// شماره فایل: 70
// توضیح: سرویس مدیریت حساب‌های معاملاتی
// =============================================================================

using AriaJournal.Core.Application.DTOs;
using AriaJournal.Core.Application.Validators;
using AriaJournal.Core.Domain.Common;
using AriaJournal.Core.Domain.Entities;
using AriaJournal.Core.Domain.Interfaces;
using AriaJournal.Core.Domain.Interfaces.Engines;

namespace AriaJournal.Core.Application.Services;

/// <summary>
/// سرویس مدیریت حساب‌های معاملاتی
/// </summary>
public class AccountService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEventBusEngine _eventBus;
    private readonly IStateEngine _stateEngine;
    private readonly AccountCreateValidator _createValidator;

    public AccountService(
        IUnitOfWork unitOfWork,
        IEventBusEngine eventBus,
        IStateEngine stateEngine)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
        _stateEngine = stateEngine ?? throw new ArgumentNullException(nameof(stateEngine));
        _createValidator = new AccountCreateValidator();
    }

    /// <summary>
    /// دریافت همه حساب‌های کاربر
    /// </summary>
    public async Task<Result<List<AccountDto>>> GetUserAccountsAsync(int userId)
    {
        try
        {
            var accountRepo = _unitOfWork.Repository<Account>();
            var tradeRepo = _unitOfWork.Repository<Trade>();

            var accounts = await accountRepo.FindAsync(a => a.UserId == userId && a.IsActive);

            var result = new List<AccountDto>();

            foreach (var account in accounts)
            {
                var trades = await tradeRepo.FindAsync(t => t.AccountId == account.Id && !t.IsDeleted);
                var tradesList = trades.ToList();

                var dto = MapToDto(account);
                dto.TradesCount = tradesList.Count;
                dto.TotalProfitLoss = tradesList.Where(t => t.ProfitLoss.HasValue).Sum(t => t.ProfitLoss!.Value);
                
                var closedTrades = tradesList.Where(t => t.IsClosed && t.ProfitLoss.HasValue).ToList();
                if (closedTrades.Any())
                {
                    dto.WinRate = (decimal)closedTrades.Count(t => t.ProfitLoss > 0) / closedTrades.Count * 100;
                }

                // بروزرسانی موجودی فعلی
                dto.CurrentBalance = account.InitialBalance + dto.TotalProfitLoss;

                result.Add(dto);
            }

            return Result.Success(result.OrderByDescending(a => a.IsDefault).ThenBy(a => a.Name).ToList());
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"خطا در دریافت حساب‌ها: {ex.Message}");
            return Result.Failure<List<AccountDto>>(Error.Internal("خطا در دریافت لیست حساب‌ها"));
        }
    }

    /// <summary>
    /// دریافت حساب با شناسه
    /// </summary>
    public async Task<Result<AccountDto>> GetByIdAsync(int accountId)
    {
        try
        {
            var accountRepo = _unitOfWork.Repository<Account>();
            var account = await accountRepo.GetByIdAsync(accountId);

            if (account == null)
            {
                return Result.Failure<AccountDto>(Error.AccountNotFound);
            }

            return Result.Success(MapToDto(account));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"خطا در دریافت حساب: {ex.Message}");
            return Result.Failure<AccountDto>(Error.Internal("خطا در دریافت اطلاعات حساب"));
        }
    }

    /// <summary>
    /// ایجاد حساب جدید
    /// </summary>
    public async Task<Result<AccountDto>> CreateAsync(int userId, AccountCreateDto dto)
    {
        // اعتبارسنجی
        var validationResult = await _createValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("\n", validationResult.Errors.Select(e => e.ErrorMessage));
            return Result.Failure<AccountDto>(Error.Validation(errors));
        }

        try
        {
            var accountRepo = _unitOfWork.Repository<Account>();

            // اگر پیش‌فرض است، بقیه را غیرپیش‌فرض کن
            if (dto.IsDefault)
            {
                var existingDefaults = await accountRepo.FindAsync(a => a.UserId == userId && a.IsDefault);
                foreach (var existing in existingDefaults)
                {
                    existing.IsDefault = false;
                    accountRepo.Update(existing);
                }
            }

            var account = new Account
            {
                UserId = userId,
                Name = dto.Name,
                Type = dto.Type,
                BrokerName = dto.BrokerName,
                AccountNumber = dto.AccountNumber,
                Server = dto.Server,
                InitialBalance = dto.InitialBalance,
                CurrentBalance = dto.InitialBalance,
                Currency = dto.Currency,
                Leverage = dto.Leverage,
                Description = dto.Description,
                IsDefault = dto.IsDefault,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            await accountRepo.AddAsync(account);
            await _unitOfWork.SaveChangesAsync();

            _eventBus.Publish(new AccountChangedEvent(account.Id, "Created"));

            return Result.Success(MapToDto(account));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"خطا در ایجاد حساب: {ex.Message}");
            return Result.Failure<AccountDto>(Error.SaveFailed);
        }
    }

    /// <summary>
    /// ویرایش حساب
    /// </summary>
    public async Task<Result<AccountDto>> UpdateAsync(AccountUpdateDto dto)
    {
        try
        {
            var accountRepo = _unitOfWork.Repository<Account>();
            var account = await accountRepo.GetByIdAsync(dto.Id);

            if (account == null)
            {
                return Result.Failure<AccountDto>(Error.AccountNotFound);
            }

            // اگر پیش‌فرض شده، بقیه را غیرپیش‌فرض کن
            if (dto.IsDefault && !account.IsDefault)
            {
                var existingDefaults = await accountRepo.FindAsync(a => 
                    a.UserId == account.UserId && a.IsDefault && a.Id != dto.Id);
                foreach (var existing in existingDefaults)
                {
                    existing.IsDefault = false;
                    accountRepo.Update(existing);
                }
            }

            account.Name = dto.Name;
            account.Type = dto.Type;
            account.BrokerName = dto.BrokerName;
            account.AccountNumber = dto.AccountNumber;
            account.Server = dto.Server;
            account.InitialBalance = dto.InitialBalance;
            account.Currency = dto.Currency;
            account.Leverage = dto.Leverage;
            account.Description = dto.Description;
            account.IsDefault = dto.IsDefault;
            account.IsActive = dto.IsActive;
            account.UpdatedAt = DateTime.Now;

            accountRepo.Update(account);
            await _unitOfWork.SaveChangesAsync();

            _eventBus.Publish(new AccountChangedEvent(account.Id, "Updated"));

            return Result.Success(MapToDto(account));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"خطا در ویرایش حساب: {ex.Message}");
            return Result.Failure<AccountDto>(Error.SaveFailed);
        }
    }

    /// <summary>
    /// حذف حساب (غیرفعال کردن)
    /// </summary>
    public async Task<Result<bool>> DeleteAsync(int accountId)
    {
        try
        {
            var accountRepo = _unitOfWork.Repository<Account>();
            var account = await accountRepo.GetByIdAsync(accountId);

            if (account == null)
            {
                return Result.Failure<bool>(Error.AccountNotFound);
            }

            account.IsActive = false;
            account.UpdatedAt = DateTime.Now;

            accountRepo.Update(account);
            await _unitOfWork.SaveChangesAsync();

            _eventBus.Publish(new AccountChangedEvent(accountId, "Deleted"));

            return Result.Success(true);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"خطا در حذف حساب: {ex.Message}");
            return Result.Failure<bool>(Error.DeleteFailed);
        }
    }

    /// <summary>
    /// تنظیم حساب پیش‌فرض
    /// </summary>
    public async Task<Result<bool>> SetDefaultAsync(int userId, int accountId)
    {
        try
        {
            var accountRepo = _unitOfWork.Repository<Account>();

            // غیرفعال کردن پیش‌فرض قبلی
            var existingDefaults = await accountRepo.FindAsync(a => a.UserId == userId && a.IsDefault);
            foreach (var existing in existingDefaults)
            {
                existing.IsDefault = false;
                accountRepo.Update(existing);
            }

            // تنظیم پیش‌فرض جدید
            var account = await accountRepo.GetByIdAsync(accountId);
            if (account == null)
            {
                return Result.Failure<bool>(Error.AccountNotFound);
            }

            account.IsDefault = true;
            accountRepo.Update(account);

            await _unitOfWork.SaveChangesAsync();

            _stateEngine.Set(StateKeys.CurrentAccountId, accountId);
            _eventBus.Publish(new AccountSelectedEvent(accountId));

            return Result.Success(true);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"خطا در تنظیم حساب پیش‌فرض: {ex.Message}");
            return Result.Failure<bool>(Error.SaveFailed);
        }
    }

    /// <summary>
    /// دریافت حساب پیش‌فرض
    /// </summary>
    public async Task<Result<AccountDto?>> GetDefaultAsync(int userId)
    {
        try
        {
            var accountRepo = _unitOfWork.Repository<Account>();
            var account = await accountRepo.FirstOrDefaultAsync(a => 
                a.UserId == userId && a.IsDefault && a.IsActive);

            if (account == null)
            {
                // اگر پیش‌فرض نداشت، اولین حساب فعال را برگردان
                account = await accountRepo.FirstOrDefaultAsync(a => a.UserId == userId && a.IsActive);
            }

            return Result.Success(account != null ? MapToDto(account) : null);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"خطا در دریافت حساب پیش‌فرض: {ex.Message}");
            return Result.Failure<AccountDto?>(Error.Internal("خطا در دریافت حساب پیش‌فرض"));
        }
    }

    /// <summary>
    /// دریافت خلاصه حساب‌ها برای ComboBox
    /// </summary>
    public async Task<Result<List<AccountSummaryDto>>> GetAccountSummariesAsync(int userId)
    {
        try
        {
            var accountRepo = _unitOfWork.Repository<Account>();
            var accounts = await accountRepo.FindAsync(a => a.UserId == userId && a.IsActive);

            var result = accounts.Select(a => new AccountSummaryDto
            {
                Id = a.Id,
                Name = a.Name,
                BrokerName = a.BrokerName,
                TypeDisplayName = a.Type.ToString(),
                CurrentBalance = a.CurrentBalance,
                Currency = a.Currency,
                IsDefault = a.IsDefault,
                IsActive = a.IsActive
            }).OrderByDescending(a => a.IsDefault).ThenBy(a => a.Name).ToList();

            return Result.Success(result);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"خطا در دریافت خلاصه حساب‌ها: {ex.Message}");
            return Result.Failure<List<AccountSummaryDto>>(Error.Internal("خطا در دریافت لیست حساب‌ها"));
        }
    }

    #region Private Methods

    private static AccountDto MapToDto(Account account)
    {
        return new AccountDto
        {
            Id = account.Id,
            Name = account.Name,
            Type = account.Type,
            BrokerName = account.BrokerName,
            AccountNumber = account.AccountNumber,
            InitialBalance = account.InitialBalance,
            CurrentBalance = account.CurrentBalance,
            Currency = account.Currency,
            Leverage = account.Leverage,
            Description = account.Description,
            IsActive = account.IsActive,
            IsDefault = account.IsDefault,
            CreatedAt = account.CreatedAt
        };
    }

    #endregion
}

// =============================================================================
// پایان فایل: src/AriaJournal.Core/Application/Services/AccountService.cs
// =============================================================================