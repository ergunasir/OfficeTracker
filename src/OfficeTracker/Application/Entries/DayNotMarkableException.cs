namespace OfficeTracker.Application.Entries;

/// <summary>
/// Why a day cannot be marked. The UI turns this into a localized message.
/// </summary>
public enum DayNotMarkableReason
{
    /// <summary>Saturday or Sunday.</summary>
    Weekend,

    /// <summary>A full public holiday.</summary>
    Holiday,

    /// <summary>Before the tracking start date.</summary>
    BeforeTrackingStart,
}

/// <summary>
/// Thrown when a day that does not count as a working day is marked.
/// </summary>
public sealed class DayNotMarkableException : InvalidOperationException
{
    public DayNotMarkableException()
    {
    }

    public DayNotMarkableException(string message)
        : base(message)
    {
    }

    public DayNotMarkableException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public DayNotMarkableException(DateOnly day, DayNotMarkableReason reason)
        : base($"{day:yyyy-MM-dd} cannot be marked: {reason}.")
    {
        Day = day;
        Reason = reason;
    }

    public DateOnly Day { get; }

    public DayNotMarkableReason Reason { get; }
}
