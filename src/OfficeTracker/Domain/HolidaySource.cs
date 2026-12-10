namespace OfficeTracker.Domain;

/// <summary>
/// Where a holiday row comes from, which decides whether catalog updates may change it.
/// </summary>
public enum HolidaySource
{
    /// <summary>Added or edited by the user; catalog updates never touch it.</summary>
    User,

    /// <summary>Taken unchanged from the built-in official catalog; catalog corrections are applied to it.</summary>
    Catalog,
}
