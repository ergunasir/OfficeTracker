using OfficeTracker.Domain;

namespace OfficeTracker.Tests;

public sealed class TargetPolicyTests
{
    [Theory]
    [InlineData("8.05", "0.1", 8)]
    [InlineData("6.3", "0.1", 7)]
    [InlineData("3.85", "0.1", 4)]
    [InlineData("7", "0.1", 7)]
    [InlineData("7.09", "0.1", 7)]
    [InlineData("7.1", "0.1", 8)]
    [InlineData("8.05", "0", 9)]
    [InlineData("0", "0.1", 0)]
    public void RoundTarget_RoundsUpUnlessFractionIsBelowTolerance(string exact, string tolerance, int expected)
    {
        var result = TargetPolicy.RoundTarget(decimal.Parse(exact, System.Globalization.CultureInfo.InvariantCulture), decimal.Parse(tolerance, System.Globalization.CultureInfo.InvariantCulture));

        Assert.Equal(expected, result);
    }

    [Fact]
    public void RoundTarget_NegativeTarget_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => TargetPolicy.RoundTarget(-1m, 0.1m));
    }
}
