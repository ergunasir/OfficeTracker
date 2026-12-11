namespace OfficeTracker.Domain;

/// <summary>
/// The languages the app ships in. Holiday names are stored per language, and English is the fallback
/// whenever a text is missing in the language being shown.
/// </summary>
public static class Languages
{
    public const string Default = "en";

    public const string Turkish = "tr";

    public static readonly IReadOnlyList<string> Supported = [Default, Turkish];

    public static bool IsSupported(string? language) =>
        language is not null && Supported.Contains(language, StringComparer.OrdinalIgnoreCase);
}
