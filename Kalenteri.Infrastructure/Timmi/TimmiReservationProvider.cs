using Kalenteri.Application.Interfaces;
using Kalenteri.Core.Models;

namespace Kalenteri.Infrastructure.Timmi;

public sealed class TimmiReservationProvider : IReservationProvider
{
    private readonly TimmiClient _timmiClient;
    private readonly TimmiEpisodeMapper _episodeMapper;

    public TimmiReservationProvider(TimmiClient timmiClient, TimmiEpisodeMapper episodeMapper)
    {
        _timmiClient = timmiClient;
        _episodeMapper = episodeMapper;
    }

    public Task<IReadOnlyList<SwimmingHall>> GetSwimmingHallsAsync()
    {
        return Task.FromResult(TimmiResourceCatalog.SwimmingHalls);
    }

    public Task<IReadOnlyList<SwimmingPool>> GetSwimmingPoolsAsync()
    {
        return Task.FromResult(TimmiResourceCatalog.SwimmingPools);
    }

    public Task<IReadOnlyList<PoolResource>> GetPoolResourcesAsync()
    {
        return Task.FromResult(TimmiResourceCatalog.PoolResources);
    }

    public async Task<IReadOnlyList<PoolReservation>> GetReservationsAsync(DateTime startDate, DateTime endDate)
    {
        if (endDate <= startDate)
        {
            throw new ArgumentException("Aikavälin loppuajan pitää olla alkuajan jälkeen.", nameof(endDate));
        }

        // Selvitetään pyydetyn aikavälin alkua sisältävän viikon maanantai.
        var daysSinceMonday = ((int)startDate.DayOfWeek + 6) % 7;

        var monday = startDate.Date.AddDays(-daysSinceMonday);

        var episodes = await _timmiClient.GetEpisodesForWeekAsync(monday);

        var reservations = _episodeMapper.Map(episodes);

        // Palautetaan vain pyydettyyn aikaväliin osuvat varaukset.
        return reservations
            .Where(reservation =>
                reservation.StartTime < endDate &&
                reservation.EndTime > startDate)
            .ToArray();
    }
}