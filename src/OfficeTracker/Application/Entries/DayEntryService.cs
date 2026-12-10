using OfficeTracker.Application.Calendar;
using OfficeTracker.Domain;

namespace OfficeTracker.Application.Entries;

/// <summary>
/// Marks days. Only weekdays from the tracking start date that are not full holidays can be marked.
/// </summary>
/// <param name="repository">Storage for entries.</param>
public sealed class DayEntryService(ITrackerRepository repository)
{
    /// <summary>Marks one day; see <see cref="SetStatusesAsync"/>.</summary>
    /// <param name="date">The day to mark.</param>
    /// <param name="status">The status to set; <see cref="DayStatus.Home"/> clears the day.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>A task that completes when the day is saved.</returns>
    public Task SetStatusAsync(DateOnly date, DayStatus status, CancellationToken cancellationToken = default) =>
        SetStatusesAsync([date], status, cancellationToken);

    /// <summary>
    /// Marks several days with the same status. Every day is checked first and the days are saved in
    /// one transaction, so an accepted suggestion is stored completely or not at all.
    /// </summary>
    /// <param name="dates">The days to mark.</param>
    /// <param name="status">The status to set; <see cref="DayStatus.Home"/> clears the days.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>A task that completes when every day is saved.</returns>
    /// <exception cref="DayNotMarkableException">The first day that cannot be marked; nothing is saved.</exception>
    public async Task SetStatusesAsync(IEnumerable<DateOnly> dates, DayStatus status, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dates);

        var days = dates.Distinct().Order().ToList();
        if (days.Count == 0)
        {
            return;
        }

        if (days.FirstOrDefault(d => MonthViewBuilder.WeekdaySlot(d) is null) is var weekend && weekend != default)
        {
            throw new DayNotMarkableException(weekend, DayNotMarkableReason.Weekend);
        }

        var settings = await repository.GetSettingsAsync(cancellationToken);
        if (days[0] < settings.TrackingStartDate)
        {
            throw new DayNotMarkableException(days[0], DayNotMarkableReason.BeforeTrackingStart);
        }

        var holidays = await repository.GetHolidaysAsync(days[0], days[^1], cancellationToken);
        var fullHolidays = holidays.Where(h => !h.IsHalfDay).Select(h => h.Date).ToHashSet();
        if (days.FirstOrDefault(fullHolidays.Contains) is var holiday && holiday != default)
        {
            throw new DayNotMarkableException(holiday, DayNotMarkableReason.Holiday);
        }

        await repository.SetEntriesAsync(days, status, cancellationToken);
    }
}
