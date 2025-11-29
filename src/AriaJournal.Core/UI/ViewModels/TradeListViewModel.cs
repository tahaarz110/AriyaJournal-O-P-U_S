// =============================================================================
// فایل: src/AriaJournal.Core/UI/ViewModels/TradeListViewModel.cs
// شماره فایل: 84
// توضیح: ViewModel لیست معاملات
// =============================================================================

using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using AriaJournal.Core.Application.DTOs;
using AriaJournal.Core.Application.Services;
using AriaJournal.Core.Domain.Interfaces.Engines;

namespace AriaJournal.Core.UI.ViewModels;

/// <summary>
/// ViewModel لیست معاملات
/// </summary>
public partial class TradeListViewModel : BaseViewModel
{
    private readonly TradeService _tradeService;
    private readonly INavigationEngine _navigationEngine;
    private readonly IStateEngine _stateEngine;
    private readonly IEventBusEngine _eventBus;

    private ObservableCollection<TradeDto> _trades;
    private TradeDto? _selectedTrade;
    private ObservableCollection<string> _symbols;
    private string? _selectedSymbol;
    private string _searchText = string.Empty;
    private DateTime? _fromDate;
    private DateTime? _toDate;
    private int _currentPage = 1;
    private int _totalPages = 1;
    private int _totalCount;
    private int _winCount;
    private int _lossCount;
    private decimal _winRate;
    private decimal _totalProfitLoss;

