using OfficeTracker.Domain;

namespace OfficeTracker.Application.Calendar;

/// <summary>
/// A weekday cell in the month grid.
/// </summary>
/// <param name="Date">The date.</param>
/// <param name="Kind">Whether the day can be marked.</param>
/// <param name="Status">The marked status; <see cref="DayStatus.Home"/> when unmarked.</param>
/// <param name="HolidayName">Name of the holiday on this date, if any.</param>
/// <param name="IsToday">True for today.</param>
/// <param name="IsPast">True for days before today.</param>
public sealed record CalendarDay(
    DateOnly Date,
    DayKind Kind,
    DayStatus Status,
    string? HolidayName,
    bool IsToday,
    bool IsPast)
{
    public bool CanBeMarked => Kind is DayKind.Workday or DayKind.HalfDayHoliday;
}
