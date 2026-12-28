namespace Kalenteri.Application.Calendar.Fit;

public sealed record FitCalendarLayoutInput(
    int DayCount,
    IReadOnlyList<FitCalendarPoolInput> Pools,
    FitCalendarLayoutSettings Settings
);