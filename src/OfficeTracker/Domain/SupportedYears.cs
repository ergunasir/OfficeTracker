namespace OfficeTracker.Domain;

/// <summary>
/// The years the app works with. Dates outside this range are rejected and navigation stops at its ends.
/// </summary>
public static class SupportedYears
{
    public const int First = 2000;

    public const int Last = 2100;

    public static bool Contains(int year) => year is >= First and <= Last;

    public static bool Contains(DateOnly date) => Contains(date.Year);

    /// <summary>Clamps a year into the supported range.</summary>
    /// <param name="year">Any year.</param>
    /// <returns>The nearest supported year.</returns>
    public static int Clamp(int year) => Math.Clamp(year, First, Last);
}
