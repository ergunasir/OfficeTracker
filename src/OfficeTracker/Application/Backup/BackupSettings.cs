namespace OfficeTracker.Application.Backup;

/// <summary>The office policy in a backup.</summary>
/// <param name="OfficeRatio">Share of working days in the office.</param>
/// <param name="RoundingTolerance">Fraction below which the target rounds down.</param>
/// <param name="ExcludeAnnualLeaveFromBase">Whether annual leave is taken off the base.</param>
/// <param name="ExcludeSickLeaveFromBase">Whether sick leave is taken off the base.</param>
/// <param name="TrackingStartDate">First tracked day.</param>
public sealed record BackupSettings(
    decimal OfficeRatio,
    decimal RoundingTolerance,
    bool ExcludeAnnualLeaveFromBase,
    bool ExcludeSickLeaveFromBase,
    DateOnly TrackingStartDate);
