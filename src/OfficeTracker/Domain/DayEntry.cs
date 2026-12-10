namespace OfficeTracker.Domain;

/// <summary>
/// A day the user has explicitly marked. One entry per date.
/// </summary>
public sealed class DayEntry
{
    public DateOnly Date { get; set; }

    public DayStatus Status { get; set; }

    public string? Note { get; set; }
}
