namespace OfficeTracker.Application.Summaries;

/// <summary>
/// One month of the year overview.
/// </summary>
/// <param name="Summary">The month's figures.</param>
/// <param name="Progress">Where the month stands, taking today into account.</param>
public sealed record YearMonth(MonthlySummary Summary, MonthProgress Progress);
