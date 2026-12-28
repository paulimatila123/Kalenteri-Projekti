using System.Windows.Media;
using Kalenteri.Core.Models;

namespace Kalenteri.App.ViewModels;

public sealed class CalendarPoolViewModel
{
    public const double ResourceWidth = 150;

    public string PoolId { get; }

    public string SwimmingHallName { get; }

    public string PoolName { get; }

    public string DisplayName => $"{SwimmingHallName} – {PoolName}";

    public Brush PoolColor { get; }

    public IReadOnlyList<CalendarResourceViewModel> Resources { get; }

    public double PoolGroupWidth => Resources.Count * ResourceWidth;

    public double TimelineHeight => CalendarReservationViewModel.TimelineHeight;

    public CalendarPoolViewModel(SwimmingPool pool, string swimmingHallName, Brush poolColor, IEnumerable<CalendarResourceViewModel> resources)
    {
        PoolId = pool.Id;
        SwimmingHallName = swimmingHallName;
        PoolName = pool.Name;
        PoolColor = poolColor;
        Resources = resources.ToList();
    }
}