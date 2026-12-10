namespace OfficeTracker.Domain;

/// <summary>
/// An official holiday. Half-day holidays (eves) count as half a working day.
/// </summary>
public sealed class PublicHoliday
{
    public DateOnly Date { get; set; }

    public required string Name { get; set; }

    public bool IsHalfDay { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the date is not official yet,
    /// e.g. religious holidays announced later. Shown with a badge so it can be checked and fixed.
    /// </summary>
    public bool IsProvisional { get; set; }
}
