
using Kalenteri.Core.Enums;
using Kalenteri.Core.Models;

namespace Kalenteri.Infrastructure.Timmi;

public static class TimmiResourceCatalog
{
    public static IReadOnlyList<SwimmingHall> SwimmingHalls { get; } =
    [
        new("raatti", "Raatti"),
        new("linnanmaa", "Linnanmaa"),
        new("jatuli", "Jatuli")
    ];

    public static IReadOnlyList<SwimmingPool> SwimmingPools { get; } =
    [
        // Raatti
        new("raatti-ka-rata", "raatti", "Kuntouintiallas", PoolType.FitnessPool),
        new("raatti-syva", "raatti", "Syväallas", PoolType.Other),
        new("raatti-lasten", "raatti", "Lastenallas", PoolType.Other),
        new("raatti-opetus", "raatti", "Opetusallas", PoolType.TeachingPool),

        // Linnanmaa
        new("linnanmaa-kunto", "linnanmaa", "Kuntouintiallas", PoolType.FitnessPool),
        new("linnanmaa-monitoimi", "linnanmaa", "Monitoimiallas", PoolType.Other),
        new("linnanmaa-opetus", "linnanmaa", "Opetusallas", PoolType.TeachingPool),
        new("linnanmaa-lasten", "linnanmaa", "Lastenallas", PoolType.Other),

        // Jatuli
        new("jatuli-paa", "jatuli", "Pääallas", PoolType.Other),
        new("jatuli-opetus", "jatuli", "Opetusallas", PoolType.TeachingPool),
        new("jatuli-monitoimi", "jatuli", "Monitoimiallas", PoolType.Other)
    ];

    public static IReadOnlyList<PoolResource> PoolResources { get; } =
    [
        // Linnanmaa - Kuntoallas
        new("18447", "linnanmaa-kunto", "KA.RATA 1"),
        new("18448", "linnanmaa-kunto", "KA.RATA 2"),
        new("18449", "linnanmaa-kunto", "KA.RATA 3"),
        new("18450", "linnanmaa-kunto", "KA.RATA 4"),
        new("18451", "linnanmaa-kunto", "KA.RATA 5"),
        new("18452", "linnanmaa-kunto", "KA.RATA 6"),
        new("18453", "linnanmaa-kunto", "KA.RATA 7"),
        new("18454", "linnanmaa-kunto", "KA.RATA 8"),

        // Linnanmaa - Monitoimiallas
        new("18445", "linnanmaa-monitoimi", "MONITOIMIA OSA1"),
        new("18446", "linnanmaa-monitoimi", "MONITOIMIA OSA2"),

        // Linnanmaa - Opetusallas
        new("18459", "linnanmaa-opetus", "OPETUSALLAS OSA1"),
        new("18460", "linnanmaa-opetus", "OPETUSALLAS OSA2"),

        // Linnanmaa - Lastenallas
        new("18457", "linnanmaa-lasten", "LASTENALLAS OSA1"),
        new("18458", "linnanmaa-lasten", "LASTENALLAS OSA2"),

        // Raatti - Kuntoallas
        new("13935", "raatti-ka-rata", "KA.RATA 1"),
        new("13984", "raatti-ka-rata", "KA.RATA 2"),
        new("13985", "raatti-ka-rata", "KA.RATA 3"),
        new("13986", "raatti-ka-rata", "KA.RATA 4"),
        new("13987", "raatti-ka-rata", "KA.RATA 5"),

        // Raatti - Syväallas
        new("13991", "raatti-syva", "SA.RATA 1"),
        new("13992", "raatti-syva", "SA.RATA 2"),
        new("13993", "raatti-syva", "SA.RATA 3"),
        new("13994", "raatti-syva", "SA.RATA 4"),
        new("13995", "raatti-syva", "SA.RATA 5"),

        // Raatti - Lastenallas
        new("13938", "raatti-lasten", "LASTENALLAS"),

        // Raatti - Opetusallas
        new("13937", "raatti-opetus", "OPETUSALLAS"),

        // Jatuli - Opetusallas
        new("14256", "jatuli-opetus", "OPETUSALLAS"),

        // Jatuli - Monitoimiallas
        new("14258", "jatuli-monitoimi", "MONITOIMIA"),

        // Jatuli - Pääallas
        new("14261", "jatuli-paa", "PA.RATA 1"),
        new("14262", "jatuli-paa", "PA.RATA 2"),
        new("14263", "jatuli-paa", "PA.RATA 3"),
        new("14264", "jatuli-paa", "PA.RATA 4"),
        new("14265", "jatuli-paa", "PA.RATA 5"),
        new("14266", "jatuli-paa", "PA.RATA 6")
    ];

    public static IReadOnlyDictionary<int, PoolResource> ResourcesByTimmiId { get; } =
        PoolResources.ToDictionary(
            resource => int.Parse(resource.Id),
            resource => resource);
}