    public TradeListViewModel(
        TradeService tradeService,
        INavigationEngine navigationEngine,
        IStateEngine stateEngine,
        IEventBusEngine eventBus)
    {
        _tradeService = tradeService ?? throw new ArgumentNullException(nameof(tradeService));
        _navigationEngine = navigationEngine ?? throw new ArgumentNullException(nameof(navigationEngine));
        _stateEngine = stateEngine ?? throw new ArgumentNullException(nameof(stateEngine));
        _eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));

        _trades = new ObservableCollection<TradeDto>();
        _symbols = new ObservableCollection<string> { "همه" };

        Title = "معاملات";

        SubscribeToEvents();
    }

    #region Properties

    public ObservableCollection<TradeDto> Trades
    {
        get => _trades;
        set => SetProperty(ref _trades, value);
    }

    public TradeDto? SelectedTrade
    {
        get => _selectedTrade;
        set => SetProperty(ref _selectedTrade, value);
    }

    public ObservableCollection<string> Symbols
    {
        get => _symbols;
        set => SetProperty(ref _symbols, value);
    }

    public string? SelectedSymbol
    {
        get => _selectedSymbol;
        set => SetProperty(ref _selectedSymbol, value);
    }

    public string SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
    }

    public DateTime? FromDate
    {
        get => _fromDate;
        set => SetProperty(ref _fromDate, value);
    }

    public DateTime? ToDate
    {
        get => _toDate;
        set => SetProperty(ref _toDate, value);
    }

    public int CurrentPage
    {
        get => _currentPage;
        set => SetProperty(ref _currentPage, value);
    }

    public int TotalPages
    {
        get => _totalPages;
        set => SetProperty(ref _totalPages, value);
    }

    public int TotalCount
    {
        get => _totalCount;
        set => SetProperty(ref _totalCount, value);
    }

    public int WinCount
    {
        get => _winCount;
        set => SetProperty(ref _winCount, value);
    }

    public int LossCount
    {
        get => _lossCount;
        set => SetProperty(ref _lossCount, value);
    }

    public decimal WinRate
    {
        get => _winRate;
        set => SetProperty(ref _winRate, value);
    }

    public decimal TotalProfitLoss
    {
        get => _totalProfitLoss;
        set => SetProperty(ref _totalProfitLoss, value);
    }

    public bool HasPreviousPage => CurrentPage > 1;
    public bool HasNextPage => CurrentPage < TotalPages;
    public bool IsEmpty => !IsBusy && TotalCount == 0;

    public string SummaryText => TotalCount > 0
        ? $"مجموع سود/زیان: {(TotalProfitLoss >= 0 ? "+" : "")}{TotalProfitLoss:N2} | نرخ برد: {WinRate:N1}%"
        : "معامله‌ای ثبت نشده است";

    #endregion

    #region Commands

    [RelayCommand]
    private async Task RefreshAsync()
    {
        await LoadTradesAsync();
    }

    [RelayCommand]
    private async Task NewTradeAsync()
    {
        await _navigationEngine.NavigateToAsync("TradeEntry");
    }

    [RelayCommand]
    private async Task EditTradeAsync(TradeDto? trade)
    {
        if (trade == null) return;
        await _navigationEngine.NavigateToAsync("TradeEntry", trade.Id);
    }

    [RelayCommand]
    private async Task DeleteTradeAsync(TradeDto? trade)
    {
        if (trade == null) return;

        var result = System.Windows.MessageBox.Show(
            $"آیا از حذف معامله {trade.Symbol} مطمئن هستید؟",
            "تأیید حذف",
            System.Windows.MessageBoxButton.YesNo,
            System.Windows.MessageBoxImage.Question);

        if (result == System.Windows.MessageBoxResult.Yes)
        {
            await ExecuteAsync(async () =>
            {
                var deleteResult = await _tradeService.DeleteAsync(trade.Id);
                if (deleteResult.IsSuccess)
                {
                    ShowSuccess("معامله با موفقیت حذف شد");
                    await LoadTradesAsync();
                }
                else
                {
                    ShowError(deleteResult.Error.Message);
                }
            });
        }
    }

    [RelayCommand]
    private async Task ApplyFilterAsync()
    {
        CurrentPage = 1;
        await LoadTradesAsync();
    }

    [RelayCommand]
    private async Task ClearFilterAsync()
    {
        SearchText = string.Empty;
        SelectedSymbol = "همه";
        FromDate = null;
        ToDate = null;
        CurrentPage = 1;
        await LoadTradesAsync();
    }

    [RelayCommand]
    private async Task PreviousPageAsync()
    {
        if (HasPreviousPage)
        {
            CurrentPage--;
            await LoadTradesAsync();
        }
    }

    [RelayCommand]
    private async Task NextPageAsync()
    {
        if (HasNextPage)
        {
            CurrentPage++;
            await LoadTradesAsync();
        }
    }

    #endregion

    #region Private Methods

    private async Task LoadTradesAsync()
    {
        var accountId = _stateEngine.Get<int?>(StateKeys.CurrentAccountId);
        if (!accountId.HasValue) return;

        await ExecuteAsync(async () =>
        {
            var filter = new TradeFilterDto
            {
                AccountId = accountId.Value,
                Symbol = SelectedSymbol != "همه" ? SelectedSymbol : null,
                SearchText = SearchText,
                FromDate = FromDate,
                ToDate = ToDate,
                PageNumber = CurrentPage,
                PageSize = 50
            };

            var result = await _tradeService.GetTradesAsync(filter);

            if (result.IsSuccess)
            {
                Trades.Clear();
                foreach (var trade in result.Value.Items)
                {
                    Trades.Add(trade);
                }

                TotalCount = result.Value.TotalCount;
                TotalPages = result.Value.TotalPages;
                WinCount = result.Value.WinCount;
                LossCount = result.Value.LossCount;
                TotalProfitLoss = result.Value.TotalProfitLoss;
                WinRate = result.Value.WinRate;

                OnPropertyChanged(nameof(HasPreviousPage));
                OnPropertyChanged(nameof(HasNextPage));
                OnPropertyChanged(nameof(IsEmpty));
                OnPropertyChanged(nameof(SummaryText));
            }
            else
            {
                ShowError(result.Error.Message);
            }
        });
    }

    private async Task LoadSymbolsAsync()
    {
        var accountId = _stateEngine.Get<int?>(StateKeys.CurrentAccountId);
        if (!accountId.HasValue) return;

        var result = await _tradeService.GetUsedSymbolsAsync(accountId.Value);
        if (result.IsSuccess)
        {
            Symbols.Clear();
            Symbols.Add("همه");
            foreach (var symbol in result.Value)
            {
                Symbols.Add(symbol);
            }
        }
    }

    private void SubscribeToEvents()
    {
        _eventBus.Subscribe<TradeCreatedEvent>(async _ => await LoadTradesAsync());
        _eventBus.Subscribe<TradeUpdatedEvent>(async _ => await LoadTradesAsync());
        _eventBus.Subscribe<TradeDeletedEvent>(async _ => await LoadTradesAsync());
        _eventBus.Subscribe<AccountSelectedEvent>(async _ =>
        {
            CurrentPage = 1;
            await LoadSymbolsAsync();
            await LoadTradesAsync();
        });
    }

    #endregion

    public override async Task InitializeAsync()
    {
        await LoadSymbolsAsync();
        await LoadTradesAsync();
    }
}

// =============================================================================
// پایان فایل: src/AriaJournal.Core/UI/ViewModels/TradeListViewModel.cs
// =============================================================================