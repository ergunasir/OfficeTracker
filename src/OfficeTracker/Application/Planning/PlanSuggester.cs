using OfficeTracker.Application.Calendar;
using OfficeTracker.Domain;

namespace OfficeTracker.Application.Planning;

/// <summary>
/// Suggests office days for the rest of a month so the target is reached with as even a spread
/// across weeks as possible. Pure: it only reads the month view.
/// </summary>
public static class PlanSuggester
{
    /// <summary>
    /// Picks the remaining office days for the month.
    /// </summary>
    /// <remarks>
    /// Only unmarked markable days after today are candidates (see <see cref="IsCandidate"/>):
    /// today, past days, leave and full holidays are left alone. Half-day eves are candidates,
    /// because an office day on an eve counts as a full office day. Each pick goes to the week with the fewest
    /// office days so far (earliest week on a tie), and within a week to the earliest free day,
    /// so Fridays, the usual home day, come last.
    /// </remarks>
    /// <param name="view">The month to plan.</param>
    /// <returns>The suggested dates in calendar order; fewer than needed when the month runs out of free days.</returns>
    public static IReadOnlyList<DateOnly> Suggest(MonthView view)
    {
        ArgumentNullException.ThrowIfNull(view);

        var needed = view.Summary.RemainingDays;
        if (needed <= 0)
        {
            return [];
        }

        var weeks = view.Weeks
            .Select(w => new WeekPlan(
                w.OfficeDays,
                new Queue<DateOnly>(w.Days.Where(IsCandidate).Select(d => d!.Date))))
            .ToList();

        var picks = new List<DateOnly>(needed);
        while (picks.Count < needed)
        {
            var week = weeks
                .Where(w => w.Free.Count > 0)
                .OrderBy(w => w.OfficeDays)
                .FirstOrDefault();

            if (week is null)
            {
                break;
            }

            picks.Add(week.Free.Dequeue());
            week.OfficeDays++;
        }

        picks.Sort();
        return picks;
    }

    /// <summary>
    /// Returns whether a day may be added to a suggestion, by the user or by <see cref="Suggest"/>.
    /// </summary>
    /// <param name="day">The calendar cell, or null for an empty slot.</param>
    /// <remarks>
    /// Same rule as the summary's available days, so "available" never promises more days than
    /// a suggestion can use.
    /// </remarks>
    /// <returns>True for an unmarked workday or half-day eve of this month after today.</returns>
    public static bool IsCandidate(CalendarDay? day) =>
        day is { CanBeMarked: true, Status: DayStatus.Home, IsPast: false, IsToday: false, IsInMonth: true };

    private sealed class WeekPlan(int officeDays, Queue<DateOnly> free)
    {
        public int OfficeDays { get; set; } = officeDays;

        public Queue<DateOnly> Free { get; } = free;
    }
}
