using OfficeTracker.Domain;

namespace OfficeTracker.Application.Holidays;

/// <summary>
/// What <see cref="HolidayCatalogSync.Apply"/> changed. Updated rows are changed in place.
/// </summary>
/// <param name="Added">New rows to insert.</param>
/// <param name="Updated">Existing rows whose details were corrected.</param>
/// <param name="Removed">Catalog rows to delete because the catalog no longer has their date.</param>
public sealed record HolidayCatalogChanges(
    IReadOnlyList<PublicHoliday> Added,
    IReadOnlyList<PublicHoliday> Updated,
    IReadOnlyList<PublicHoliday> Removed)
{
    /// <summary>Gets a value indicating whether anything changed.</summary>
    public bool Any => Added.Count + Updated.Count + Removed.Count > 0;
}
