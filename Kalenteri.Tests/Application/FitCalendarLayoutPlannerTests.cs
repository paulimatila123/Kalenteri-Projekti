
using Kalenteri.Application.Calendar.Fit;

namespace Kalenteri.Tests.Application;

public class FitCalendarLayoutPlannerTests
{
    private readonly FitCalendarLayoutPlanner _planner = new();

    [Fact]
    public void Plan_ShouldPreserveDayOrder()
    {
        var input = CreateInput(dayCount: 7);

        var result = _planner.Plan(input);

        var actualDays = result.DayRows
            .SelectMany(row => row)
            .ToArray();

        Assert.Equal(Enumerable.Range(0, 7), actualDays);
    }

    [Fact]
    public void Plan_ShouldNeverCreateMorePoolRowsThanConfigured()
    {
        var pools = CreatePools(1, 2, 3, 4, 5);
        var settings = CreateSettings(maxPoolRows: 2);

        var input = CreateInput(pools, settings);

        var result = _planner.Plan(input);

        Assert.InRange(result.PoolRows.Count, 1, 2);
    }

    [Fact]
    public void Plan_ShouldPreservePoolOrder()
    {
        var pools = CreatePools(2, 1, 3, 2, 1);

        var result = _planner.Plan(CreateInput(pools, CreateSettings(maxPoolRows: 3)));

        var actualPoolIds = result.PoolRows
            .SelectMany(row => row)
            .ToArray();

        var expectedPoolIds = pools
            .Select(pool => pool.PoolId)
            .ToArray();

        Assert.Equal(expectedPoolIds, actualPoolIds);
    }

    [Fact]
    public void Plan_ShouldNeverSplitOrDuplicatePoolGroups()
    {
        var pools = CreatePools(4, 2, 3, 1);

        var result = _planner.Plan(CreateInput(pools, CreateSettings(maxPoolRows: 3)));

        var actualPoolIds = result.PoolRows
            .SelectMany(row => row)
            .ToArray();

        Assert.Equal(pools.Count, actualPoolIds.Length);
        Assert.Equal(
            pools.Select(pool => pool.PoolId).OrderBy(id => id),
            actualPoolIds.OrderBy(id => id));
    }

    [Fact]
    public void Plan_ShouldSupportMoreThanThreePoolRows()
    {
        var pools = CreatePools(1, 1, 1, 1, 1);
        var settings = CreateSettings(maxPoolRows: 5);

        var result = _planner.Plan(CreateInput(pools, settings));

        Assert.InRange(result.PoolRows.Count, 1, 5);
    }

    [Fact]
    public void Plan_ShouldCalculateContentDimensionsCorrectly()
    {
        var pools = CreatePools(1);
        var settings = CreateSettings(availableWidth: 16.5, availableHeight: 152, maxPoolRows: 1);

        var result = _planner.Plan(CreateInput(pools, settings, dayCount: 1));

        // Pool width: 10 + 2 * 2 + 2 * 1 = 16
        // Pool row width: 5 + 16 = 21
        // Day width: 21 + 2 * 2 + 2 * 1 = 27
        Assert.Equal(27, result.DayColumnWidth);

        // Day height:
        // Day header: 10
        // Pool header: 10 + 10 + 6 = 26
        // Timeline: 10 + 6 + 3 = 19
        // Pool row margins: 3 + 6 = 9
        // Day padding and border: 4 + 2 = 6
        // Total: 70
        Assert.Equal(70, result.DayHeight);

        // Day margin: 3 on both sides
        Assert.Equal(33, result.ContentWidth);
        Assert.Equal(76, result.ContentHeight);
    }

    [Fact]
    public void Plan_ShouldCalculateScaleFactorUsingAvailableDimensions()
    {
        var settings = CreateSettings(availableWidth: 16.5, availableHeight: 152, maxPoolRows: 1);

        var result = _planner.Plan(CreateInput(CreatePools(1), settings, dayCount: 1));

        Assert.Equal(0.5, result.ScaleFactor, precision: 10);
    }

    [Fact]
    public void Plan_ShouldNeverScaleAboveOne()
    {
        var settings = CreateSettings(availableWidth: 10000, availableHeight: 10000);

        var result = _planner.Plan(CreateInput(dayCount: 1, settings: settings));

        Assert.Equal(1, result.ScaleFactor);
    }

    [Fact]
    public void Plan_WithNoPools_ShouldReturnValidLayout()
    {
        var result = _planner.Plan(CreateInput(pools: Array.Empty<FitCalendarPoolInput>(), dayCount: 7));

        Assert.Equal(7, result.DayRows.SelectMany(row => row).Count());
        Assert.Empty(result.PoolRows);
        Assert.Equal(1, result.ScaleFactor);
    }

    [Fact]
    public void Plan_WithInvalidDayCount_ShouldThrow()
    {
        var input = CreateInput(dayCount: 0);

        Assert.Throws<ArgumentOutOfRangeException>(() => _planner.Plan(input));
    }

    [Fact]
    public void Plan_WithDuplicatePoolIds_ShouldThrow()
    {
        var pools = new[]
        {
            new FitCalendarPoolInput("pool-1", 2),
            new FitCalendarPoolInput("pool-1", 3)
        };

        var input = CreateInput(pools);

        Assert.Throws<ArgumentException>(() => _planner.Plan(input));
    }

    [Fact]
    public void Plan_WithPoolWithoutResources_ShouldThrow()
    {
        var pools = new[]
        {
            new FitCalendarPoolInput("pool-1", 0)
        };

        var input = CreateInput(pools);

        Assert.Throws<ArgumentOutOfRangeException>(() => _planner.Plan(input));
    }

    [Fact]
    public void Plan_WithInvalidMaxPoolRows_ShouldThrow()
    {
        var settings = CreateSettings(maxPoolRows: 0);

        var input = CreateInput(settings: settings);

        Assert.Throws<ArgumentOutOfRangeException>(() => _planner.Plan(input));
    }

    private static FitCalendarLayoutInput CreateInput(IReadOnlyList<FitCalendarPoolInput>? pools = null, FitCalendarLayoutSettings? settings = null, int dayCount = 7)
    {
        return new FitCalendarLayoutInput(DayCount: dayCount, Pools: pools ?? CreatePools(1, 1, 1), Settings: settings ?? CreateSettings());
    }

    private static List<FitCalendarPoolInput> CreatePools(params int[] resourceCounts)
    {
        return resourceCounts
            .Select((count, index) =>
                new FitCalendarPoolInput($"pool-{index}", count))
            .ToList();
    }

    private static FitCalendarLayoutSettings CreateSettings(double availableWidth = 10000, double availableHeight = 10000, int maxPoolRows = 3)
    {
        return new FitCalendarLayoutSettings(
            AvailableWidth: availableWidth,
            AvailableHeight: availableHeight,

            ResourceWidth: 10,
            TimelineHeight: 10,
            TimeRulerWidth: 5,

            DayHeaderHeight: 10,
            PoolHeaderHeight: 10,
            ResourceHeaderHeight: 10,

            DayCardMargin: 3,
            DayCardPadding: 2,
            DayCardBorderThickness: 1,

            PoolGroupMargin: 2,
            PoolGroupBorderThickness: 1,

            PoolRowTopMargin: 3,
            PoolRowBottomMargin: 6,
            TimelineTopMargin: 3,

            MaxPoolRows: maxPoolRows);
    }
}