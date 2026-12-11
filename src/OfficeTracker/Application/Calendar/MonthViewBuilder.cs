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
        var (gridStart, gridEnd) = GridRange(year, month);

        var weeks = new List<CalendarWeek>();
        CalendarDay?[]? row = null;

        for (var date = gridStart; date <= gridEnd; date = date.AddDays(1))
        {
            var slot = WeekdaySlot(date);
            if (slot is null)
            {
                continue;
            }

            if (row is null || slot == 0)
            {
                AddRow(weeks, row, today);
                row = new CalendarDay?[WeekdaysPerRow];
            }

            holidaysByDate.TryGetValue(date, out var holiday);
            var kind = KindOf(date, holiday, settings);

            // A mark before the tracking start or on a full holiday is kept but not counted, so it is not
            // shown either; it shows again if the start date or the holiday changes back.
            var status = kind is DayKind.Workday or DayKind.HalfDayHoliday && entriesByDate.TryGetValue(date, out var entry)
                ? entry.Status
                : DayStatus.Home;
            row[slot.Value] = new CalendarDay(
                date,
                kind,
                status,
                holiday?.Names,
                date == today,
                date < today,
                date.Year == year && date.Month == month);
        }

        AddRow(weeks, row, today);
        return new MonthView(summary, weeks);
    }

    /// <summary>
    /// Returns the days the month grid shows: from the Monday of the first row to the Friday of the last,
    /// so the first and last rows are filled with days of the neighbouring months.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="month">The month, 1–12.</param>
    /// <returns>The first and last day of the grid.</returns>
    public static (DateOnly First, DateOnly Last) GridRange(int year, int month)
    {
        var firstDay = new DateOnly(year, month, 1);
        var lastDay = firstDay.AddMonths(1).AddDays(-1);

        // A month that starts on a weekend starts its grid on the following Monday, and one that ends on
        // a weekend ends it on the Friday before.
        while (WeekdaySlot(firstDay) is null)
        {
            firstDay = firstDay.AddDays(1);
        }

        while (WeekdaySlot(lastDay) is null)
        {
            lastDay = lastDay.AddDays(-1);
        }

        return (firstDay.AddDays(-WeekdaySlot(firstDay)!.Value), lastDay.AddDays(4 - WeekdaySlot(lastDay)!.Value));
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

    // A full holiday stays a holiday before the tracking start too; only its counting stops.
    private static DayKind KindOf(DateOnly date, PublicHoliday? holiday, TrackerSettings settings) =>
        (holiday, date < settings.TrackingStartDate) switch
        {
            ({ IsHalfDay: false }, _) => DayKind.Holiday,
            (_, true) => DayKind.Untracked,
            ({ IsHalfDay: true }, _) => DayKind.HalfDayHoliday,
            _ => DayKind.Workday,
        };

    private static void AddRow(List<CalendarWeek> weeks, CalendarDay?[]? row, DateOnly today)
    {
        if (row is null)
        {
            return;
        }

        var anyDay = row.First(d => d is not null)!.Date;
        var isoWeek = ISOWeek.GetWeekOfYear(anyDay.ToDateTime(TimeOnly.MinValue));
        var officeDays = row.Count(d => d is { Status: DayStatus.Office, CanBeMarked: true, IsInMonth: true });

        // The row's week runs Monday to Sunday, so on a weekend the week just ending stays the current one.
        var monday = anyDay.AddDays(-WeekdaySlot(anyDay)!.Value);
        var isCurrent = today >= monday && today <= monday.AddDays(6);
        weeks.Add(new CalendarWeek(row, weeks.Count + 1, isoWeek, officeDays, isCurrent));
    }
}
