
using Kalenteri.Application.Interfaces;
using Kalenteri.Core.Enums;
using Kalenteri.Core.Models;

namespace Kalenteri.Infrastructure.Mock;

public sealed class MockReservationProvider : IReservationProvider
{
    private readonly IReadOnlyList<SwimmingHall> _swimmingHalls =
    [
        new SwimmingHall("raatti", "Raatti"),
        new SwimmingHall("linnanmaa", "Linnanmaa"),
        new SwimmingHall("jatuli", "Jatuli")
    ];

    private readonly IReadOnlyList<PoolResource> _poolResources;

    private readonly IReadOnlyList<SwimmingPool> _swimmingPools =
    [
        new SwimmingPool("raatti-ka-rata", "raatti", "Kuntouintiallas", PoolType.FitnessPool),
        new SwimmingPool("raatti-opetus", "raatti", "Opetusallas", PoolType.TeachingPool),
        new SwimmingPool("linnanmaa-opetus", "linnanmaa", "Opetusallas", PoolType.TeachingPool),
        new SwimmingPool("linnanmaa-kunto", "linnanmaa", "Kuntouintiallas", PoolType.FitnessPool),
        new SwimmingPool("jatuli-opetus", "jatuli", "Opetusallas", PoolType.TeachingPool),
        new SwimmingPool("jatuli-kunto", "jatuli", "Kuntouintiallas", PoolType.FitnessPool)
    ];

    private readonly IReadOnlyList<PoolReservation> _reservations;

    public Task<IReadOnlyList<PoolResource>> GetPoolResourcesAsync() => Task.FromResult(_poolResources);

    public MockReservationProvider()
    {
        _poolResources = _swimmingPools
        .Select(pool => new PoolResource(
            $"{pool.Id}-resource",
            pool.Id,
            $"{pool.Name} – resurssi 1"))
        .ToList();

        var weekStart = GetMondayOfCurrentWeek();

        _reservations = CreateReservations(weekStart);
    }

    private static DateTime GetMondayOfCurrentWeek()
    {
        var today = DateTime.Today;

        int daysSinceMonday = ((int)today.DayOfWeek + 6) % 7;

        return today.Date.AddDays(-daysSinceMonday);
    }

