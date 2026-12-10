using Microsoft.EntityFrameworkCore;
using OfficeTracker.Application.Holidays;
using OfficeTracker.Domain;

namespace OfficeTracker.Infrastructure.Persistence;

/// <summary>
/// Fills in reference data at startup: the settings row when it is missing, and the official holidays
/// via <see cref="HolidayCatalogSync"/>. Safe to run on every start; existing user data wins.
/// </summary>
internal static class ReferenceData
{
    /// <summary>Brings the reference data up to date in one transaction.</summary>
    /// <param name="db">The database context.</param>
    /// <param name="today">Today's date, used as the tracking start for a fresh install.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>What changed in the holiday list.</returns>
    public static async Task<HolidayCatalogChanges> SyncAsync(OfficeTrackerDbContext db, DateOnly today, CancellationToken cancellationToken = default)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        if (!await db.Settings.AnyAsync(cancellationToken))
        {
            // A fresh install starts tracking at the beginning of the current month.
            db.Settings.Add(new TrackerSettings { TrackingStartDate = new DateOnly(today.Year, today.Month, 1) });
        }

        var stored = await db.PublicHolidays.ToListAsync(cancellationToken);
        var changes = HolidayCatalogSync.Apply(stored, HolidayCatalog.Entries);
        db.PublicHolidays.AddRange(changes.Added);
        db.PublicHolidays.RemoveRange(changes.Removed);

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return changes;
    }
}
