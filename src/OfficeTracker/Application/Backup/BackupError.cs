namespace OfficeTracker.Application.Backup;

/// <summary>
/// Why a backup file was rejected.
/// </summary>
public enum BackupError
{
    /// <summary>The file is not valid JSON or does not have the expected shape.</summary>
    InvalidJson,

    /// <summary>The file is JSON but not an OfficeTracker backup.</summary>
    UnknownFormat,

    /// <summary>The file was written by a newer or unknown version of the app.</summary>
    UnsupportedVersion,

    /// <summary>Two holidays or two entries share a date.</summary>
    DuplicateDate,

    /// <summary>A value is missing or out of range.</summary>
    InvalidValue,

    /// <summary>The file is larger than the upload limit.</summary>
    TooLarge,
}
