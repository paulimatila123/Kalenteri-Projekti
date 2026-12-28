
namespace Kalenteri.Application.Calendar.Fit;

public sealed class FitCalendarLayoutPlanner
{
    private const double ScaleComparisonTolerance = 0.0000001;

    public FitCalendarLayout Plan(FitCalendarLayoutInput input)
    {
        ValidateInput(input);

        var settings = input.Settings;

        var dayIndexes = Enumerable
            .Range(0, input.DayCount)
            .ToArray();

        var dayPartitions = CreatePartitions(
            dayIndexes,
            input.DayCount);

        var poolPartitions = input.Pools.Count == 0
            ? new List<IReadOnlyList<IReadOnlyList<FitCalendarPoolInput>>>
            {
                Array.Empty<IReadOnlyList<FitCalendarPoolInput>>()
            }
            : CreatePartitions(input.Pools, Math.Min(settings.MaxPoolRows, input.Pools.Count));

        FitCalendarLayout? bestLayout = null;
        double bestContentArea = -1;

        foreach (var poolPartition in poolPartitions)
        {
            var poolRowWidth = CalculatePoolRowWidth(poolPartition, settings);

            var dayColumnWidth = poolRowWidth + 2 * settings.DayCardPadding + 2 * settings.DayCardBorderThickness;

            var dayHeight = CalculateDayHeight(poolPartition.Count, settings);

            foreach (var dayPartition in dayPartitions)
            {
                var contentWidth = CalculateContentWidth(dayPartition, dayColumnWidth, settings);

                var contentHeight = CalculateContentHeight(dayPartition.Count, dayHeight, settings);

                var scaleFactor = CalculateScaleFactor(contentWidth, contentHeight, settings);

                var contentArea = contentWidth * contentHeight;

                if (!IsBetterLayout(scaleFactor, contentArea, dayPartition.Count, bestLayout, bestContentArea))
                {
                    continue;
                }

                bestLayout = new FitCalendarLayout(
                    DayRows: dayPartition,
                    PoolRows: poolPartition
                        .Select(row =>
                            (IReadOnlyList<string>)row
                                .Select(pool => pool.PoolId)
                                .ToArray())
                        .ToArray(),
                    DayColumnWidth: dayColumnWidth,
                    DayHeight: dayHeight,
                    ContentWidth: contentWidth,
                    ContentHeight: contentHeight,
                    ScaleFactor: scaleFactor);

                bestContentArea = contentArea;
            }
        }

        return bestLayout ?? throw new InvalidOperationException("Kalenterille ei löytynyt sopivaa asettelua.");
    }

    private static double CalculatePoolRowWidth(IReadOnlyList<IReadOnlyList<FitCalendarPoolInput>> poolRows, FitCalendarLayoutSettings settings)
    {
        if (poolRows.Count == 0)
        {
            return 0;
        }

        return poolRows
            .Select(row =>
                settings.TimeRulerWidth +
                row.Sum(pool => CalculatePoolWidth(pool, settings)))
            .Max();
    }

    private static double CalculatePoolWidth(FitCalendarPoolInput pool, FitCalendarLayoutSettings settings)
    {
        return
            pool.ResourceCount * settings.ResourceWidth +
            2 * settings.PoolGroupMargin +
            2 * settings.PoolGroupBorderThickness;
    }

    private static double CalculatePoolRowHeight(FitCalendarLayoutSettings settings)
    {
        var groupMarginsAndBorders =
            2 * settings.PoolGroupMargin +
            2 * settings.PoolGroupBorderThickness;

        var headerHeight =
            settings.PoolHeaderHeight +
            settings.ResourceHeaderHeight +
            groupMarginsAndBorders;

        var timelineHeight =
            settings.TimelineHeight +
            groupMarginsAndBorders +
            settings.TimelineTopMargin;

        return
            headerHeight +
            timelineHeight +
            settings.PoolRowTopMargin +
            settings.PoolRowBottomMargin;
    }

    private static double CalculateDayHeight(int poolRowCount, FitCalendarLayoutSettings settings)
    {
        return
            settings.DayHeaderHeight +
            poolRowCount * CalculatePoolRowHeight(settings) +
            2 * settings.DayCardPadding +
            2 * settings.DayCardBorderThickness;
    }

    private static double CalculateContentWidth(IReadOnlyList<IReadOnlyList<int>> dayRows, double dayColumnWidth, FitCalendarLayoutSettings settings)
    {
        var widestDayRow = dayRows.Max(row => row.Count);

        return widestDayRow * (dayColumnWidth + 2 * settings.DayCardMargin);
    }

    private static double CalculateContentHeight(int dayRowCount, double dayHeight, FitCalendarLayoutSettings settings)
    {
        return dayRowCount * (dayHeight + 2 * settings.DayCardMargin);
    }

    private static double CalculateScaleFactor(double contentWidth, double contentHeight, FitCalendarLayoutSettings settings)
    {
        var widthScale = settings.AvailableWidth / contentWidth;

        var heightScale = settings.AvailableHeight / contentHeight;

        return Math.Min(1, Math.Min(widthScale, heightScale));
    }

