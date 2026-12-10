namespace OfficeTracker.Application.Summaries;

/// <summary>
/// Loads a year's data and runs it through <see cref="YearlySummaryCalculator"/>.
/// </summary>
/// <param name="repository">Source of entries, holidays and settings.</param>
/// <param name="timeProvider">Clock used to decide which days are in the past.</param>
public sealed class YearlySummaryService(ITrackerRepository repository, TimeProvider timeProvider)
{
    public DateOnly Today => DateOnly.FromDateTime(timeProvider.GetLocalNow().DateTime);

    public async Task<YearlySummary> GetAsync(int year, CancellationToken cancellationToken = default)
    {
        var firstDay = new DateOnly(year, 1, 1);
        var lastDay = new DateOnly(year, 12, 31);

        var entries = await repository.GetEntriesAsync(firstDay, lastDay, cancellationToken);
        var holidays = await repository.GetHolidaysAsync(firstDay, lastDay, cancellationToken);
        var settings = await repository.GetSettingsAsync(cancellationToken);

        return YearlySummaryCalculator.Calculate(year, entries, holidays, settings, Today);
    }
}
