using System.Collections;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using OfficeTracker.Localization;

namespace OfficeTracker.Tests;

/// <summary>
/// Guards the UI translations: same keys in every language, same placeholders, no dangling keys in code.
/// </summary>
public sealed partial class LocalizationTests
{
    private static readonly ResourceManager Resources =
        new("OfficeTracker.Resources.SharedResource", typeof(SharedResource).Assembly);

    public static TheoryData<string> TranslatedCultures =>
        [.. Cultures.Supported.Where(c => c != Cultures.Default)];

    [Theory]
    [MemberData(nameof(TranslatedCultures))]
    public void EveryKey_IsTranslated(string culture)
    {
        var english = Load(CultureInfo.InvariantCulture);
        var translated = Load(CultureInfo.GetCultureInfo(culture));

        var missing = english.Keys.Where(k => string.IsNullOrWhiteSpace(translated.GetValueOrDefault(k))).ToList();
        var extra = translated.Keys.Except(english.Keys).ToList();

        Assert.Empty(missing);
        Assert.Empty(extra);
    }

    [Theory]
    [MemberData(nameof(TranslatedCultures))]
    public void Translations_KeepThePlaceholders(string culture)
    {
        var english = Load(CultureInfo.InvariantCulture);
        var translated = Load(CultureInfo.GetCultureInfo(culture));

        var mismatched = english
            .Where(e => translated.ContainsKey(e.Key) && !Placeholders(e.Value).SetEquals(Placeholders(translated[e.Key])))
            .Select(e => e.Key)
            .ToList();

        Assert.Empty(mismatched);
    }

    [Fact]
    public void EveryKeyUsedInComponents_Exists()
    {
        var english = Load(CultureInfo.InvariantCulture);
        var sourceRoot = Path.Combine(RepositoryRoot(), "src", "OfficeTracker");
        var files = Directory.EnumerateFiles(sourceRoot, "*.*", SearchOption.AllDirectories)
            .Where(f => f.EndsWith(".razor", StringComparison.Ordinal) || f.EndsWith(".cs", StringComparison.Ordinal))
            .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal));

        var missing = new List<string>();
        foreach (var file in files)
        {
            var text = File.ReadAllText(file);
            foreach (Match match in LiteralKey().Matches(text))
            {
                var key = match.Groups["key"].Value;
                var keys = match.Groups["plural"].Success ? [$"{key}.One", $"{key}.Other"] : new[] { key };
                missing.AddRange(keys.Where(k => !english.ContainsKey(k)).Select(k => $"{Path.GetFileName(file)}: {k}"));
            }
        }

        Assert.Empty(missing);
    }

    [Theory]
    [InlineData(typeof(OfficeTracker.Domain.DayStatus), "Status")]
    [InlineData(typeof(OfficeTracker.Application.Entries.DayNotMarkableReason), "Error")]
    [InlineData(typeof(OfficeTracker.Application.Summaries.MonthProgress), "Progress")]
    [InlineData(typeof(OfficeTracker.Application.Settings.SettingsError), "SettingsError")]
    [InlineData(typeof(OfficeTracker.Application.Backup.BackupError), "BackupError")]
    public void EnumsDisplayedByKey_HaveAKeyPerValue(Type enumType, string prefix)
    {
        var english = Load(CultureInfo.InvariantCulture);

        var missing = Enum.GetNames(enumType).Select(n => $"{prefix}.{n}").Where(k => !english.ContainsKey(k)).ToList();

        Assert.Empty(missing);
    }

    private static Dictionary<string, string> Load(CultureInfo culture)
    {
        var set = Resources.GetResourceSet(culture, createIfNotExists: true, tryParents: false)
            ?? throw new InvalidOperationException($"No resources for '{culture.Name}'.");
        return set.Cast<DictionaryEntry>().ToDictionary(e => (string)e.Key, e => (string)e.Value!);
    }

    private static HashSet<string> Placeholders(string text) =>
        [.. PlaceholderPattern().Matches(text).Select(m => m.Value)];

    private static string RepositoryRoot([CallerFilePath] string thisFile = "") =>
        Path.GetFullPath(Path.Combine(Path.GetDirectoryName(thisFile)!, "..", ".."));

    // L["Key"] / l["Key"], with or without args, and Plural(l, "Key", n); keys built at runtime (Status.*, Error.*) are covered above.
    [GeneratedRegex("""(?:\b[Ll]\[\s*"(?<key>[A-Za-z]+(?:\.[A-Za-z]+)+)"|Plural\(\s*\w+\s*,\s*"(?<plural>(?<key>[A-Za-z]+(?:\.[A-Za-z]+)+))")""")]
    private static partial Regex LiteralKey();

    [GeneratedRegex(@"\{\d+\}")]
    private static partial Regex PlaceholderPattern();
}
