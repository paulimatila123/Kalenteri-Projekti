
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Media;
using Kalenteri.App.Services;
using Kalenteri.App.Settings;
using Kalenteri.Application.Calendar.Fit;
using Kalenteri.Application.DTOs;
using Kalenteri.Application.Services;
using Kalenteri.Core.Models;

namespace Kalenteri.App.ViewModels;

public sealed class CalendarViewModel : INotifyPropertyChanged
{
    private readonly CalendarWeekService _calendarWeekService;
    private readonly CalendarDataService _calendarDataService;

    private readonly CalendarUserSettingsService _userSettingsService;
    private readonly CalendarUserSettings _userSettings;

    private readonly FitCalendarLayoutPlanner _fitCalendarLayoutPlanner = new();

    private DateTime _selectedDate;
    private DateTime _currentWeekStart;
    private CalendarDataDto? _calendarData;
    private DateTime? _calendarDataWeekStart;
    private bool _isLoading;
    private string? _errorMessage;
    private int _loadRequestId;
    private bool _fitCalendarToView;

    private bool _hasRestoredResourceSelections;

    private IReadOnlyList<CalendarDayViewModel>? _calendarDays;
    private IReadOnlyList<IReadOnlyList<CalendarDayViewModel>>? _fitCalendarDayRows;
    private FitCalendarLayout? _fitLayout;

    private readonly Dictionary<DateTime, CalendarDataDto> _weekCache = new();
    private readonly Dictionary<string, Brush> _poolColors = new();

    // Uimahallien haluttu järjestys.
    private static readonly List<string> HallOrder =
    [
        "Linnanmaa",
        "Raatti",
        "Jatuli"
    ];

    // Kaikki altaat uimahallien ja altaiden mukaisessa järjestyksessä.
    private IReadOnlyList<SwimmingPool> _orderedPools = Array.Empty<SwimmingPool>();

    public event PropertyChangedEventHandler? PropertyChanged;

    public DateTime SelectedDate
    {
        get => _selectedDate;
        set
        {
            if (_selectedDate == value)
                return;

            _selectedDate = value;
            OnPropertyChanged();

            UpdateWeek(value);
        }
    }

