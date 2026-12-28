using System.Windows;
using System.Windows.Media;
using Kalenteri.Core.Enums;
using Kalenteri.Core.Models;

namespace Kalenteri.App.ViewModels;

public sealed class CalendarReservationViewModel
{
    public const double TimelineHeight = 960;
    public const double PixelsPerMinute = TimelineHeight / 1440.0;
    public const double HourHeight = TimelineHeight / 24.0;

    private static readonly Brush DefaultBorderColor = new SolidColorBrush(Color.FromRgb(153, 153, 153));

    public string Id { get; }

    public DateTime StartTime { get; }

    public DateTime EndTime { get; }

    public string Description { get; }

    public bool IsClosure { get; }

    public ReservationCategory? Category { get; }

    public Brush CategoryBorderColor => Category is { } category ? ReservationCategoryPalette.GetColor(category) : DefaultBorderColor;

    public Thickness CategoryBorderThickness => Category is not null ? new Thickness(3) : new Thickness(1);

    public TimeSpan Duration => EndTime - StartTime;

    public string TimeRange => $"{StartTime:HH:mm}–{EndTime:HH:mm}";

    public double Top => StartTime.TimeOfDay.TotalMinutes * PixelsPerMinute;

    public double Height => Duration.TotalMinutes * PixelsPerMinute;

    private const double TopEdgeAdjustment = 5;
    private const double BottomEdgeAdjustment = 5;

    public double CanvasTop => Top <= 0 ? Top + TopEdgeAdjustment : Top;

    public double CanvasHeight => Height - (Top <= 0 ? TopEdgeAdjustment : 0) - (Top + Height >= TimelineHeight ? BottomEdgeAdjustment : 0);

    public CalendarReservationViewModel(PoolReservation reservation)
    {
        Id = reservation.Id;
        StartTime = reservation.StartTime;
        EndTime = reservation.EndTime;
        Description = reservation.Description ?? "(Ei kuvausta)";
        IsClosure = reservation.IsClosure;
        Category = reservation.Category;
    }
}