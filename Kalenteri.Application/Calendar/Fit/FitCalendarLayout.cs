namespace Kalenteri.Application.Calendar.Fit;

public sealed record FitCalendarLayout(
    IReadOnlyList<IReadOnlyList<int>> DayRows,
    IReadOnlyList<IReadOnlyList<string>> PoolRows,

    double DayColumnWidth,
    double DayHeight,

    double ContentWidth,
    double ContentHeight,

    double ScaleFactor
);