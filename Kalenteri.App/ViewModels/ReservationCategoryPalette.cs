using System.Windows.Media;
using Kalenteri.Core.Enums;

namespace Kalenteri.App.ViewModels;

public sealed record CalendarLegendItem(string DisplayName, Brush Color, bool IsClosure = false);

public static class ReservationCategoryPalette
{
    private static readonly IReadOnlyList<ReservationCategoryLegendItem> _categories =
    [
        new(
            ReservationCategory.SchoolGroup,
            "Kouluryhmä",
            CreateBrush(0, 132, 61)),

        new(
            ReservationCategory.WaterExercise,
            "Vesivoimistelu",
            CreateBrush(0, 102, 204))
    ];

    public static IReadOnlyList<CalendarLegendItem> Items { get; } = _categories .Select(item => new CalendarLegendItem(item.DisplayName, item.Color)).ToList();

    public static Brush GetColor(ReservationCategory category)
    {
        return _categories.First(item => item.Category == category).Color;
    }

    public static string GetDisplayName(ReservationCategory category)
    {
        return _categories.First(item => item.Category == category).DisplayName;
    }

    private static Brush CreateBrush(byte red, byte green, byte blue)
    {
        var brush = new SolidColorBrush(Color.FromRgb(red, green, blue));
        brush.Freeze();
        return brush;
    }

    private sealed record ReservationCategoryLegendItem( ReservationCategory Category, string DisplayName, Brush Color);
}