using OfficeTracker.Application.Calendar;
using OfficeTracker.Domain;

namespace OfficeTracker.Application.Entries;

/// <summary>
/// Marks days. Only weekdays from the tracking start date that are not full holidays can be marked.
/// </summary>
/// <param name="repository">Storage for entries.</param>
public sealed class DayEntryService(ITrackerRepository repository)
{
    public async Task SetStatusAsync(DateOnly date, DayStatus status, CancellationToken cancellationToken = default)
    {
        if (MonthViewBuilder.WeekdaySlot(date) is null)
        {
            throw new DayNotMarkableException(date, DayNotMarkableReason.Weekend);
        }

        var settings = await repository.GetSettingsAsync(cancellationToken);
        if (date < settings.TrackingStartDate)
        {
            throw new DayNotMarkableException(date, DayNotMarkableReason.BeforeTrackingStart);
        }

        var holidays = await repository.GetHolidaysAsync(date, date, cancellationToken);
        if (holidays.Any(h => !h.IsHalfDay))
        {
            throw new DayNotMarkableException(date, DayNotMarkableReason.Holiday);
        }

        // Home is the default, so it is stored as the absence of an entry.
        if (status == DayStatus.Home)
        {
            await repository.DeleteEntryAsync(date, cancellationToken);
            return;
        }

        await repository.SaveEntryAsync(new DayEntry { Date = date, Status = status }, cancellationToken);
    }

    /// <summary>
    /// Marks several days with the same status, checking each one like <see cref="SetStatusAsync"/>.
    /// </summary>
    /// <param name="dates">The days to mark.</param>
    /// <param name="status">The status to set.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>A task that completes when every day is saved.</returns>
    public async Task SetStatusesAsync(IEnumerable<DateOnly> dates, DayStatus status, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dates);

        foreach (var date in dates)
        {
            await SetStatusAsync(date, status, cancellationToken);
        }
    }
}
