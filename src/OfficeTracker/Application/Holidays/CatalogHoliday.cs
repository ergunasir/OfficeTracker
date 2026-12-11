using OfficeTracker.Domain;

namespace OfficeTracker.Application.Holidays;

/// <summary>
/// One official holiday in the built-in catalog.
/// </summary>
/// <param name="Date">The holiday's date.</param>
/// <param name="Name">The official name in every language.</param>
/// <param name="IsHalfDay">True for eves, which count as half a working day.</param>
public sealed record CatalogHoliday(DateOnly Date, CatalogName Name, bool IsHalfDay)
{
    /// <summary>Creates a new database row for this entry.</summary>
    /// <returns>A visible holiday marked as coming from the catalog.</returns>
    public PublicHoliday ToHoliday() =>
        new() { Date = Date, Names = Name.ToNames(), IsHalfDay = IsHalfDay, Source = HolidaySource.Catalog };
}
