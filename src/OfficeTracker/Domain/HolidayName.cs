namespace OfficeTracker.Domain;

/// <summary>
/// A holiday's name in one language, as the user or the built-in catalog wrote it.
/// </summary>
/// <param name="language">A code from <see cref="Languages.Supported"/>, such as "en" or "tr".</param>
/// <param name="name">The name in that language.</param>
public sealed class HolidayName(string language, string name)
{
    public string Language { get; private set; } = language;

    public string Name { get; set; } = name;

    /// <summary>
    /// Picks the name to show: the one in <paramref name="language"/>, else the English one, else the
    /// first one stored. The names are stored texts; nothing is translated here.
    /// </summary>
    /// <param name="names">The holiday's names.</param>
    /// <param name="language">The language being shown.</param>
    /// <returns>The name, or an empty string when there is none.</returns>
    public static string Pick(IEnumerable<HolidayName> names, string language)
    {
        ArgumentNullException.ThrowIfNull(names);

        var list = names as IReadOnlyCollection<HolidayName> ?? [.. names];
        return (Find(list, language)
            ?? Find(list, Languages.Default)
            ?? list.OrderBy(n => n.Language, StringComparer.Ordinal).FirstOrDefault())?.Name
            ?? string.Empty;
    }

    private static HolidayName? Find(IEnumerable<HolidayName> names, string language) =>
        names.FirstOrDefault(n => string.Equals(n.Language, language, StringComparison.OrdinalIgnoreCase));
}
