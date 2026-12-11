namespace OfficeTracker.Domain;

/// <summary>
/// An official holiday. Half-day holidays (eves) count as half a working day.
/// </summary>
public sealed class PublicHoliday
{
    public DateOnly Date { get; set; }

    /// <summary>
    /// Gets the holiday's names, at most one per language. Change them with <see cref="SetNames"/>,
    /// which keeps the stored rows in place.
    /// </summary>
    public List<HolidayName> Names { get; init; } = [];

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

    /// <summary>Returns the name to show in a language; see <see cref="HolidayName.Pick"/>.</summary>
    /// <param name="language">The language being shown.</param>
    /// <returns>The name.</returns>
    public string NameFor(string language) => HolidayName.Pick(Names, language);

    /// <summary>
    /// Replaces the names: existing languages are updated in place, new ones added, missing ones removed.
    /// </summary>
    /// <param name="names">The new names, at most one per language.</param>
    public void SetNames(IEnumerable<HolidayName> names)
    {
        ArgumentNullException.ThrowIfNull(names);

        var wanted = names.ToList();
        Names.RemoveAll(n => !wanted.Exists(w => SameLanguage(w, n)));
        foreach (var name in wanted)
        {
            var existing = Names.Find(n => SameLanguage(n, name));
            if (existing is null)
            {
                Names.Add(new HolidayName(name.Language, name.Name));
            }
            else
            {
                existing.Name = name.Name;
            }
        }
    }

    /// <summary>Returns whether the names and flags are the same as another holiday's.</summary>
    /// <param name="other">The holiday to compare with.</param>
    /// <returns>True when only the date-independent details match.</returns>
    public bool HasSameDetails(PublicHoliday other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return IsHalfDay == other.IsHalfDay
            && IsProvisional == other.IsProvisional
            && Names.Count == other.Names.Count
            && Names.TrueForAll(n => other.Names.Exists(o => SameLanguage(o, n) && o.Name == n.Name));
    }

    private static bool SameLanguage(HolidayName a, HolidayName b) =>
        string.Equals(a.Language, b.Language, StringComparison.OrdinalIgnoreCase);
}
