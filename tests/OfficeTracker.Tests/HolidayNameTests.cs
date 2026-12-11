using OfficeTracker.Domain;

namespace OfficeTracker.Tests;

public sealed class HolidayNameTests
{
    private static readonly HolidayName[] Both = [new("en", "Republic Day"), new("tr", "Cumhuriyet Bayramı")];

    [Theory]
    [InlineData("en", "Republic Day")]
    [InlineData("tr", "Cumhuriyet Bayramı")]
    [InlineData("TR", "Cumhuriyet Bayramı")]
    [InlineData("de", "Republic Day")]
    public void Pick_ReturnsTheNameInTheLanguage_OrTheEnglishOne(string language, string expected) =>
        Assert.Equal(expected, HolidayName.Pick(Both, language));

    [Fact]
    public void Pick_WithoutAnEnglishName_ReturnsTheOneThereIs() =>
        Assert.Equal("Şirket tatili", HolidayName.Pick([new("tr", "Şirket tatili")], "en"));

    [Fact]
    public void Pick_WithoutNames_ReturnsEmpty() => Assert.Equal(string.Empty, HolidayName.Pick([], "en"));

    [Fact]
    public void SetNames_UpdatesInPlace_AddsAndRemoves()
    {
        var holiday = new PublicHoliday { Date = new(2027, 1, 1), Names = [new("en", "Old"), new("tr", "Eski")] };
        var english = holiday.Names[0];

        holiday.SetNames([new("en", "New")]);

        Assert.Same(english, Assert.Single(holiday.Names));
        Assert.Equal("New", english.Name);
    }

    [Fact]
    public void HasSameDetails_ComparesEveryName()
    {
        var a = new PublicHoliday { Date = new(2027, 1, 1), Names = [new("en", "A"), new("tr", "B")] };
        var reordered = new PublicHoliday { Date = new(2027, 1, 1), Names = [new("tr", "B"), new("en", "A")] };
        var fewer = new PublicHoliday { Date = new(2027, 1, 1), Names = [new("tr", "B")] };

        Assert.True(a.HasSameDetails(reordered));
        Assert.False(a.HasSameDetails(fewer));
    }
}
