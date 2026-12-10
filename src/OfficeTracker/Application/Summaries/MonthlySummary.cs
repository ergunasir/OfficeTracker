namespace OfficeTracker.Application.Summaries;

/// <summary>
/// Office attendance figures for one month.
/// </summary>
/// <param name="Year">Calendar year.</param>
/// <param name="Month">Calendar month, 1 to 12.</param>
/// <param name="IsTracked">False when the whole month is before the tracking start date.</param>
/// <param name="WorkingDays">Weekdays that are not holidays; half-day holidays count as 0.5.</param>
/// <param name="AnnualLeaveDays">Working days marked as annual leave.</param>
/// <param name="SickLeaveDays">Working days marked as sick leave.</param>
/// <param name="BaseDays">Working days the office ratio is applied to.</param>
/// <param name="ExactTarget">Base days multiplied by the office ratio.</param>
/// <param name="Target">Exact target rounded to whole days.</param>
/// <param name="AttendedDays">Office days up to and including today.</param>
/// <param name="PlannedDays">Office days after today.</param>
/// <param name="RemainingDays">Office days still to plan to reach the target.</param>
/// <param name="AvailableDays">
/// Unmarked days after today that could still be office days, half-day eves included; the same days
/// <see cref="Planning.PlanSuggester.IsCandidate"/> accepts.
/// </param>
/// <param name="Status">Where the month stands against its target.</param>
public sealed record MonthlySummary(
    int Year,
    int Month,
    bool IsTracked,
    decimal WorkingDays,
    decimal AnnualLeaveDays,
    decimal SickLeaveDays,
    decimal BaseDays,
    decimal ExactTarget,
    int Target,
    int AttendedDays,
    int PlannedDays,
    int RemainingDays,
    int AvailableDays,
    SummaryStatus Status)
{
    /// <summary>Gets the office days still to attend to reach the target, planned or not.</summary>
    public int DaysToAttend => Math.Max(0, Target - AttendedDays);

    /// <summary>Gets the share of base days covered by attended and planned office days.</summary>
    public decimal ProjectedRatio => BaseDays > 0 ? (AttendedDays + PlannedDays) / BaseDays : 0m;

    /// <summary>Gets the share of base days already spent in the office.</summary>
    public decimal AttendedRatio => BaseDays > 0 ? AttendedDays / BaseDays : 0m;
}
