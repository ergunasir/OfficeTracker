namespace OfficeTracker.Application.Summaries;

/// <summary>
/// Office attendance figures for a calendar year, built from its twelve monthly summaries.
/// </summary>
/// <param name="Year">Calendar year.</param>
/// <param name="Months">January to December.</param>
public sealed record YearlySummary(int Year, IReadOnlyList<YearMonth> Months)
{
    /// <summary>Gets a value indicating whether any month of the year is tracked.</summary>
    public bool IsTracked => Months.Any(m => m.Summary.IsTracked);

    /// <summary>Gets office days up to and including today.</summary>
    public int AttendedDays => Months.Sum(m => m.Summary.AttendedDays);

    /// <summary>Gets office days after today.</summary>
    public int PlannedDays => Months.Sum(m => m.Summary.PlannedDays);

    /// <summary>Gets the sum of the tracked months' rounded targets.</summary>
    public int Target => Months.Sum(m => m.Summary.Target);

    /// <summary>Gets the number of tracked months whose target is already met.</summary>
    public int AchievedMonths => Months.Count(m => m.Progress == MonthProgress.Achieved);

    /// <summary>Gets the share of the year target already attended (not a ratio of working days).</summary>
    public decimal AttendedShare => Target > 0 ? (decimal)AttendedDays / Target : 0m;

    /// <summary>
    /// Gets the share of the year target covered by attended and planned days. Unlike the monthly
    /// projected ratio, it is measured against the target, not against the working days.
    /// </summary>
    public decimal ShareWithPlans => Target > 0 ? (decimal)(AttendedDays + PlannedDays) / Target : 0m;
}
