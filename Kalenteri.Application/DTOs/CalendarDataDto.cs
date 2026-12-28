using Kalenteri.Core.Models;

namespace Kalenteri.Application.DTOs;

public sealed record CalendarDataDto(
    IReadOnlyList<SwimmingHall> SwimmingHalls,
    IReadOnlyList<SwimmingPool> SwimmingPools,
    IReadOnlyList<PoolResource> PoolResources,
    IReadOnlyList<PoolReservation> Reservations
);