    public DateTime CurrentWeekStart
    {
        get => _currentWeekStart;
        private set
        {
            if (_currentWeekStart == value)
                return;

            _currentWeekStart = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(WeekDays));
            OnPropertyChanged(nameof(WeekTitle));
            InvalidateCalendarLayout();
            OnPropertyChanged(nameof(ShowCalendar));
        }
    }

    public IReadOnlyList<DateTime> WeekDays => _calendarWeekService.GetWeekDays(CurrentWeekStart);

    public IReadOnlyList<CalendarDayViewModel> CalendarDays
    {
        get
        {
            EnsureCalendarLayout();
            return _calendarDays!;
        }
    }

    public IReadOnlyList<IReadOnlyList<CalendarDayViewModel>> FitCalendarDayRows
    {
        get
        {
            EnsureCalendarLayout();
            return _fitCalendarDayRows!;
        }
    }

    public FitCalendarLayout? FitLayout
    {
        get
        {
            EnsureCalendarLayout();
            return _fitLayout;
        }
    }

    public IReadOnlyList<CalendarLegendItem> ReservationCategoryLegend => ReservationCategoryPalette.Items;

    public ObservableCollection<CalendarPoolSelectionViewModel> PoolSelections { get; } = new();

    public ObservableCollection<CalendarHallSelectionViewModel> HallSelections { get; } = new();

    public string WeekTitle => $"{WeekDays[0]:d.M.} – {WeekDays[6]:d.M.yyyy}";

    public CalendarDataDto? CalendarData
    {
        get => _calendarData;
        private set
        {
            _calendarData = value;

            UpdateOrderedPools(value);
            UpdatePoolColors();
            UpdatePoolSelections(value);

            OnPropertyChanged();
            InvalidateCalendarLayout();
            OnPropertyChanged(nameof(ShowCalendar));
        }
    }

    public DateTime? CalendarDataWeekStart
    {
        get => _calendarDataWeekStart;
        private set
        {
            if (_calendarDataWeekStart == value)
                return;

            _calendarDataWeekStart = value;

            OnPropertyChanged();
            OnPropertyChanged(nameof(ShowCalendar));
        }
    }

    public bool IsLoading
    {
        get => _isLoading;
        private set
        {
            if (_isLoading == value)
                return;

            _isLoading = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(ShowCalendar));
        }
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        private set
        {
            if (_errorMessage == value)
                return;

            _errorMessage = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(ShowCalendar));
        }
    }

    // Kalenteri näytetään vain, kun tiedot on haettu onnistuneesti.
    public bool ShowCalendar => CalendarData is not null && CalendarDataWeekStart == CurrentWeekStart;

    public ICommand PreviousWeekCommand { get; }
    public ICommand NextWeekCommand { get; }
    public ICommand CurrentWeekCommand { get; }
    public ICommand RefreshCommand { get; }

    // Kertoo, sovitetaanko koko kalenteri käytettävissä olevaan tilaan.
    public bool FitCalendarToView
    {
        get => _fitCalendarToView;
        set
        {
            if (_fitCalendarToView == value)
                return;

            _fitCalendarToView = value;
            OnPropertyChanged();

            SaveUserSettings();
        }
    }

    public CalendarViewModel(
        CalendarWeekService calendarWeekService,
        CalendarDataService calendarDataService,
        CalendarUserSettingsService userSettingsService)
    {
        _calendarWeekService = calendarWeekService;
        _calendarDataService = calendarDataService;

        _userSettingsService = userSettingsService;
        _userSettings = _userSettingsService.Load();

        _fitCalendarToView = _userSettings.FitCalendarToView;

        _selectedDate = DateTime.Today;
        _currentWeekStart = _calendarWeekService.GetMonday(_selectedDate);

        PreviousWeekCommand = new RelayCommand(() => SelectedDate = CurrentWeekStart.AddDays(-7));

        NextWeekCommand = new RelayCommand(() => SelectedDate = CurrentWeekStart.AddDays(7));

        CurrentWeekCommand = new RelayCommand(() => SelectedDate = DateTime.Today);

        RefreshCommand = new RelayCommand(() =>
        {
            if (!IsLoading)
            {
                _ = LoadWeekDataAsync(debounce: false, forceRefresh: true);
            }
        });

        _ = LoadWeekDataAsync(debounce: false);
    }

    private static FitCalendarLayoutSettings CreateFitCalendarLayoutSettings()
    {
        return new FitCalendarLayoutSettings(
            AvailableWidth: 1920,
            AvailableHeight: 1080,

            ResourceWidth: CalendarPoolViewModel.ResourceWidth,
            TimelineHeight: CalendarReservationViewModel.TimelineHeight,
            TimeRulerWidth: 55,

            DayHeaderHeight: 58,
            PoolHeaderHeight: 28,
            ResourceHeaderHeight: 36,

            DayCardMargin: 3,
            DayCardPadding: 8,
            DayCardBorderThickness: 1,

            PoolGroupMargin: 2,
            PoolGroupBorderThickness: 1,

            PoolRowTopMargin: 3,
            PoolRowBottomMargin: 6,
            TimelineTopMargin: 3,

            MaxPoolRows: 3);
    }

    private void InvalidateCalendarLayout()
    {
        _calendarDays = null;
        _fitCalendarDayRows = null;
        _fitLayout = null;

        OnPropertyChanged(nameof(CalendarDays));
        OnPropertyChanged(nameof(FitCalendarDayRows));
        OnPropertyChanged(nameof(FitLayout));
    }

    private void UpdateOrderedPools(CalendarDataDto? data)
    {
        if (data is null)
        {
            _orderedPools = Array.Empty<SwimmingPool>();
            return;
        }

        _orderedPools = data.SwimmingPools
            .OrderBy(pool =>
            {
                var hallName = data.SwimmingHalls
                    .FirstOrDefault(h => h.Id == pool.SwimmingHallId)?.Name;

                int index = hallName is null
                    ? -1
                    : HallOrder.IndexOf(hallName);

                return index == -1 ? int.MaxValue : index;
            })
            .ThenBy(pool =>
                data.SwimmingHalls
                    .FirstOrDefault(h => h.Id == pool.SwimmingHallId)?.Name)
            .ThenBy(pool => pool.Name)
            .ToList();
    }

    private void UpdatePoolColors()
    {
        _poolColors.Clear();

        for (int i = 0; i < _orderedPools.Count; i++)
        {
            _poolColors[_orderedPools[i].Id] = PoolColorPalette.GetColor(_orderedPools[i].Id);
        }
    }

    private void UpdatePoolSelections(CalendarDataDto? data)
    {
        // Säilytetään aiemmin valittujen resurssien valintatilat.
        var previousSelections = PoolSelections
            .SelectMany(pool => pool.Resources)
            .ToDictionary(resource => resource.ResourceId, resource => resource.IsSelected);

        // Poistetaan vanhojen valintojen tapahtumakuuntelijat.
        foreach (var selection in PoolSelections)
        {
            selection.PropertyChanged -= PoolSelection_PropertyChanged;
        }

        PoolSelections.Clear();
        HallSelections.Clear();

        if (data is null)
            return;

        // Luodaan allaskohtaiset valinnat yhteisessä järjestyksessä.
        foreach (var pool in _orderedPools)
        {
            var hall = data.SwimmingHalls
                .FirstOrDefault(h => h.Id == pool.SwimmingHallId);

            var resources = data.PoolResources
                .Where(resource => resource.SwimmingPoolId == pool.Id)
                .ToList();

            var selection = new CalendarPoolSelectionViewModel(pool, hall?.Name ?? "Tuntematon uimahalli", resources);

            // Säilytetään aiemmin tehtyjen resurssivalintojen tilat.
            foreach (var resourceSelection in selection.Resources)
            {
                if (previousSelections.TryGetValue(resourceSelection.ResourceId, out var wasSelected))
                {
                    resourceSelection.IsSelected = wasSelected;
                }
                // Ensimmäisellä latauskerralla palautetaan tallennetut valinnat.
                else if (!_hasRestoredResourceSelections &&
                         _userSettings.SelectedResourceIds is not null)
                {
                    resourceSelection.IsSelected = _userSettings.SelectedResourceIds.Contains(resourceSelection.ResourceId);
                }
            }

            selection.PropertyChanged += PoolSelection_PropertyChanged;

            PoolSelections.Add(selection);
        }

        // Ryhmitellään altaat haluttuun uimahallijärjestykseen.
        foreach (var hall in data.SwimmingHalls
                     .OrderBy(hall =>
                     {
                         int index = HallOrder.IndexOf(hall.Name);
                         return index == -1 ? int.MaxValue : index;
                     })
                     .ThenBy(hall => hall.Name))
        {
            var hallPools = PoolSelections
                .Where(pool => pool.SwimmingHallId == hall.Id)
                .ToList();

            var hallSelection = new CalendarHallSelectionViewModel(hall.Id, hall.Name, hallPools);

            HallSelections.Add(hallSelection);
        }

        // Tallennettujen resurssivalintojen palautus on nyt tehty.
        _hasRestoredResourceSelections = true;
    }

    private void PoolSelection_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CalendarPoolSelectionViewModel.IsSelected))
        {
            InvalidateCalendarLayout();
            SaveUserSettings();
        }
    }

    private void SaveUserSettings()
    {
        // Resurssivalintoja ei tallenneta ennen niiden ensimmäistä palautusta.
        if (_hasRestoredResourceSelections)
        {
            _userSettings.SelectedResourceIds = PoolSelections
                .SelectMany(pool => pool.Resources)
                .Where(resource => resource.IsSelected)
                .Select(resource => resource.ResourceId)
                .ToList();
        }

        _userSettings.FitCalendarToView = FitCalendarToView;

        _userSettingsService.Save(_userSettings);
    }

    private void UpdateWeek(DateTime date)
    {
        var newWeekStart = _calendarWeekService.GetMonday(date);

        if (newWeekStart == CurrentWeekStart)
            return;

        CurrentWeekStart = newWeekStart;

        _ = LoadWeekDataAsync();
    }

    private async Task LoadWeekDataAsync(bool debounce = true, bool forceRefresh = false)
    {
        int requestId = ++_loadRequestId;

        IsLoading = true;
        ErrorMessage = null;

        var weekStart = CurrentWeekStart;
        var endDate = weekStart.AddDays(7);

        if (debounce)
        {
            await Task.Delay(500);

            if (requestId != _loadRequestId)
                return;
        }

        try
        {
            // Käytetään välimuistia, jos viikko löytyy sieltä,
            // eikä käyttäjä ole pyytänyt pakotettua päivitystä.
            if (!forceRefresh && _weekCache.TryGetValue(weekStart, out var cachedData))
            {
                if (requestId != _loadRequestId)
                    return;

                CalendarData = cachedData;
                CalendarDataWeekStart = weekStart;

                return;
            }

            // Haetaan tiedot Timmi-palvelusta.
            var data = await _calendarDataService.GetCalendarDataAsync(weekStart, endDate);

            // Onnistunut tulos tallennetaan välimuistiin,
            // vaikka käyttäjä olisi jo siirtynyt toiselle viikolle.
            _weekCache[weekStart] = data;

            if (requestId != _loadRequestId)
                return;

            CalendarData = data;
            CalendarDataWeekStart = weekStart;
        }
        catch (Exception ex)
        {
            if (requestId == _loadRequestId)
            {
                ErrorMessage = $"Viikon tietojen hakeminen epäonnistui: {ex.Message}";
            }
        }
        finally
        {
            if (requestId == _loadRequestId)
            {
                IsLoading = false;
            }
        }
    }

    private void EnsureCalendarLayout()
    {
        if (_calendarDays is not null)
            return;

        if (CalendarData is null)
        {
            _calendarDays = Array.Empty<CalendarDayViewModel>();
            _fitCalendarDayRows = Array.Empty<IReadOnlyList<CalendarDayViewModel>>();
            _fitLayout = null;

            return;
        }

        var dailyPools = new List<(DateTime Date, IReadOnlyList<CalendarPoolViewModel> Pools)>();

        foreach (var day in WeekDays)
        {
            var dayStart = day.Date;
            var dayEnd = dayStart.AddDays(1);

            var pools = _orderedPools
                .Select(pool =>
                {
                    var poolSelection = PoolSelections
                        .FirstOrDefault(selection => selection.PoolId == pool.Id);

                    if (poolSelection is null)
                        return null;

                    var selectedResources = poolSelection.Resources
                        .Where(resource => resource.IsSelected)
                        .ToList();

                    if (selectedResources.Count == 0)
                        return null;

                    var hallName = CalendarData.SwimmingHalls
                        .First(hall => hall.Id == pool.SwimmingHallId)
                        .Name;

                    var resources = selectedResources
                        .Select(resourceSelection =>
                        {
                            var resource = CalendarData.PoolResources
                                .First(resource =>
                                    resource.Id == resourceSelection.ResourceId);

                            var reservations = CalendarData.Reservations
                                .Where(reservation =>
                                    reservation.PoolResourceId == resource.Id &&
                                    reservation.StartTime < dayEnd &&
                                    reservation.EndTime > dayStart);

                            return new CalendarResourceViewModel(resource, reservations);
                        })
                        .ToList();

                    return new CalendarPoolViewModel(pool, hallName, _poolColors[pool.Id], resources);
                })
                .Where(pool => pool is not null)
                .Select(pool => pool!)
                .ToList();

            dailyPools.Add((day, pools));
        }

        // Suunnitellaan koko viikon asettelu yhdellä kertaa.
        var selectedPools = dailyPools[0].Pools;

        var layoutInput = new FitCalendarLayoutInput(
            DayCount: dailyPools.Count,
            Pools: selectedPools
                .Select(pool => new FitCalendarPoolInput(
                    pool.PoolId,
                    pool.Resources.Count))
                .ToList(),
            Settings: CreateFitCalendarLayoutSettings());

        _fitLayout = _fitCalendarLayoutPlanner.Plan(layoutInput);

        // Muodostetaan jokaisen päivän omat allasryhmät
        // suunnittelijan yhteisen rivijaon perusteella.
        var days = new List<CalendarDayViewModel>();

        foreach (var (date, pools) in dailyPools)
        {
            var poolsById = pools.ToDictionary(pool => pool.PoolId);

            var fitRows = _fitLayout.PoolRows
                .Select(row =>
                    (IReadOnlyList<CalendarPoolViewModel>)row
                        .Select(poolId => poolsById[poolId])
                        .ToList())
                .ToList();

            days.Add(new CalendarDayViewModel(date, pools, fitRows));
        }

        _calendarDays = days;

        // Muodostetaan suunnittelijan määrittelemät päivä­rivit.
        _fitCalendarDayRows = _fitLayout.DayRows
            .Select(row =>
                (IReadOnlyList<CalendarDayViewModel>)row
                    .Select(dayIndex => days[dayIndex])
                    .ToList())
            .ToList();
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
