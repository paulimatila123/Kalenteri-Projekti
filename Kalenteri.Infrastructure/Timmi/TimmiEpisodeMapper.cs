
using System.Text.Json;
using Kalenteri.Core.Models;
using Kalenteri.Infrastructure.Timmi.DTOs;

namespace Kalenteri.Infrastructure.Timmi;

public sealed class TimmiEpisodeMapper
{
    public IReadOnlyList<PoolReservation> Map(IReadOnlyList<TimmiEpisodeDto> episodes)
    {
        var resources = TimmiResourceCatalog.ResourcesByTimmiId;
        var reservations = new List<PoolReservation>();

        foreach (var episode in episodes)
        {
            // Käytetään ensisijaisesti resurssia, jonka kalenterissa
            // Timmi näyttää varauksen. Alkuperäinen resurssi toimii varalla.
            var calendarRoomPartId = episode.RoomPartIdOnCalendar ?? episode.RoomPartId;

            if (calendarRoomPartId is not int roomPartId || !resources.TryGetValue(roomPartId, out var resource))
            {
                continue;
            }

            if (episode.StartDateInMills is not long start || episode.EndDateInMills is not long end || start >= end)
            {
                continue;
            }

            var startTime = DateTimeOffset
                .FromUnixTimeMilliseconds(start)
                .LocalDateTime;

            var endTime = DateTimeOffset
                .FromUnixTimeMilliseconds(end)
                .LocalDateTime;

            reservations.Add(new PoolReservation(
                Id: $"{roomPartId}-{start}-{end}-{episode.EventId ?? 0}-{episode.UsageRestrictionId ?? 0}",
                PoolResourceId: resource.Id,
                StartTime: startTime,
                EndTime: endTime,
                Description: GetDescription(episode.EventTextField),
                IsClosure: episode.ReservationType == 3));
        }

        return reservations;
    }

    private static string? GetDescription(JsonElement eventTextField)
    {
        if (eventTextField.ValueKind != JsonValueKind.Array)
        {
            return null;
        }

        var descriptions = new List<string>();

        foreach (var item in eventTextField.EnumerateArray())
        {
            if (item.ValueKind == JsonValueKind.String)
            {
                var value = item.GetString();

                if (!string.IsNullOrWhiteSpace(value))
                {
                    descriptions.Add(value);
                }
            }
            else if (item.ValueKind == JsonValueKind.Object &&
                     item.TryGetProperty("name", out var name) &&
                     name.ValueKind == JsonValueKind.String)
            {
                var value = name.GetString();

                if (!string.IsNullOrWhiteSpace(value))
                {
                    descriptions.Add(value);
                }
            }
        }

        return descriptions.Count == 0
            ? null
            : string.Join(", ", descriptions);
    }
}
