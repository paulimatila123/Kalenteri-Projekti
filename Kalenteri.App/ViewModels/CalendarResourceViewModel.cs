
using Kalenteri.Core.Models;

namespace Kalenteri.App.ViewModels;

public sealed class CalendarResourceViewModel
{
    public string ResourceId { get; }

    public string ResourceName { get; }

    public IReadOnlyList<CalendarReservationViewModel> Reservations { get; }

    public bool HasReservations => Reservations.Any(r => !r.IsClosure);

    public bool ShowNoReservations => !HasReservations;

    public double TimelineHeight => CalendarReservationViewModel.TimelineHeight;

    public double HourHeight => CalendarReservationViewModel.HourHeight;

    public IReadOnlyList<string> TimelineHours { get; } =
        Enumerable.Range(0, 25)
            .Select(hour => $"{hour:00}:00")
            .ToList();

    public CalendarResourceViewModel(PoolResource resource, IEnumerable<PoolReservation> reservations)
    {
        ResourceId = resource.Id;
        ResourceName = resource.Name;

        Reservations = reservations
            .OrderBy(r => r.IsClosure ? 0 : 1)
            .ThenBy(r => r.StartTime)
            .Select(r => new CalendarReservationViewModel(r))
            .ToList();
    }
}
