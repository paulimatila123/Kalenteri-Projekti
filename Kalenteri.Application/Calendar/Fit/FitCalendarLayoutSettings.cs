
namespace Kalenteri.Application.Calendar.Fit;

public sealed record FitCalendarLayoutSettings(
    double AvailableWidth,
    double AvailableHeight,

    double ResourceWidth,
    double TimelineHeight,
    double TimeRulerWidth,

    double DayHeaderHeight,
    double PoolHeaderHeight,
    double ResourceHeaderHeight,

    double DayCardMargin,
    double DayCardPadding,
    double DayCardBorderThickness,

    double PoolGroupMargin,
    double PoolGroupBorderThickness,

    double PoolRowTopMargin,
    double PoolRowBottomMargin,
    double TimelineTopMargin,

    int MaxPoolRows
);