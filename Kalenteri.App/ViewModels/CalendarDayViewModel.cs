
namespace Kalenteri.App.ViewModels;

public sealed class CalendarDayViewModel
{
    private const double TimeRulerWidth = 55;
    private const double DayChromeWidth = 18;
    private const double MaxPoolViewportWidth = 1200;

    public DateTime Date { get; }

    public string DayName => Date.ToString("dddd");

    public string DateText => Date.ToString("d.M.yyyy");

    public bool IsToday => Date.Date == DateTime.Today;

    public IReadOnlyList<CalendarPoolViewModel> Pools { get; }

    public double PoolViewportWidth => Math.Min(Pools.Sum(pool => pool.Resources.Count * CalendarPoolViewModel.ResourceWidth), MaxPoolViewportWidth);

    public double DayColumnWidth => TimeRulerWidth + PoolViewportWidth + DayChromeWidth;

    public IReadOnlyList<IReadOnlyList<CalendarPoolViewModel>> FitCalendarRows { get; }

    public IReadOnlyList<string> TimelineHours { get; } =
        Enumerable.Range(0, 25)
            .Select(hour => $"{hour:00}:00")
            .ToList();

    public double TimelineHeight => CalendarReservationViewModel.TimelineHeight;

    public double HourHeight => CalendarReservationViewModel.HourHeight;

    public CalendarDayViewModel(DateTime date, IEnumerable<CalendarPoolViewModel> pools, IReadOnlyList<IReadOnlyList<CalendarPoolViewModel>> fitCalendarRows)
    {
        Date = date.Date;
        Pools = pools.ToList();
        FitCalendarRows = fitCalendarRows;
    }
}
