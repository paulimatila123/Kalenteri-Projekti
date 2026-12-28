using Kalenteri.Application.Interfaces;
using Kalenteri.Core.Enums;
using Kalenteri.Core.Models;

namespace Kalenteri.Application.Classifiers;

public sealed class ReservationClassifier : IReservationClassifier
{
    private static readonly Dictionary<ReservationCategory, string[]> Rules =
        new()
        {
            [ReservationCategory.SchoolGroup] =
            [
                "koul",
                "luokk",
                "oppilas",
                "opettaj"
            ],

            [ReservationCategory.WaterExercise] =
            [
                "vesijump",
                "vesivoimistel"
            ]
        };

    public ReservationCategory? Classify(PoolReservation reservation)
    {
        if (string.IsNullOrWhiteSpace(reservation.Description))
        {
            return null;
        }

        string description = reservation.Description.Trim();

        foreach (var rule in Rules)
        {
            if (rule.Value.Any(keyword =>
                description.Contains(
                    keyword,
                    StringComparison.OrdinalIgnoreCase)))
            {
                return rule.Key;
            }
        }

        return null;
    }
}