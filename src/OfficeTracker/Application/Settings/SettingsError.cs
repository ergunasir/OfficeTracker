namespace OfficeTracker.Application.Settings;

/// <summary>
/// Why settings or a holiday could not be saved.
/// </summary>
public enum SettingsError
{
    /// <summary>The office ratio must be above 0% and at most 100%.</summary>
    RatioOutOfRange,

    /// <summary>The rounding tolerance must be at least 0 and below 1.</summary>
    ToleranceOutOfRange,

    /// <summary>A holiday needs a name in at least one language.</summary>
    HolidayNameRequired,

    /// <summary>A holiday name is longer than the database allows.</summary>
    HolidayNameTooLong,

    /// <summary>A holiday name is in a language the app does not ship, or two names share a language.</summary>
    HolidayLanguageInvalid,

    /// <summary>Another holiday already uses the date.</summary>
    HolidayDateTaken,

    /// <summary>A ratio or tolerance has more than three decimal places, which the database cannot store.</summary>
    TooManyDecimals,

    /// <summary>A date is outside the supported years (<see cref="Domain.SupportedYears"/>).</summary>
    DateOutOfRange,
}
