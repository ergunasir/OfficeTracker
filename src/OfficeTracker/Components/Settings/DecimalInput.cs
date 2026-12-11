using System.Globalization;

namespace OfficeTracker.Components.Settings;

/// <summary>
/// Reads and writes the decimal fields of the settings forms as text in the UI language, so "0,1" works
/// in Turkish and "0.1" in English. The browser's number input is not used: it formats and validates in
/// the browser's language and turns anything it cannot read into an empty value.
/// </summary>
public static class DecimalInput
{
    // No thousands separators or exponents: "1e1" or "1.000" are not ratios anyone means to type.
    private const NumberStyles Styles =
        NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;

    /// <summary>
    /// Parses a number written in <paramref name="culture"/> only. A point is not taken as a decimal
    /// separator in Turkish: there it groups thousands, so "1.000" would silently become 1.
    /// </summary>
    /// <param name="text">The text from the input.</param>
    /// <param name="culture">The UI culture.</param>
    /// <param name="value">The number, when the text is one.</param>
    /// <returns>False for empty or unreadable text.</returns>
    public static bool TryParse(string? text, CultureInfo culture, out decimal value)
    {
        value = 0m;
        return !string.IsNullOrWhiteSpace(text) && decimal.TryParse(text, Styles, culture, out value);
    }

    /// <summary>Writes a number without trailing zeros, such as "35" or "0,1".</summary>
    /// <param name="value">The number.</param>
    /// <param name="culture">The UI culture.</param>
    /// <returns>The text for the input.</returns>
    public static string Format(decimal value, CultureInfo culture) => value.ToString("0.###", culture);
}
