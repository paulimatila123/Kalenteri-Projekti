namespace Kalenteri.Application.Services;

public sealed class CalendarWeekService
{
    public DateTime GetMonday(DateTime date)
    {
        int daysSinceMonday = ((int)date.DayOfWeek + 6) % 7;

        return date.Date.AddDays(-daysSinceMonday);
    }

    public IReadOnlyList<DateTime> GetWeekDays(DateTime date)
    {
        var monday = GetMonday(date);

        return Enumerable.Range(0, 7)
            .Select(day => monday.AddDays(day))
            .ToList();
    }

    public DateTime GetNextWeek(DateTime date)
    {
        return GetMonday(date).AddDays(7);
    }

    public DateTime GetPreviousWeek(DateTime date)
    {
        return GetMonday(date).AddDays(-7);
    }
}