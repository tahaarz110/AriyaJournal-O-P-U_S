// =============================================================================
// فایل: src/AriaJournal.Core/UI/ViewModels/TradeEntryViewModel.cs
// شماره فایل: 87
// توضیح: ViewModel ثبت و ویرایش معامله
// =============================================================================

using CommunityToolkit.Mvvm.Input;
using AriaJournal.Core.Application.DTOs;
using AriaJournal.Core.Application.Services;
using AriaJournal.Core.Domain.Enums;
using AriaJournal.Core.Domain.Interfaces.Engines;

namespace AriaJournal.Core.UI.ViewModels;

/// <summary>
/// ViewModel ثبت و ویرایش معامله
/// </summary>
public partial class TradeEntryViewModel : BaseViewModel<int?>
{
    private readonly TradeService _tradeService;
    private readonly INavigationEngine _navigationEngine;
    private readonly IStateEngine _stateEngine;
    private readonly IEventBusEngine _eventBus;

    private int? _tradeId;
    private string _symbol = string.Empty;
    private int _directionIndex;
    private string _volume = "0.01";
    private string _entryPrice = string.Empty;
    private string _exitPrice = string.Empty;
    private string _stopLoss = string.Empty;
    private string _takeProfit = string.Empty;
    private DateTime? _entryDate = DateTime.Today;
    private string _entryTimeText = DateTime.Now.ToString("HH:mm");
    private DateTime? _exitDate;
    private string _commission = "0";
    private string _swap = "0";
    private string _entryReason = string.Empty;
    private string _preTradeNotes = string.Empty;
    private string _postTradeNotes = string.Empty;
    private string _mistakes = string.Empty;
    private string _lessons = string.Empty;
    private bool _followedPlan;
    private bool _isImpulsive;
    private bool _isClosed;
    private int _executionRating;

