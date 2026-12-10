namespace OfficeTracker.Application.Backup;

/// <summary>
/// Everything the app stores, as written to and read from a JSON backup file.
/// </summary>
/// <param name="Format">Always <see cref="BackupService.FormatName"/>; guards against importing an unrelated file.</param>
/// <param name="Version">Layout version of the file.</param>
/// <param name="ExportedAt">When the backup was taken.</param>
/// <param name="Settings">The office policy.</param>
/// <param name="Holidays">Every holiday.</param>
/// <param name="Entries">Every marked day.</param>
public sealed record BackupDocument(
    string Format,
    int Version,
    DateTimeOffset ExportedAt,
    BackupSettings Settings,
    IReadOnlyList<BackupHoliday> Holidays,
    IReadOnlyList<BackupEntry> Entries);
