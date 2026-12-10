namespace OfficeTracker.Application.Summaries;

/// <summary>
/// How a month looks in the year overview.
/// </summary>
public enum MonthProgress
{
    /// <summary>The month is entirely before the tracking start date.</summary>
    NotTracked,

    /// <summary>Attended office days already meet the target.</summary>
    Achieved,

    /// <summary>The month is over and the target was not met.</summary>
    Missed,

    /// <summary>The month is current or ahead and the target is not met yet.</summary>
    Open,
}