    private IReadOnlyList<PoolReservation> CreateReservations(DateTime weekStart)
    {
        var reservations = new List<PoolReservation>
        {
            // MAANANTAI

            CreateReservation(
                "reservation-001", "raatti-ka-rata",
                weekStart, 0, 8, 0, 60,
                "Aikuisten vesijumppa"),

            CreateReservation(
                "reservation-002", "raatti-ka-rata",
                weekStart, 0, 9, 0, 60,
                "Kouluryhmä, 5. luokka"),

            CreateReservation(
                "reservation-003", "raatti-opetus",
                weekStart, 0, 10, 0, 45,
                "Uintiseuran harjoitukset"),

            CreateReservation(
                "reservation-004", "linnanmaa-opetus",
                weekStart, 0, 8, 30, 120,
                "Kiiminkipuiston koulu, 7de tytöt"),

            CreateReservation(
                "reservation-005", "linnanmaa-opetus",
                weekStart, 0, 13, 0, 30,
                "Huoltotyöt"),

            CreateReservation(
                "reservation-006", "linnanmaa-kunto",
                weekStart, 0, 15, 0, 60,
                "Uintiseuran iltaharjoitukset"),

            CreateReservation(
                "reservation-007", "jatuli-opetus",
                weekStart, 0, 9, 15, 30,
                "Vesijumppa"),

            CreateReservation(
                "reservation-008", "jatuli-kunto",
                weekStart, 0, 16, 0, 45,
                null),


            // TIISTAI

            CreateReservation(
                "reservation-009", "raatti-ka-rata",
                weekStart, 1, 9, 0, 120,
                "Kouluryhmä, Oulun normaalikoulu"),

            CreateReservation(
                "reservation-010", "raatti-opetus",
                weekStart, 1, 12, 0, 30,
                "Vesivoimistelu"),

            CreateReservation(
                "reservation-011", "linnanmaa-opetus",
                weekStart, 1, 8, 0, 60,
                "Uintiseuran harjoitukset"),

            CreateReservation(
                "reservation-012", "linnanmaa-opetus",
                weekStart, 1, 9, 0, 60,
                "Uintiseuran jatkoryhmä"),

            CreateReservation(
                "reservation-013", "linnanmaa-kunto",
                weekStart, 1, 13, 30, 45,
                "Yksityinen varaus"),

            CreateReservation(
                "reservation-014", "jatuli-opetus",
                weekStart, 1, 14, 0, 60,
                "Kouluryhmä, 3. luokka"),

            CreateReservation(
                "reservation-015", "jatuli-kunto",
                weekStart, 1, 17, 0, 15,
                null),


            // KESKIVIIKKO

            CreateReservation(
                "reservation-016", "raatti-ka-rata",
                weekStart, 2, 7, 30, 30,
                null),

            CreateReservation(
                "reservation-017", "raatti-opetus",
                weekStart, 2, 10, 0, 120,
                "Kouluryhmä, erityisryhmän uintiopetus"),

            CreateReservation(
                "reservation-018", "linnanmaa-opetus",
                weekStart, 2, 11, 0, 45,
                "Aikuisten vesijumppa"),

            CreateReservation(
                "reservation-019", "linnanmaa-kunto",
                weekStart, 2, 15, 0, 60,
                "Uintiseuran harjoitukset"),

            CreateReservation(
                "reservation-020", "jatuli-opetus",
                weekStart, 2, 8, 0, 60,
                "Huoltotyöt"),

            CreateReservation(
                "reservation-021", "jatuli-kunto",
                weekStart, 2, 12, 0, 30,
                "Uintiseuran harjoitukset"),


            // TORSTAI

            CreateReservation(
                "reservation-022", "raatti-ka-rata",
                weekStart, 3, 8, 0, 45,
                "Vesijumppa"),

            CreateReservation(
                "reservation-023", "linnanmaa-opetus",
                weekStart, 3, 9, 0, 60,
                "Kouluryhmä, 6. luokka"),

            CreateReservation(
                "reservation-024", "linnanmaa-kunto",
                weekStart, 3, 10, 0, 15,
                "Uintiseura"),

            CreateReservation(
                "reservation-025", "jatuli-opetus",
                weekStart, 3, 13, 0, 120,
                "Kouluryhmä, pitkä uintiopetus"),


            // PERJANTAI

            CreateReservation(
                "reservation-026", "raatti-opetus",
                weekStart, 4, 8, 0, 30,
                "Vesivoimistelu"),

            CreateReservation(
                "reservation-027", "linnanmaa-kunto",
                weekStart, 4, 9, 0, 60,
                "Uintiseuran aamuharjoitukset"),

            CreateReservation(
                "reservation-028", "jatuli-kunto",
                weekStart, 4, 14, 0, 45,
                "Kouluryhmä"),


            // LAUANTAI

            CreateReservation(
                "reservation-029", "raatti-ka-rata",
                weekStart, 5, 10, 0, 120,
                "Uintiseuran viikonloppuharjoitukset"),

            CreateReservation(
                "reservation-030", "linnanmaa-opetus",
                weekStart, 5, 12, 0, 15,
                "Yksityinen varaus"),


            // SUNNUNTAI

            CreateReservation(
                "reservation-031", "raatti-opetus",
                weekStart, 6, 11, 0, 60,
                "Aikuisten vesijumppa"),

            CreateReservation(
                "reservation-032", "linnanmaa-kunto",
                weekStart, 6, 13, 0, 30,
                null),

            CreateReservation(
                "reservation-033", "jatuli-opetus",
                weekStart, 6, 15, 0, 45,
                "Uintiseuran harjoitukset")
        };

        // Luodaan jokaiselle altaalle sulkuajat viikon jokaiselle päivälle.
        for (int dayOffset = 0; dayOffset < 7; dayOffset++)
        {
            bool isWeekend = dayOffset >= 5;

            int openingHour = isWeekend ? 8 : 6;
            int closingHour = isWeekend ? 18 : 20;

            foreach (var pool in _swimmingPools)
            {
                var hall = _swimmingHalls
                    .First(h => h.Id == pool.SwimmingHallId);

                // Sulkuaika ennen uimahallin avautumista.
                reservations.Add(
                    CreateReservation(
                        $"closure-{pool.Id}-{dayOffset}-morning",
                        pool.Id,
                        weekStart,
                        dayOffset,
                        0,
                        0,
                        openingHour * 60,
                        $"{hall.Name} – Suljettu",
                        isClosure: true));

                // Sulkuaika uimahallin sulkeutumisesta keskiyöhön.
                reservations.Add(
                    CreateReservation(
                        $"closure-{pool.Id}-{dayOffset}-evening",
                        pool.Id,
                        weekStart,
                        dayOffset,
                        closingHour,
                        0,
                        (24 - closingHour) * 60,
                        $"{hall.Name} – Suljettu",
                        isClosure: true));
            }
        }

        return reservations;
    }

    private static PoolReservation CreateReservation(
    string id,
    string swimmingPoolId,
    DateTime weekStart,
    int dayOffset,
    int startHour,
    int startMinute,
    int durationMinutes,
    string? description,
    bool isClosure = false)
    {
        var startTime = weekStart
            .AddDays(dayOffset)
            .AddHours(startHour)
            .AddMinutes(startMinute);

        return new PoolReservation(
            id,
            $"{swimmingPoolId}-resource",
            startTime,
            startTime.AddMinutes(durationMinutes),
            description,
            isClosure);
    }

    public Task<IReadOnlyList<SwimmingHall>> GetSwimmingHallsAsync() => Task.FromResult(_swimmingHalls);

    public Task<IReadOnlyList<SwimmingPool>> GetSwimmingPoolsAsync() => Task.FromResult(_swimmingPools);

    public Task<IReadOnlyList<PoolReservation>> GetReservationsAsync(DateTime startDate, DateTime endDate)
    {
        var reservations = _reservations
            .Where(reservation =>
                reservation.StartTime < endDate &&
                reservation.EndTime > startDate)
            .ToList();

        return Task.FromResult<IReadOnlyList<PoolReservation>>(reservations);
    }
}
