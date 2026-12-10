using OfficeTracker.Domain;

namespace OfficeTracker.Application;

/// <summary>
/// Access to tracker data. Implemented by the infrastructure layer.
/// </summary>
public interface ITrackerRepository
{
    Task<IReadOnlyList<DayEntry>> GetEntriesAsync(DateOnly firstDay, DateOnly lastDay, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PublicHoliday>> GetHolidaysAsync(DateOnly firstDay, DateOnly lastDay, CancellationToken cancellationToken = default);

    Task<TrackerSettings> GetSettingsAsync(CancellationToken cancellationToken = default);

    /// <summary>Inserts the entry, or replaces the existing entry for the same date.</summary>
    /// <param name="entry">The entry to store.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>A task that completes when the entry is stored.</returns>
    Task SaveEntryAsync(DayEntry entry, CancellationToken cancellationToken = default);

    /// <summary>Removes the entry for the date, if there is one.</summary>
    /// <param name="day">The date to clear.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>A task that completes when the entry is removed.</returns>
    Task DeleteEntryAsync(DateOnly day, CancellationToken cancellationToken = default);

    /// <summary>Stores the settings row.</summary>
    /// <param name="settings">The settings to store.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>A task that completes when the settings are stored.</returns>
    Task SaveSettingsAsync(TrackerSettings settings, CancellationToken cancellationToken = default);

    /// <summary>Inserts the holiday, or replaces one; the date is the key, so a moved holiday drops its old date.</summary>
    /// <param name="holiday">The holiday to store.</param>
    /// <param name="previousDate">The date the holiday had before an edit, or null for a new holiday.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>A task that completes when the holiday is stored.</returns>
    Task SaveHolidayAsync(PublicHoliday holiday, DateOnly? previousDate, CancellationToken cancellationToken = default);

    /// <summary>Removes the holiday on the date, if there is one.</summary>
    /// <param name="day">The holiday's date.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>A task that completes when the holiday is removed.</returns>
    Task DeleteHolidayAsync(DateOnly day, CancellationToken cancellationToken = default);

    /// <summary>Replaces every entry, holiday and the settings in one transaction.</summary>
    /// <param name="settings">The new settings.</param>
    /// <param name="holidays">The new holidays.</param>
    /// <param name="entries">The new entries.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>A task that completes when the data is replaced.</returns>
    Task ReplaceAllAsync(
        TrackerSettings settings,
        IReadOnlyCollection<PublicHoliday> holidays,
        IReadOnlyCollection<DayEntry> entries,
        CancellationToken cancellationToken = default);
}
