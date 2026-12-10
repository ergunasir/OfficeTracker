namespace OfficeTracker.Application.Settings;

/// <summary>
/// Thrown when settings or a holiday break a rule. The UI turns <see cref="Error"/> into a message.
/// </summary>
public sealed class SettingsValidationException : Exception
{
    public SettingsValidationException()
    {
    }

    public SettingsValidationException(string message)
        : base(message)
    {
    }

    public SettingsValidationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public SettingsValidationException(SettingsError error)
        : base($"Settings rule broken: {error}.")
    {
        Error = error;
    }

    /// <summary>Gets the rule that was broken.</summary>
    public SettingsError Error { get; }
}
