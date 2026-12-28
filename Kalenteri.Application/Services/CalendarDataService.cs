using Kalenteri.Application.DTOs;
using Kalenteri.Application.Interfaces;

namespace Kalenteri.Application.Services;

public sealed class CalendarDataService
{
    private readonly IReservationProvider _reservationProvider;
    private readonly IReservationClassifier _reservationClassifier;

    public CalendarDataService(
        IReservationProvider reservationProvider,
        IReservationClassifier reservationClassifier)
    {
        _reservationProvider = reservationProvider;
        _reservationClassifier = reservationClassifier;
    }

    public async Task<CalendarDataDto> GetCalendarDataAsync(
        DateTime startDate,
        DateTime endDate)
    {
        if (startDate >= endDate)
        {
            throw new ArgumentException("Alkupäivän täytyy olla ennen loppupäivää.");
        }

        var hallsTask = _reservationProvider.GetSwimmingHallsAsync();
        var poolsTask = _reservationProvider.GetSwimmingPoolsAsync();
        var resourcesTask = _reservationProvider.GetPoolResourcesAsync();
        var reservationsTask = _reservationProvider.GetReservationsAsync(startDate, endDate);

        await Task.WhenAll(
            hallsTask,
            poolsTask,
            resourcesTask,
            reservationsTask);

        var reservations = (await reservationsTask)
            .Select(reservation =>
                reservation with
                {
                    Category = _reservationClassifier.Classify(reservation)
                })
            .ToList();

        return new CalendarDataDto(
            await hallsTask,
            await poolsTask,
            await resourcesTask,
            reservations);
    }
}