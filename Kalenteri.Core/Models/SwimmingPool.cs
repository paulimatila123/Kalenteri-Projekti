using Kalenteri.Core.Enums;

namespace Kalenteri.Core.Models;

public sealed record SwimmingPool(
    string Id,
    string SwimmingHallId,
    string Name,
    PoolType Type
);