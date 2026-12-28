using Kalenteri.Core.Enums;

namespace Kalenteri.Core.Models;

public sealed record PoolReservation(
    string Id,
    string PoolResourceId,
    DateTime StartTime,
    DateTime EndTime,
    string? Description,
    bool IsClosure = false,
    ReservationCategory? Category = null
);