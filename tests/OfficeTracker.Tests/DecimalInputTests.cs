using System.Globalization;
using OfficeTracker.Components.Settings;

namespace OfficeTracker.Tests;

public sealed class DecimalInputTests
{
    [Theory]
    [InlineData("tr", "0,1", "0.1")]
    [InlineData("tr", " 35,5 ", "35.5")]
    [InlineData("en", "0.125", "0.125")]
    [InlineData("en", "35", "35")]
    [InlineData("en", "-5", "-5")]
    public void TryParse_ReadsNumbersInTheUiLanguage(string culture, string text, string expected)
    {
        Assert.True(DecimalInput.TryParse(text, CultureInfo.GetCultureInfo(culture), out var value));
        Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), value);
    }

    [Theory]
    [InlineData("0.1")]
    [InlineData("1.000")]
    [InlineData("0.125")]
    public void TryParse_InTurkish_DoesNotReadAPointAsADecimalSeparator(string text) =>
        Assert.False(DecimalInput.TryParse(text, CultureInfo.GetCultureInfo("tr"), out _));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("1e1")]
    [InlineData("abc")]
    [InlineData("0,1")]
    public void TryParse_RejectsEmptyAndUnreadableText(string? text) =>
        Assert.False(DecimalInput.TryParse(text, CultureInfo.GetCultureInfo("en"), out _));

    [Theory]
    [InlineData("tr", "0.1", "0,1")]
    [InlineData("en", "0.1", "0.1")]
    [InlineData("en", "35.000", "35")]
    public void Format_DropsTrailingZeros(string culture, string value, string expected) =>
        Assert.Equal(expected, DecimalInput.Format(decimal.Parse(value, CultureInfo.InvariantCulture), CultureInfo.GetCultureInfo(culture)));
}
