using OfficeTracker.Domain;

namespace OfficeTracker.Application.Holidays;

/// <summary>
/// An official holiday name in every language the app ships in.
/// </summary>
/// <param name="English">The English name.</param>
/// <param name="Turkish">The official Turkish name, as Diyanet publishes it.</param>
public sealed record CatalogName(string English, string Turkish)
{
    /// <summary>Combines two holidays that fall on the same day into one name.</summary>
    /// <param name="other">The second holiday.</param>
    /// <returns>Both names, joined with a slash in each language.</returns>
    public CatalogName And(CatalogName other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return new($"{English} / {other.English}", $"{Turkish} / {other.Turkish}");
    }

    /// <summary>Returns one stored name per language.</summary>
    /// <returns>The English and Turkish names.</returns>
    public List<HolidayName> ToNames() => [new(Languages.Default, English), new(Languages.Turkish, Turkish)];
}
