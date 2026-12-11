using System.Text.Json.Serialization;

namespace OfficeTracker.Application.Backup;

/// <summary>A holiday in a backup.</summary>
/// <param name="Date">The date.</param>
/// <param name="Names">The names by language code, such as "en" and "tr" (version 2 and later).</param>
/// <param name="IsHalfDay">Whether it is a half-day eve.</param>
/// <param name="IsProvisional">Whether the date is not official yet.</param>
/// <param name="Name">The single name of a version 1 file; read as Turkish, never written.</param>
public sealed record BackupHoliday(
    DateOnly Date,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyDictionary<string, string>? Names,
    bool IsHalfDay,
    bool IsProvisional,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? Name = null);
