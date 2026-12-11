using OfficeTracker.Domain;

namespace OfficeTracker.Components.Calendar;

/// <summary>
/// Builds calendar links. The current month lives at the bare root so the everyday address
/// stays clean; other months get a /year/month path so refresh, back and bookmarks keep working.
/// </summary>
public static class MonthLinks
{
    public static string Href(int year, int month, DateOnly today) =>
        IsCurrent(year, month, today) ? "/" : $"/{year}/{month}";

    public static bool IsCurrent(int year, int month, DateOnly today) =>
        year == today.Year && month == today.Month;

    /// <summary>
    /// Returns the one address of the month a /year/month URL names, so "/2026/03" and "/02026/3" can
    /// be sent to "/2026/3"; null when the month is outside <see cref="SupportedYears"/> or not 1–12.
    /// </summary>
    /// <param name="year">The year from the URL.</param>
    /// <param name="month">The month from the URL.</param>
    /// <param name="today">Today's date; the current month's address is "/".</param>
    /// <returns>The canonical address, or null for a month the app does not show.</returns>
    public static string? Canonical(int year, int month, DateOnly today) =>
        SupportedYears.Contains(year) && month is >= 1 and <= 12 ? Href(year, month, today) : null;

    /// <summary>Returns the address of the month <paramref name="offset"/> months away, or null past the supported years.</summary>
    /// <param name="year">The shown year.</param>
    /// <param name="month">The shown month.</param>
    /// <param name="offset">How many months to move, e.g. -1 or 1.</param>
    /// <param name="today">Today's date.</param>
    /// <returns>The address, or null when navigation stops there.</returns>
    public static string? Adjacent(int year, int month, int offset, DateOnly today)
    {
        var target = new DateOnly(year, month, 1).AddMonths(offset);
        return SupportedYears.Contains(target.Year) ? Href(target.Year, target.Month, today) : null;
    }
}
