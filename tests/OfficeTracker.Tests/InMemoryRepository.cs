using OfficeTracker.Application;
using OfficeTracker.Application.Holidays;
using OfficeTracker.Domain;

namespace OfficeTracker.Tests;

/// <summary>
/// Dictionary-backed repository for service tests.
/// </summary>
internal sealed class InMemoryRepository : ITrackerRepository
{
    public Dictionary<DateOnly, DayEntry> Entries { get; } = [];

    /// <summary>Gets every stored holiday, hidden ones included.</summary>
    public List<PublicHoliday> Holidays { get; } = [];

    /// <summary>Gets the holidays the app shows, as <see cref="GetHolidaysAsync"/> returns them.</summary>
    public IEnumerable<PublicHoliday> VisibleHolidays => Holidays.Where(h => !h.IsHidden);

    public TrackerSettings Settings { get; set; } = TestSettings.Create();

    public Task<IReadOnlyList<DayEntry>> GetEntriesAsync(DateOnly firstDay, DateOnly lastDay, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<DayEntry>>([.. Entries.Values.Where(e => e.Date >= firstDay && e.Date <= lastDay).OrderBy(e => e.Date)]);

    public Task<IReadOnlyList<PublicHoliday>> GetHolidaysAsync(DateOnly firstDay, DateOnly lastDay, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<PublicHoliday>>([.. VisibleHolidays.Where(h => h.Date >= firstDay && h.Date <= lastDay).OrderBy(h => h.Date)]);

    public Task<TrackerSettings> GetSettingsAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(Settings);

    public Task SetEntriesAsync(IReadOnlyCollection<DateOnly> dates, DayStatus status, CancellationToken cancellationToken = default)
    {
        foreach (var date in dates)
        {
            if (status == DayStatus.Home)
            {
                Entries.Remove(date);
            }
            else
            {
                Entries[date] = new DayEntry { Date = date, Status = status };
            }
        }

        return Task.CompletedTask;
    }

    public Task SaveSettingsAsync(TrackerSettings settings, CancellationToken cancellationToken = default)
    {
        Settings = settings;
        return Task.CompletedTask;
    }

    public Task SaveHolidayAsync(PublicHoliday holiday, DateOnly? previousDate, CancellationToken cancellationToken = default)
    {
        if (previousDate is { } previous && previous != holiday.Date)
        {
            Remove(previous);
        }

        Holidays.RemoveAll(h => h.Date == holiday.Date);
        Holidays.Add(holiday);
        return Task.CompletedTask;
    }

    public Task DeleteHolidayAsync(DateOnly day, CancellationToken cancellationToken = default)
    {
        Remove(day);
        return Task.CompletedTask;
    }

    public Task ReplaceAllAsync(
        TrackerSettings settings,
        IReadOnlyCollection<PublicHoliday> holidays,
        IReadOnlyCollection<DayEntry> entries,
        CancellationToken cancellationToken = default)
    {
        Settings = settings;
        Holidays.Clear();
        Holidays.AddRange(holidays);
        Entries.Clear();
        foreach (var entry in entries)
        {
            Entries[entry.Date] = entry;
        }

        return Task.CompletedTask;
    }

    // Same rule as the real repository: catalog dates are hidden, other dates are deleted.
    private void Remove(DateOnly day)
    {
        if (HolidayCatalog.Contains(day))
        {
            Holidays.ForEach(h => h.IsHidden |= h.Date == day);
        }
        else
        {
            Holidays.RemoveAll(h => h.Date == day);
        }
    }
}
