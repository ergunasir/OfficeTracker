namespace OfficeTracker.Application.Summaries;

public enum SummaryStatus
{
    /// <summary>The month is before the tracking start date.</summary>
    NotTracked,

    /// <summary>Attended days already meet the target.</summary>
    Achieved,

    /// <summary>Attended plus planned days meet the target.</summary>
    OnTrack,

    /// <summary>More office days must be planned, and there are enough days left.</summary>
    NeedsPlanning,

    /// <summary>Not enough working days are left to reach the target.</summary>
    Unreachable,
}
