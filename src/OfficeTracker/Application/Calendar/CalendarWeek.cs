namespace OfficeTracker.Application.Calendar;

/// <summary>
/// One Monday-to-Friday row of the month grid.
/// </summary>
/// <param name="Days">Five slots, Monday first; null where the slot falls outside the month.</param>
/// <param name="Index">Position of the row within the month, starting at 1.</param>
/// <param name="IsoWeek">ISO 8601 week number (weeks start on Monday; week 1 contains the first Thursday).</param>
/// <param name="OfficeDays">Office days marked in this row.</param>
public sealed record CalendarWeek(IReadOnlyList<CalendarDay?> Days, int Index, int IsoWeek, int OfficeDays);
