namespace OfficeTracker.Application.Backup;

/// <summary>A holiday in a backup.</summary>
/// <param name="Date">The date.</param>
/// <param name="Name">The name.</param>
/// <param name="IsHalfDay">Whether it is a half-day eve.</param>
/// <param name="IsProvisional">Whether the date is not official yet.</param>
public sealed record BackupHoliday(DateOnly Date, string Name, bool IsHalfDay, bool IsProvisional);
