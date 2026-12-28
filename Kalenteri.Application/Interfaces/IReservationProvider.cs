using Kalenteri.Core.Models;

namespace Kalenteri.Application.Interfaces;

public interface IReservationProvider
{
    Task<IReadOnlyList<SwimmingHall>> GetSwimmingHallsAsync();

    Task<IReadOnlyList<SwimmingPool>> GetSwimmingPoolsAsync();

    Task<IReadOnlyList<PoolResource>> GetPoolResourcesAsync();

    Task<IReadOnlyList<PoolReservation>> GetReservationsAsync(DateTime startDate, DateTime endDate);
}