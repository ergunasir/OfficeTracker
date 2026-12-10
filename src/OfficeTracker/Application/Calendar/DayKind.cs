namespace OfficeTracker.Application.Calendar;

/// <summary>
/// Whether a weekday can be marked, and how much it counts.
/// </summary>
public enum DayKind
{
    /// <summary>A full working day.</summary>
    Workday,

    /// <summary>A holiday eve; half a working day that can still be marked.</summary>
    HalfDayHoliday,

    /// <summary>A full public holiday; cannot be marked.</summary>
    Holiday,

    /// <summary>Before the tracking start date; cannot be marked.</summary>
    Untracked,
}