    public TradeEntryViewModel(
        TradeService tradeService,
        INavigationEngine navigationEngine,
        IStateEngine stateEngine,
        IEventBusEngine eventBus)
    {
        _tradeService = tradeService ?? throw new ArgumentNullException(nameof(tradeService));
        _navigationEngine = navigationEngine ?? throw new ArgumentNullException(nameof(navigationEngine));
        _stateEngine = stateEngine ?? throw new ArgumentNullException(nameof(stateEngine));
        _eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));

        Title = "ثبت معامله";
    }

    #region Properties

    public string PageTitle => IsNewTrade ? "➕ ثبت معامله جدید" : "✏️ ویرایش معامله";
    public string SaveButtonText => IsNewTrade ? "ذخیره" : "بروزرسانی";
    public bool IsNewTrade => !_tradeId.HasValue;

    public string Symbol
    {
        get => _symbol;
        set => SetProperty(ref _symbol, value?.ToUpperInvariant() ?? string.Empty);
    }

    public int DirectionIndex
    {
        get => _directionIndex;
        set
        {
            if (SetProperty(ref _directionIndex, value))
            {
                OnPropertyChanged(nameof(Direction));
            }
        }
    }

    public TradeDirection Direction => DirectionIndex == 0 ? TradeDirection.Buy : TradeDirection.Sell;

    public string Volume
    {
        get => _volume;
        set => SetProperty(ref _volume, value);
    }

    public string EntryPrice
    {
        get => _entryPrice;
        set
        {
            if (SetProperty(ref _entryPrice, value))
            {
                CalculateProfitLoss();
            }
        }
    }

    public string ExitPrice
    {
        get => _exitPrice;
        set
        {
            if (SetProperty(ref _exitPrice, value))
            {
                CalculateProfitLoss();
            }
        }
    }

    public string StopLoss
    {
        get => _stopLoss;
        set => SetProperty(ref _stopLoss, value);
    }

    public string TakeProfit
    {
        get => _takeProfit;
        set => SetProperty(ref _takeProfit, value);
    }

    public DateTime? EntryDate
    {
        get => _entryDate;
        set => SetProperty(ref _entryDate, value);
    }

    public string EntryTimeText
    {
        get => _entryTimeText;
        set => SetProperty(ref _entryTimeText, value);
    }

    public DateTime? ExitDate
    {
        get => _exitDate;
        set => SetProperty(ref _exitDate, value);
    }

    public string Commission
    {
        get => _commission;
        set
        {
            if (SetProperty(ref _commission, value))
            {
                CalculateProfitLoss();
            }
        }
    }

    public string Swap
    {
        get => _swap;
        set
        {
            if (SetProperty(ref _swap, value))
            {
                CalculateProfitLoss();
            }
        }
    }

    public string EntryReason
    {
        get => _entryReason;
        set => SetProperty(ref _entryReason, value);
    }

    public string PreTradeNotes
    {
        get => _preTradeNotes;
        set => SetProperty(ref _preTradeNotes, value);
    }

    public string PostTradeNotes
    {
        get => _postTradeNotes;
        set => SetProperty(ref _postTradeNotes, value);
    }

    public string Mistakes
    {
        get => _mistakes;
        set => SetProperty(ref _mistakes, value);
    }

    public string Lessons
    {
        get => _lessons;
        set => SetProperty(ref _lessons, value);
    }

    public bool FollowedPlan
    {
        get => _followedPlan;
        set => SetProperty(ref _followedPlan, value);
    }

    public bool IsImpulsive
    {
        get => _isImpulsive;
        set => SetProperty(ref _isImpulsive, value);
    }

    public bool IsClosed
    {
        get => _isClosed;
        set => SetProperty(ref _isClosed, value);
    }

    // Rating Properties
    public bool Rating1
    {
        get => _executionRating == 1;
        set { if (value) { _executionRating = 1; OnPropertyChanged(); } }
    }

    public bool Rating2
    {
        get => _executionRating == 2;
        set { if (value) { _executionRating = 2; OnPropertyChanged(); } }
    }

    public bool Rating3
    {
        get => _executionRating == 3;
        set { if (value) { _executionRating = 3; OnPropertyChanged(); } }
    }

    public bool Rating4
    {
        get => _executionRating == 4;
        set { if (value) { _executionRating = 4; OnPropertyChanged(); } }
    }

    public bool Rating5
    {
        get => _executionRating == 5;
        set { if (value) { _executionRating = 5; OnPropertyChanged(); } }
    }

    private decimal _calculatedProfitLoss;
    public string ProfitLossDisplay => _calculatedProfitLoss != 0
        ? (_calculatedProfitLoss > 0 ? $"+{_calculatedProfitLoss:N2}" : $"{_calculatedProfitLoss:N2}")
        : "-";

    public string ProfitLossColor => _calculatedProfitLoss >= 0 ? "Green" : "Red";

    #endregion

    #region Commands

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (!ValidateForm()) return;

        await ExecuteAsync(async () =>
        {
            var accountId = _stateEngine.Get<int?>(StateKeys.CurrentAccountId);
            if (!accountId.HasValue)
            {
                ShowError("لطفاً ابتدا یک حساب انتخاب کنید");
                return;
            }

            if (IsNewTrade)
            {
                await CreateTradeAsync(accountId.Value);
            }
            else
            {
                await UpdateTradeAsync();
            }
        }, "خطا در ذخیره معامله");
    }

    [RelayCommand]
    private async Task SaveAndNewAsync()
    {
        if (!ValidateForm()) return;

        await ExecuteAsync(async () =>
        {
            var accountId = _stateEngine.Get<int?>(StateKeys.CurrentAccountId);
            if (!accountId.HasValue)
            {
                ShowError("لطفاً ابتدا یک حساب انتخاب کنید");
                return;
            }

            await CreateTradeAsync(accountId.Value);
            ClearForm();
            ShowSuccess("معامله ذخیره شد. فرم برای ثبت معامله جدید آماده است.");
        }, "خطا در ذخیره معامله");
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        await _navigationEngine.NavigateBackAsync();
    }

    [RelayCommand]
    private async Task GoBackAsync()
    {
        await _navigationEngine.NavigateBackAsync();
    }

    #endregion

    #region Private Methods

    protected override async Task OnParameterSetAsync(int? tradeId)
    {
        _tradeId = tradeId;

        if (tradeId.HasValue)
        {
            await LoadTradeAsync(tradeId.Value);
        }

        OnPropertyChanged(nameof(PageTitle));
        OnPropertyChanged(nameof(SaveButtonText));
        OnPropertyChanged(nameof(IsNewTrade));
    }

    private async Task LoadTradeAsync(int tradeId)
    {
        await ExecuteAsync(async () =>
        {
            var result = await _tradeService.GetByIdAsync(tradeId);
            if (result.IsSuccess)
            {
                var trade = result.Value;
                Symbol = trade.Symbol;
                DirectionIndex = trade.Direction == TradeDirection.Buy ? 0 : 1;
                Volume = trade.Volume.ToString();
                EntryPrice = trade.EntryPrice.ToString();
                ExitPrice = trade.ExitPrice?.ToString() ?? string.Empty;
                StopLoss = trade.StopLoss?.ToString() ?? string.Empty;
                TakeProfit = trade.TakeProfit?.ToString() ?? string.Empty;
                EntryDate = trade.EntryTime.Date;
                EntryTimeText = trade.EntryTime.ToString("HH:mm");
                ExitDate = trade.ExitTime?.Date;
                Commission = trade.Commission.ToString();
                Swap = trade.Swap.ToString();
                EntryReason = trade.EntryReason ?? string.Empty;
                PreTradeNotes = trade.PreTradeNotes ?? string.Empty;
                PostTradeNotes = trade.PostTradeNotes ?? string.Empty;
                Mistakes = trade.Mistakes ?? string.Empty;
                Lessons = trade.Lessons ?? string.Empty;
                FollowedPlan = trade.FollowedPlan ?? false;
                IsImpulsive = trade.IsImpulsive ?? false;
                IsClosed = trade.IsClosed;

                if (trade.ExecutionRating.HasValue)
                {
                    _executionRating = trade.ExecutionRating.Value;
                    OnPropertyChanged(nameof(Rating1));
                    OnPropertyChanged(nameof(Rating2));
                    OnPropertyChanged(nameof(Rating3));
                    OnPropertyChanged(nameof(Rating4));
                    OnPropertyChanged(nameof(Rating5));
                }
            }
            else
            {
                ShowError(result.Error.Message);
            }
        });
    }

    private async Task CreateTradeAsync(int accountId)
    {
        var dto = BuildCreateDto(accountId);
        var result = await _tradeService.CreateAsync(dto);

        if (result.IsSuccess)
        {
            ShowSuccess("معامله با موفقیت ثبت شد");
            await _navigationEngine.NavigateToAsync("Trades");
        }
        else
        {
            ShowError(result.Error.Message);
        }
    }

    private async Task UpdateTradeAsync()
    {
        var dto = BuildUpdateDto();
        var result = await _tradeService.UpdateAsync(dto);

        if (result.IsSuccess)
        {
            ShowSuccess("معامله با موفقیت بروزرسانی شد");
            await _navigationEngine.NavigateToAsync("Trades");
        }
        else
        {
            ShowError(result.Error.Message);
        }
    }

    private TradeCreateDto BuildCreateDto(int accountId)
    {
        return new TradeCreateDto
        {
            AccountId = accountId,
            Symbol = Symbol,
            Direction = Direction,
            Volume = ParseDecimal(Volume),
            EntryPrice = ParseDecimal(EntryPrice),
            ExitPrice = ParseNullableDecimal(ExitPrice),
            StopLoss = ParseNullableDecimal(StopLoss),
            TakeProfit = ParseNullableDecimal(TakeProfit),
            EntryTime = GetEntryDateTime(),
            ExitTime = ExitDate,
            Commission = ParseDecimal(Commission),
            Swap = ParseDecimal(Swap),
            EntryReason = EntryReason,
            PreTradeNotes = PreTradeNotes,
            PostTradeNotes = PostTradeNotes,
            Mistakes = Mistakes,
            Lessons = Lessons,
            ExecutionRating = _executionRating > 0 ? _executionRating : null,
            FollowedPlan = FollowedPlan,
            IsImpulsive = IsImpulsive
        };
    }

    private TradeUpdateDto BuildUpdateDto()
    {
        var accountId = _stateEngine.Get<int?>(StateKeys.CurrentAccountId) ?? 0;

        return new TradeUpdateDto
        {
            Id = _tradeId!.Value,
            AccountId = accountId,
            Symbol = Symbol,
            Direction = Direction,
            Volume = ParseDecimal(Volume),
            EntryPrice = ParseDecimal(EntryPrice),
            ExitPrice = ParseNullableDecimal(ExitPrice),
            StopLoss = ParseNullableDecimal(StopLoss),
            TakeProfit = ParseNullableDecimal(TakeProfit),
            EntryTime = GetEntryDateTime(),
            ExitTime = ExitDate,
            Commission = ParseDecimal(Commission),
            Swap = ParseDecimal(Swap),
            EntryReason = EntryReason,
            PreTradeNotes = PreTradeNotes,
            PostTradeNotes = PostTradeNotes,
            Mistakes = Mistakes,
            Lessons = Lessons,
            ExecutionRating = _executionRating > 0 ? _executionRating : null,
            FollowedPlan = FollowedPlan,
            IsImpulsive = IsImpulsive,
            IsClosed = IsClosed
        };
    }

    private bool ValidateForm()
    {
        ClearMessages();

        if (string.IsNullOrWhiteSpace(Symbol))
        {
            ShowError("نماد را وارد کنید");
            return false;
        }

        if (!decimal.TryParse(Volume, out var vol) || vol <= 0)
        {
            ShowError("حجم معتبر وارد کنید");
            return false;
        }

        if (!decimal.TryParse(EntryPrice, out var entry) || entry <= 0)
        {
            ShowError("قیمت ورود معتبر وارد کنید");
            return false;
        }

        if (!EntryDate.HasValue)
        {
            ShowError("تاریخ ورود را انتخاب کنید");
            return false;
        }

        return true;
    }

    private void ClearForm()
    {
        _tradeId = null;
        Symbol = string.Empty;
        DirectionIndex = 0;
        Volume = "0.01";
        EntryPrice = string.Empty;
        ExitPrice = string.Empty;
        StopLoss = string.Empty;
        TakeProfit = string.Empty;
        EntryDate = DateTime.Today;
        EntryTimeText = DateTime.Now.ToString("HH:mm");
        ExitDate = null;
        Commission = "0";
        Swap = "0";
        EntryReason = string.Empty;
        PreTradeNotes = string.Empty;
        PostTradeNotes = string.Empty;
        Mistakes = string.Empty;
        Lessons = string.Empty;
        FollowedPlan = false;
        IsImpulsive = false;
        IsClosed = false;
        _executionRating = 0;
        _calculatedProfitLoss = 0;

        OnPropertyChanged(nameof(PageTitle));
        OnPropertyChanged(nameof(SaveButtonText));
        OnPropertyChanged(nameof(IsNewTrade));
        OnPropertyChanged(nameof(ProfitLossDisplay));
        OnPropertyChanged(nameof(Rating1));
        OnPropertyChanged(nameof(Rating2));
        OnPropertyChanged(nameof(Rating3));
        OnPropertyChanged(nameof(Rating4));
        OnPropertyChanged(nameof(Rating5));
    }

    private void CalculateProfitLoss()
    {
        if (!decimal.TryParse(EntryPrice, out var entry) ||
            !decimal.TryParse(ExitPrice, out var exit) ||
            !decimal.TryParse(Volume, out var vol))
        {
            _calculatedProfitLoss = 0;
            OnPropertyChanged(nameof(ProfitLossDisplay));
            OnPropertyChanged(nameof(ProfitLossColor));
            return;
        }

        var priceDiff = Direction == TradeDirection.Buy ? exit - entry : entry - exit;
        var commission = ParseDecimal(Commission);
        var swap = ParseDecimal(Swap);

        // محاسبه ساده
        _calculatedProfitLoss = (priceDiff * vol * 100000) - commission - swap;

        OnPropertyChanged(nameof(ProfitLossDisplay));
        OnPropertyChanged(nameof(ProfitLossColor));
    }

    private DateTime GetEntryDateTime()
    {
        var date = EntryDate ?? DateTime.Today;
        if (TimeSpan.TryParse(EntryTimeText, out var time))
        {
            return date.Add(time);
        }
        return date;
    }

    private decimal ParseDecimal(string value)
    {
        return decimal.TryParse(value, out var result) ? result : 0;
    }

    private decimal? ParseNullableDecimal(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        return decimal.TryParse(value, out var result) ? result : null;
    }

    #endregion
}

// =============================================================================
// پایان فایل: src/AriaJournal.Core/UI/ViewModels/TradeEntryViewModel.cs
// =============================================================================