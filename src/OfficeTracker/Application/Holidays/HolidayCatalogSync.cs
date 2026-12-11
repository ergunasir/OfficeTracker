using OfficeTracker.Domain;

namespace OfficeTracker.Application.Holidays;

/// <summary>
/// Keeps stored holidays in step with the built-in catalog. The user's changes always win: rows the
/// user added or edited are never touched, and holidays the user removed stay removed (hidden).
/// </summary>
public static class HolidayCatalogSync
{
    /// <summary>
    /// Adds catalog dates that are missing, corrects untouched catalog rows and drops catalog rows
    /// whose date left the catalog.
    /// </summary>
    /// <param name="stored">Every stored holiday, hidden ones included. Corrected rows are changed in place.</param>
    /// <param name="catalog">The catalog to follow.</param>
    /// <returns>The rows to insert, the rows that were corrected and the rows to delete.</returns>
    public static HolidayCatalogChanges Apply(IReadOnlyCollection<PublicHoliday> stored, IReadOnlyList<CatalogHoliday> catalog)
    {
        ArgumentNullException.ThrowIfNull(stored);
        ArgumentNullException.ThrowIfNull(catalog);

        var storedByDate = stored.ToDictionary(h => h.Date);
        var catalogDates = catalog.Select(c => c.Date).ToHashSet();
        var added = new List<PublicHoliday>();
        var updated = new List<PublicHoliday>();

        foreach (var entry in catalog)
        {
            if (!storedByDate.TryGetValue(entry.Date, out var row))
            {
                added.Add(entry.ToHoliday());
                continue;
            }

            var official = entry.ToHoliday();
            if (row is { Source: HolidaySource.Catalog, IsHidden: false } && !row.HasSameDetails(official))
            {
                row.SetNames(official.Names);
                row.IsHalfDay = official.IsHalfDay;
                row.IsProvisional = official.IsProvisional;
                updated.Add(row);
            }
        }

        var removed = stored
            .Where(h => h.Source == HolidaySource.Catalog && !catalogDates.Contains(h.Date))
            .ToList();

        return new HolidayCatalogChanges(added, updated, removed);
    }

    /// <summary>
    /// Turns the holidays of a backup into the full set of rows to store, so the restored state matches
    /// the backup exactly and survives later catalog syncs.
    /// </summary>
    /// <param name="restored">The visible holidays from the backup.</param>
    /// <param name="catalog">The catalog to compare with.</param>
    /// <returns>
    /// The restored holidays, marked as catalog rows when they equal the catalog entry and as user rows
    /// otherwise, plus a hidden row for every catalog date the backup does not have.
    /// </returns>
    public static IReadOnlyList<PublicHoliday> ForRestore(IReadOnlyCollection<PublicHoliday> restored, IReadOnlyList<CatalogHoliday> catalog)
    {
        ArgumentNullException.ThrowIfNull(restored);
        ArgumentNullException.ThrowIfNull(catalog);

        var catalogByDate = catalog.ToDictionary(c => c.Date);
        var rows = new List<PublicHoliday>(restored.Count);

        foreach (var holiday in restored)
        {
            var official = catalogByDate.TryGetValue(holiday.Date, out var entry) ? entry.ToHoliday() : null;
            var matchesCatalog = official is not null && MatchesCatalog(holiday, official);
            if (matchesCatalog)
            {
                // Older backups lack some languages; the catalog row fills them in.
                holiday.SetNames(official!.Names);
            }

            holiday.Source = matchesCatalog ? HolidaySource.Catalog : HolidaySource.User;
            holiday.IsHidden = false;
            rows.Add(holiday);
        }

        var restoredDates = restored.Select(h => h.Date).ToHashSet();
        foreach (var entry in catalog.Where(c => !restoredDates.Contains(c.Date)))
        {
            var hidden = entry.ToHoliday();
            hidden.IsHidden = true;
            rows.Add(hidden);
        }

        return rows;
    }

    // A restored row is the catalog's when its flags match and every name it has is the official one in
    // that language. A backup from before English names existed has only the Turkish name.
    private static bool MatchesCatalog(PublicHoliday holiday, PublicHoliday official) =>
        holiday.IsHalfDay == official.IsHalfDay
        && holiday.IsProvisional == official.IsProvisional
        && holiday.Names.Count > 0
        && holiday.Names.TrueForAll(n => official.Names.Exists(o => o.Language == n.Language && o.Name == n.Name));
}
