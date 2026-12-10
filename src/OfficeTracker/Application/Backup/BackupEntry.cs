using OfficeTracker.Domain;

namespace OfficeTracker.Application.Backup;

/// <summary>A marked day in a backup.</summary>
/// <param name="Date">The date.</param>
/// <param name="Status">The status.</param>
/// <param name="Note">An optional note.</param>
public sealed record BackupEntry(DateOnly Date, DayStatus Status, string? Note);
