using OfficeTracker.Domain;

namespace OfficeTracker.Application.Settings;

/// <summary>
/// Reads and changes the office policy and the holiday list.
/// </summary>
/// <param name="repository">Storage for settings and holidays.</param>
public sealed class SettingsService(ITrackerRepository repository)
{
    /// <summary>Longest holiday name the database accepts.</summary>
    public const int MaxHolidayNameLength = 100;

    /// <summary>Checks the policy values; also used when restoring a backup.</summary>
    /// <param name="settings">The settings to check.</param>
    public static void Validate(TrackerSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        if (settings.OfficeRatio is <= 0m or > 1m)
        {
            throw new SettingsValidationException(SettingsError.RatioOutOfRange);
        }

        if (settings.RoundingTolerance is < 0m or >= 1m)
        {
            throw new SettingsValidationException(SettingsError.ToleranceOutOfRange);
        }

        // Stored as numeric(4, 3): a fourth decimal would be rounded away silently (0.0004 → 0).
        if (HasMoreThanThreeDecimals(settings.OfficeRatio) || HasMoreThanThreeDecimals(settings.RoundingTolerance))
        {
            throw new SettingsValidationException(SettingsError.TooManyDecimals);
        }

        if (!SupportedYears.Contains(settings.TrackingStartDate))
        {
            throw new SettingsValidationException(SettingsError.DateOutOfRange);
        }
    }

    /// <summary>
    /// Trims the names, drops empty ones and writes language codes in lower case, so "  " counts as
    /// no name and "TR" as "tr".
    /// </summary>
    /// <param name="names">The names as entered or read from a backup.</param>
    /// <returns>The names worth storing.</returns>
    public static List<HolidayName> CleanNames(IEnumerable<HolidayName?> names)
    {
        ArgumentNullException.ThrowIfNull(names);

        var cleaned = names
            .Where(n => n is not null && !string.IsNullOrWhiteSpace(n.Name))
            .Select(n => new HolidayName(n!.Language?.Trim().ToLowerInvariant() ?? string.Empty, n.Name.Trim()));
        return [.. cleaned];
    }

    /// <summary>Checks a holiday's names and date; also used when restoring a backup.</summary>
    /// <param name="holiday">The holiday to check, with names already cleaned by <see cref="CleanNames"/>.</param>
    public static void Validate(PublicHoliday holiday)
    {
        ArgumentNullException.ThrowIfNull(holiday);

        if (holiday.Names.Count == 0)
        {
            throw new SettingsValidationException(SettingsError.HolidayNameRequired);
        }

        if (holiday.Names.Exists(n => n.Name.Length > MaxHolidayNameLength))
        {
            throw new SettingsValidationException(SettingsError.HolidayNameTooLong);
        }

        if (holiday.Names.Exists(n => !Languages.IsSupported(n.Language))
            || holiday.Names.DistinctBy(n => n.Language).Count() != holiday.Names.Count)
        {
            throw new SettingsValidationException(SettingsError.HolidayLanguageInvalid);
        }

        if (!SupportedYears.Contains(holiday.Date))
        {
            throw new SettingsValidationException(SettingsError.DateOutOfRange);
        }
    }

    public Task<TrackerSettings> GetSettingsAsync(CancellationToken cancellationToken = default) =>
        repository.GetSettingsAsync(cancellationToken);

    public async Task SaveSettingsAsync(TrackerSettings settings, CancellationToken cancellationToken = default)
    {
        Validate(settings);
        await repository.SaveSettingsAsync(settings, cancellationToken);
    }

    public Task<IReadOnlyList<PublicHoliday>> GetHolidaysAsync(int year, CancellationToken cancellationToken = default) =>
        repository.GetHolidaysAsync(new DateOnly(year, 1, 1), new DateOnly(year, 12, 31), cancellationToken);

    /// <summary>
    /// Adds a holiday, or updates one when <paramref name="previousDate"/> is given.
    /// </summary>
    /// <param name="holiday">The holiday as entered.</param>
    /// <param name="previousDate">The date being edited, or null when adding.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>
    /// The status of a mark on that tracked day which the full-day holiday now keeps from counting, so the
    /// user can be told; null when there is none.
    /// </returns>
    public async Task<DayStatus?> SaveHolidayAsync(PublicHoliday holiday, DateOnly? previousDate, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(holiday);

        var names = CleanNames(holiday.Names);
        holiday.Names.Clear();
        holiday.Names.AddRange(names);
        Validate(holiday);

        // Anything saved here is the user's version, which catalog updates leave alone.
        holiday.Source = HolidaySource.User;
        holiday.IsHidden = false;

        if (holiday.Date != previousDate)
        {
            var taken = await repository.GetHolidaysAsync(holiday.Date, holiday.Date, cancellationToken);
            if (taken.Count > 0)
            {
                throw new SettingsValidationException(SettingsError.HolidayDateTaken);
            }
        }

        await repository.SaveHolidayAsync(holiday, previousDate, cancellationToken);

        if (holiday.IsHalfDay)
        {
            return null;
        }

        var settings = await repository.GetSettingsAsync(cancellationToken);
        var entries = await repository.GetEntriesAsync(holiday.Date, holiday.Date, cancellationToken);
        return holiday.Date >= settings.TrackingStartDate && entries.Count > 0 ? entries[0].Status : null;
    }

    public Task DeleteHolidayAsync(DateOnly day, CancellationToken cancellationToken = default) =>
        repository.DeleteHolidayAsync(day, cancellationToken);

    private static bool HasMoreThanThreeDecimals(decimal value) => decimal.Round(value, 3) != value;
}
