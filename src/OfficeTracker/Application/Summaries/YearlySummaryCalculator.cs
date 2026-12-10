using OfficeTracker.Domain;

namespace OfficeTracker.Application.Summaries;

/// <summary>
/// Pure calculation of the year overview. Each month goes through
/// <see cref="MonthlySummaryCalculator"/>, so the year follows the same rules as the month.
/// </summary>
public static class YearlySummaryCalculator
{
    private const int MonthsPerYear = 12;

    public static YearlySummary Calculate(
        int year,
        IReadOnlyCollection<DayEntry> entries,
        IReadOnlyCollection<PublicHoliday> holidays,
        TrackerSettings settings,
        DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(entries);
        ArgumentNullException.ThrowIfNull(holidays);
        ArgumentNullException.ThrowIfNull(settings);

        var months = new List<YearMonth>(MonthsPerYear);
        for (var month = 1; month <= MonthsPerYear; month++)
        {
            var summary = MonthlySummaryCalculator.Calculate(year, month, entries, holidays, settings, today);
            months.Add(new YearMonth(summary, ProgressOf(summary, today)));
        }

        return new YearlySummary(year, months);
    }

    private static MonthProgress ProgressOf(MonthlySummary summary, DateOnly today)
    {
        var lastDay = new DateOnly(summary.Year, summary.Month, 1).AddMonths(1).AddDays(-1);
        return summary switch
        {
            { IsTracked: false } => MonthProgress.NotTracked,
            { Status: SummaryStatus.Achieved } => MonthProgress.Achieved,
            _ when lastDay < today => MonthProgress.Missed,
            _ => MonthProgress.Open,
        };
    }
}
