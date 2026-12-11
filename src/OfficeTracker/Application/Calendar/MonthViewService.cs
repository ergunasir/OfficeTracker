namespace OfficeTracker.Application.Calendar;

/// <summary>
/// Loads a month's data and builds the view the month page renders.
/// </summary>
/// <param name="repository">Source of entries, holidays and settings.</param>
/// <param name="timeProvider">Clock used to decide which days are in the past.</param>
public sealed class MonthViewService(ITrackerRepository repository, TimeProvider timeProvider)
{
    public DateOnly Today => DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);

    public async Task<MonthView> GetAsync(int year, int month, CancellationToken cancellationToken = default)
    {
        // The grid also shows the neighbouring months' days in its first and last rows.
        var (firstDay, lastDay) = MonthViewBuilder.GridRange(year, month);

        var entries = await repository.GetEntriesAsync(firstDay, lastDay, cancellationToken);
        var holidays = await repository.GetHolidaysAsync(firstDay, lastDay, cancellationToken);
        var settings = await repository.GetSettingsAsync(cancellationToken);

        return MonthViewBuilder.Build(year, month, entries, holidays, settings, Today);
    }
}
