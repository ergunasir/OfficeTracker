namespace OfficeTracker.Domain;

/// <summary>
/// How a working day is spent. Days without an entry are treated as <see cref="Home"/>.
/// </summary>
public enum DayStatus
{
    /// <summary>Working from home.</summary>
    Home,

    /// <summary>Working from the office; counts towards the target.</summary>
    Office,

    /// <summary>Annual leave; can be excluded from the base days.</summary>
    AnnualLeave,

    /// <summary>Sick leave (medical report); can be excluded from the base days.</summary>
    SickLeave,
}
