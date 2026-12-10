using OfficeTracker.Domain;

namespace OfficeTracker.Application.Summaries;

/// <summary>
/// Pure calculation of a month's office target and progress. Has no I/O so it can be unit tested.
/// </summary>
public static class MonthlySummaryCalculator
{
    public static MonthlySummary Calculate(
        int year,
        int month,
        IEnumerable<DayEntry> entries,
        IEnumerable<PublicHoliday> holidays,
        TrackerSettings settings,
        DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(entries);
        ArgumentNullException.ThrowIfNull(holidays);
        ArgumentNullException.ThrowIfNull(settings);

        var firstDay = new DateOnly(year, month, 1);
        var lastDay = firstDay.AddMonths(1).AddDays(-1);
        var start = firstDay > settings.TrackingStartDate ? firstDay : settings.TrackingStartDate;

        if (start > lastDay)
        {
            return new MonthlySummary(year, month, false, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, SummaryStatus.NotTracked);
        }

        var holidaysByDate = holidays.ToDictionary(h => h.Date);
        var entriesByDate = entries
            .Where(e => e.Date >= start && e.Date <= lastDay)
            .ToDictionary(e => e.Date);

        decimal workingDays = 0, annualLeave = 0, sickLeave = 0;
        int attended = 0, planned = 0, available = 0;

        for (var day = start; day <= lastDay; day = day.AddDays(1))
        {
            var weight = WorkingWeight(day, holidaysByDate);
            if (weight == 0m)
            {
                continue;
            }

            workingDays += weight;
            var status = entriesByDate.TryGetValue(day, out var entry) ? entry.Status : DayStatus.Home;

            switch (status)
            {
                case DayStatus.AnnualLeave:
                    annualLeave += weight;
                    break;
                case DayStatus.SickLeave:
                    sickLeave += weight;
                    break;
                case DayStatus.Office when day <= today:
                    attended++;
                    break;
                case DayStatus.Office:
                    planned++;
                    break;
                case DayStatus.Home when day > today:
                    available++;
                    break;
            }
        }

        var baseDays = workingDays
            - (settings.ExcludeAnnualLeaveFromBase ? annualLeave : 0m)
            - (settings.ExcludeSickLeaveFromBase ? sickLeave : 0m);
        var exactTarget = baseDays * settings.OfficeRatio;
        var target = TargetPolicy.RoundTarget(exactTarget, settings.RoundingTolerance);
        var remaining = Math.Max(0, target - attended - planned);

        var summaryStatus = (attended >= target, remaining == 0, remaining <= available) switch
        {
            (true, _, _) => SummaryStatus.Achieved,
            (_, true, _) => SummaryStatus.OnTrack,
            (_, _, true) => SummaryStatus.NeedsPlanning,
            _ => SummaryStatus.Unreachable,
        };

        return new MonthlySummary(
            year,
            month,
            true,
            workingDays,
            annualLeave,
            sickLeave,
            baseDays,
            exactTarget,
            target,
            attended,
            planned,
            remaining,
            available,
            summaryStatus);
    }

    /// <summary>
    /// Returns how much of a working day the date is: 0 for weekends and full holidays,
    /// 0.5 for half-day holidays, otherwise 1.
    /// </summary>
    /// <param name="date">The day to evaluate.</param>
    /// <param name="holidaysByDate">Holidays keyed by date.</param>
    /// <returns>The working weight of the day.</returns>
    public static decimal WorkingWeight(DateOnly date, IReadOnlyDictionary<DateOnly, PublicHoliday> holidaysByDate)
    {
        ArgumentNullException.ThrowIfNull(holidaysByDate);

        if (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
        {
            return 0m;
        }

        if (holidaysByDate.TryGetValue(date, out var holiday))
        {
            return holiday.IsHalfDay ? 0.5m : 0m;
        }

        return 1m;
    }
}
