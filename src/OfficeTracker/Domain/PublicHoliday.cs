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

    /// <summary>Gets or sets where the row comes from; see <see cref="HolidaySource"/>.</summary>
    public HolidaySource Source { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the user removed the holiday. The row is kept so the
    /// built-in catalog does not add the date again; hidden holidays are ignored everywhere else.
    /// </summary>
    public bool IsHidden { get; set; }

    /// <summary>Returns whether the name and flags are the same as another holiday's.</summary>
    /// <param name="other">The holiday to compare with.</param>
    /// <returns>True when only the date-independent details match.</returns>
    public bool HasSameDetails(PublicHoliday other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return Name == other.Name && IsHalfDay == other.IsHalfDay && IsProvisional == other.IsProvisional;
    }
}
