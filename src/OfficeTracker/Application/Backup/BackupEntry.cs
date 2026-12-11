using OfficeTracker.Domain;

namespace OfficeTracker.Application.Backup;

/// <summary>A marked day in a backup.</summary>
/// <param name="Date">The date.</param>
/// <param name="Status">The status.</param>
/// <remarks>Older files may also have a "note"; it was never shown in the app and is ignored.</remarks>
public sealed record BackupEntry(DateOnly Date, DayStatus Status);
