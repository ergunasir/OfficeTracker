using System.Globalization;
using OfficeTracker.Application.Summaries;
using OfficeTracker.Domain;

namespace OfficeTracker.Application.Calendar;

/// <summary>
/// Pure construction of the month grid and its summary.
/// </summary>
public static class MonthViewBuilder
{
    private const int WeekdaysPerRow = 5;

    public static MonthView Build(
        int year,
        int month,
        IReadOnlyCollection<DayEntry> entries,
        IReadOnlyCollection<PublicHoliday> holidays,
        TrackerSettings settings,
        DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(entries);
        ArgumentNullException.ThrowIfNull(holidays);
        ArgumentNullException.ThrowIfNull(settings);

        var summary = MonthlySummaryCalculator.Calculate(year, month, entries, holidays, settings, today);

        var holidaysByDate = holidays.ToDictionary(h => h.Date);
        var entriesByDate = entries.ToDictionary(e => e.Date);
        var firstDay = new DateOnly(year, month, 1);
        var lastDay = firstDay.AddMonths(1).AddDays(-1);

        var weeks = new List<CalendarWeek>();
        CalendarDay?[]? row = null;

        for (var date = firstDay; date <= lastDay; date = date.AddDays(1))
        {
            var slot = WeekdaySlot(date);
            if (slot is null)
            {
                continue;
            }

            if (row is null || slot == 0)
            {
                AddRow(weeks, row);
                row = new CalendarDay?[WeekdaysPerRow];
            }

            holidaysByDate.TryGetValue(date, out var holiday);
            var status = entriesByDate.TryGetValue(date, out var entry) ? entry.Status : DayStatus.Home;
            row[slot.Value] = new CalendarDay(
                date,
                KindOf(date, holiday, settings),
                status,
                holiday?.Names,
                date == today,
                date < today);
        }

        AddRow(weeks, row);
        return new MonthView(summary, weeks);
    }

    /// <summary>
    /// Returns the column of a weekday (Monday = 0 … Friday = 4), or null for weekends.
    /// </summary>
    /// <param name="date">The date to place.</param>
    /// <returns>The zero-based column, or null.</returns>
    public static int? WeekdaySlot(DateOnly date) => date.DayOfWeek switch
    {
        DayOfWeek.Saturday or DayOfWeek.Sunday => null,
        var day => (int)day - 1,
    };

    private static DayKind KindOf(DateOnly date, PublicHoliday? holiday, TrackerSettings settings) =>
        (date < settings.TrackingStartDate, holiday) switch
        {
            (true, _) => DayKind.Untracked,
            (_, { IsHalfDay: true }) => DayKind.HalfDayHoliday,
            (_, not null) => DayKind.Holiday,
            _ => DayKind.Workday,
        };

    private static void AddRow(List<CalendarWeek> weeks, CalendarDay?[]? row)
    {
        if (row is null)
        {
            return;
        }

        var anyDay = row.First(d => d is not null)!.Date;
        var isoWeek = ISOWeek.GetWeekOfYear(anyDay.ToDateTime(TimeOnly.MinValue));
        var officeDays = row.Count(d => d is { Status: DayStatus.Office, CanBeMarked: true });
        weeks.Add(new CalendarWeek(row, weeks.Count + 1, isoWeek, officeDays));
    }
}
