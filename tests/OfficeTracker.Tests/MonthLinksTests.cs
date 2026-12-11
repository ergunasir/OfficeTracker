using OfficeTracker.Components.Calendar;

namespace OfficeTracker.Tests;

public sealed class MonthLinksTests
{
    private static readonly DateOnly Today = new(2026, 12, 11);

    [Theory]
    [InlineData(2026, 12, "/")]
    [InlineData(2026, 3, "/2026/3")]
    [InlineData(2000, 1, "/2000/1")]
    [InlineData(2100, 12, "/2100/12")]
    [InlineData(1999, 12, null)]
    [InlineData(2101, 1, null)]
    [InlineData(2026, 0, null)]
    [InlineData(2026, 13, null)]
    public void Canonical_GivesOneAddressPerShownMonth(int year, int month, string? expected) =>
        Assert.Equal(expected, MonthLinks.Canonical(year, month, Today));

    [Theory]
    [InlineData(2026, 11, 1, "/")]
    [InlineData(2026, 12, 1, "/2027/1")]
    [InlineData(2026, 1, -1, "/2025/12")]
    [InlineData(2000, 1, -1, null)]
    [InlineData(2100, 12, 1, null)]
    public void Adjacent_StopsAtTheSupportedYears(int year, int month, int offset, string? expected) =>
        Assert.Equal(expected, MonthLinks.Adjacent(year, month, offset, Today));
}
