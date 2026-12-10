namespace OfficeTracker.Components.Calendar;

/// <summary>
/// Builds calendar links. The current month lives at the bare root so the everyday address
/// stays clean; other months get a /year/month path so refresh, back and bookmarks keep working.
/// </summary>
internal static class MonthLinks
{
    public static string Href(int year, int month, DateOnly today) =>
        IsCurrent(year, month, today) ? "/" : $"/{year}/{month}";

    public static bool IsCurrent(int year, int month, DateOnly today) =>
        year == today.Year && month == today.Month;
}
