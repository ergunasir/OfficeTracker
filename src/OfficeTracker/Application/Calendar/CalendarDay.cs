using OfficeTracker.Domain;

namespace OfficeTracker.Application.Calendar;

/// <summary>
/// A weekday cell in the month grid.
/// </summary>
/// <param name="Date">The date.</param>
/// <param name="Kind">Whether the day can be marked.</param>
/// <param name="Status">The marked status; <see cref="DayStatus.Home"/> when unmarked.</param>
/// <param name="HolidayNames">Names of the holiday on this date in each language, or null when it is no holiday.</param>
/// <param name="IsToday">True for today.</param>
/// <param name="IsPast">True for days before today.</param>
/// <param name="IsInMonth">
/// False for a day of the previous or next month shown to fill the first or last row; such days show their
/// own data but do not count towards this month.
/// </param>
public sealed record CalendarDay(
    DateOnly Date,
    DayKind Kind,
    DayStatus Status,
    IReadOnlyList<HolidayName>? HolidayNames,
    bool IsToday,
    bool IsPast,
    bool IsInMonth = true)
{
    public bool CanBeMarked => Kind is DayKind.Workday or DayKind.HalfDayHoliday;
}
