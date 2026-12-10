using OfficeTracker.Localization;

namespace OfficeTracker.Tests;

public sealed class CulturesTests
{
    [Theory]
    [InlineData("/")]
    [InlineData("/2027/3")]
    [InlineData("/settings")]
    public void IsLocalPath_AcceptsSitePaths(string url) => Assert.True(Cultures.IsLocalPath(url));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("2027/3")]
    [InlineData("//evil.example")]
    [InlineData("/\\evil.example")]
    [InlineData("/\t/evil.example")]
    [InlineData("https://evil.example")]
    public void IsLocalPath_RejectsEverythingElse(string? url) => Assert.False(Cultures.IsLocalPath(url));
}
