using System.Text.Json;
using System.Text.Json.Serialization;

namespace Kalenteri.Infrastructure.Timmi.DTOs;

public sealed class TimmiEpisodeDto
{
    [JsonPropertyName("eventId")]
    public int? EventId { get; init; }

    [JsonPropertyName("usageRestrictionId")]
    public int? UsageRestrictionId { get; init; }

    [JsonPropertyName("reservationType")]
    public int? ReservationType { get; init; }

    [JsonPropertyName("roomPartId")]
    public int? RoomPartId { get; init; }

    [JsonPropertyName("roomPartIdOnCalendar")]
    public int? RoomPartIdOnCalendar { get; init; }

    [JsonPropertyName("startDateInMills")]
    public long? StartDateInMills { get; init; }

    [JsonPropertyName("endDateInMills")]
    public long? EndDateInMills { get; init; }

    [JsonPropertyName("eventTextField")]
    public JsonElement EventTextField { get; init; }
}