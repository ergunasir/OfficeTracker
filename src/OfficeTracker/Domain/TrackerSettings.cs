namespace OfficeTracker.Domain;

/// <summary>
/// The office policy the targets are calculated from. Stored as a single row.
/// </summary>
public sealed class TrackerSettings
{
    public const int SingletonId = 1;

    public int Id { get; set; } = SingletonId;

    /// <summary>Gets or sets the share of working days to spend in the office, e.g. 0.35.</summary>
    public decimal OfficeRatio { get; set; } = 0.35m;

    /// <summary>
    /// Gets or sets the fraction below which the target is rounded down instead of up.
    /// With 0.1, a target of 8.05 becomes 8 and 6.3 becomes 7.
    /// </summary>
    public decimal RoundingTolerance { get; set; } = 0.1m;

    public bool ExcludeAnnualLeaveFromBase { get; set; } = true;

    public bool ExcludeSickLeaveFromBase { get; set; } = true;

    /// <summary>
    /// Gets or sets the first day the policy applies; earlier days are not tracked. The stored row is
    /// created at startup with the first day of the install month; this default only means "track everything".
    /// </summary>
    public DateOnly TrackingStartDate { get; set; } = new(SupportedYears.First, 1, 1);
}
