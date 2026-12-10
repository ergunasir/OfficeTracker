using OfficeTracker.Application.Summaries;

namespace OfficeTracker.Application.Calendar;

/// <summary>
/// Everything the month page shows: the summary and the weekday grid.
/// </summary>
/// <param name="Summary">Target and progress for the month.</param>
/// <param name="Weeks">Monday-to-Friday rows.</param>
public sealed record MonthView(MonthlySummary Summary, IReadOnlyList<CalendarWeek> Weeks);
