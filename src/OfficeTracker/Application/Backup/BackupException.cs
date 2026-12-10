namespace OfficeTracker.Application.Backup;

/// <summary>
/// Thrown when a backup file cannot be restored. The UI turns <see cref="Error"/> into a message.
/// </summary>
public sealed class BackupException : Exception
{
    public BackupException()
    {
    }

    public BackupException(string message)
        : base(message)
    {
    }

    public BackupException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public BackupException(BackupError error, Exception? innerException = null)
        : base($"Backup rejected: {error}.", innerException)
    {
        Error = error;
    }

    /// <summary>Gets why the file was rejected.</summary>
    public BackupError Error { get; }
}
