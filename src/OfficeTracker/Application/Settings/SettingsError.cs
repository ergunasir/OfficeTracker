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

    /// <summary>A holiday needs a name.</summary>
    HolidayNameRequired,

    /// <summary>The holiday name is longer than the database allows.</summary>
    HolidayNameTooLong,

    /// <summary>Another holiday already uses the date.</summary>
    HolidayDateTaken,
}