    private static bool IsBetterLayout(double scaleFactor, double contentArea, int dayRowCount, FitCalendarLayout? bestLayout, double bestContentArea)
    {
        if (bestLayout is null)
        {
            return true;
        }

        // 1. Ensisijaisesti suurempi skaalauskerroin.
        if (scaleFactor > bestLayout.ScaleFactor + ScaleComparisonTolerance)
        {
            return true;
        }

        if (scaleFactor < bestLayout.ScaleFactor - ScaleComparisonTolerance)
        {
            return false;
        }

        // 2. Tasatilanteessa suositaan pienempää päivärivien määrää.
        if (dayRowCount < bestLayout.DayRows.Count)
        {
            return true;
        }

        if (dayRowCount > bestLayout.DayRows.Count)
        {
            return false;
        }

        // 3. Jos myös päivärivien määrä on sama,
        // suositaan suurempaa sisältöalaa.
        return contentArea > bestContentArea;
    }

    private static List<IReadOnlyList<IReadOnlyList<T>>> CreatePartitions<T>(IReadOnlyList<T> items, int maxRows)
    {
        var result = new List<IReadOnlyList<IReadOnlyList<T>>>();

        var currentRows = new List<IReadOnlyList<T>>();

        void Build(int startIndex)
        {
            if (startIndex == items.Count)
            {
                result.Add(currentRows.ToArray());
                return;
            }

            if (currentRows.Count >= maxRows)
            {
                return;
            }

            for (var endIndex = startIndex + 1; endIndex <= items.Count; endIndex++)
            {
                var row = new T[endIndex - startIndex];

                for (var i = 0; i < row.Length; i++)
                {
                    row[i] = items[startIndex + i];
                }

                currentRows.Add(row);

                Build(endIndex);

                currentRows.RemoveAt(currentRows.Count - 1);
            }
        }

        Build(0);

        return result;
    }

    private static void ValidateInput(FitCalendarLayoutInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(input.Pools);
        ArgumentNullException.ThrowIfNull(input.Settings);

        if (input.DayCount < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(input.DayCount), "Päivien määrän täytyy olla vähintään yksi.");
        }

        var settings = input.Settings;

        ValidatePositive(settings.AvailableWidth, nameof(settings.AvailableWidth));
        ValidatePositive(settings.AvailableHeight, nameof(settings.AvailableHeight));

        ValidatePositive(settings.ResourceWidth, nameof(settings.ResourceWidth));
        ValidatePositive(settings.TimelineHeight, nameof(settings.TimelineHeight));
        ValidatePositive(settings.TimeRulerWidth, nameof(settings.TimeRulerWidth));

        ValidatePositive(settings.DayHeaderHeight, nameof(settings.DayHeaderHeight));
        ValidatePositive(settings.PoolHeaderHeight, nameof(settings.PoolHeaderHeight));
        ValidatePositive(settings.ResourceHeaderHeight, nameof(settings.ResourceHeaderHeight));

        ValidateNonNegative(settings.DayCardMargin, nameof(settings.DayCardMargin));
        ValidateNonNegative(settings.DayCardPadding, nameof(settings.DayCardPadding));
        ValidateNonNegative(settings.DayCardBorderThickness, nameof(settings.DayCardBorderThickness));

        ValidateNonNegative(settings.PoolGroupMargin, nameof(settings.PoolGroupMargin));
        ValidateNonNegative(settings.PoolGroupBorderThickness, nameof(settings.PoolGroupBorderThickness));

        ValidateNonNegative(settings.PoolRowTopMargin, nameof(settings.PoolRowTopMargin));
        ValidateNonNegative(settings.PoolRowBottomMargin, nameof(settings.PoolRowBottomMargin));
        ValidateNonNegative(settings.TimelineTopMargin, nameof(settings.TimelineTopMargin));

        if (settings.MaxPoolRows < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(settings.MaxPoolRows), "Allasrivien enimmäismäärän täytyy olla vähintään yksi.");
        }

        var poolIds = new HashSet<string>(StringComparer.Ordinal);

        foreach (var pool in input.Pools)
        {
            if (pool is null)
            {
                throw new ArgumentException("Allaslista ei saa sisältää null-arvoja.", nameof(input.Pools));
            }

            if (string.IsNullOrWhiteSpace(pool.PoolId))
            {
                throw new ArgumentException("Altaan tunniste ei saa olla tyhjä.", nameof(input.Pools));
            }

            if (!poolIds.Add(pool.PoolId))
            {
                throw new ArgumentException($"Altaan tunniste '{pool.PoolId}' esiintyy useammin kuin kerran.", nameof(input.Pools));
            }

            if (pool.ResourceCount < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(input.Pools), $"Altaalla '{pool.PoolId}' täytyy olla vähintään yksi rata.");
            }
        }
    }

    private static void ValidatePositive(double value, string parameterName)
    {
        if (!double.IsFinite(value) || value <= 0)
        {
            throw new ArgumentOutOfRangeException(parameterName, "Arvon täytyy olla äärellinen ja suurempi kuin nolla.");
        }
    }

    private static void ValidateNonNegative(double value, string parameterName)
    {
        if (!double.IsFinite(value) || value < 0)
        {
            throw new ArgumentOutOfRangeException(parameterName, "Arvon täytyy olla äärellinen ja vähintään nolla.");
        }
    }
}
