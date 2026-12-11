using Microsoft.EntityFrameworkCore;
using OfficeTracker.Application;
using OfficeTracker.Application.Holidays;
using OfficeTracker.Domain;

namespace OfficeTracker.Infrastructure.Persistence;

internal sealed class TrackerRepository(IDbContextFactory<OfficeTrackerDbContext> dbFactory) : ITrackerRepository
{
    public async Task<IReadOnlyList<DayEntry>> GetEntriesAsync(DateOnly firstDay, DateOnly lastDay, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        return await db.DayEntries.AsNoTracking()
            .Where(e => e.Date >= firstDay && e.Date <= lastDay)
            .OrderBy(e => e.Date)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PublicHoliday>> GetHolidaysAsync(DateOnly firstDay, DateOnly lastDay, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        return await db.PublicHolidays.AsNoTracking()
            .Where(h => !h.IsHidden && h.Date >= firstDay && h.Date <= lastDay)
            .OrderBy(h => h.Date)
            .ToListAsync(cancellationToken);
    }

    public async Task<TrackerSettings> GetSettingsAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        return await db.Settings.AsNoTracking().SingleOrDefaultAsync(cancellationToken) ?? new TrackerSettings();
    }

    public async Task SetEntriesAsync(IReadOnlyCollection<DateOnly> dates, DayStatus status, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dates);

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        if (status == DayStatus.Home)
        {
            await db.DayEntries.Where(e => dates.Contains(e.Date)).ExecuteDeleteAsync(cancellationToken);
        }
        else
        {
            // An upsert per day, so two devices marking the same day at once cannot collide on the key.
            foreach (var date in dates)
            {
                await db.Database.ExecuteSqlInterpolatedAsync(
                    $"""
                    INSERT INTO day_entries (date, status, note)
                    VALUES ({date}, {status.ToString()}, NULL)
                    ON CONFLICT (date) DO UPDATE SET status = EXCLUDED.status, note = NULL
                    """,
                    cancellationToken);
            }
        }

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task SaveSettingsAsync(TrackerSettings settings, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(settings);

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        settings.Id = TrackerSettings.SingletonId;
        db.Settings.Update(settings);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task SaveHolidayAsync(PublicHoliday holiday, DateOnly? previousDate, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(holiday);

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        if (previousDate is { } previous && previous != holiday.Date)
        {
            await RemoveHolidayAsync(db, previous, cancellationToken);
        }

        // The date may hold a hidden row the user removed earlier; it is reused.
        var existing = await db.PublicHolidays.FindAsync([holiday.Date], cancellationToken);
        if (existing is null)
        {
            db.PublicHolidays.Add(holiday);
        }
        else
        {
            existing.SetNames(holiday.Names);
            existing.IsHalfDay = holiday.IsHalfDay;
            existing.IsProvisional = holiday.IsProvisional;
            existing.Source = holiday.Source;
            existing.IsHidden = holiday.IsHidden;
        }

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task DeleteHolidayAsync(DateOnly day, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        await RemoveHolidayAsync(db, day, cancellationToken);
    }

    public async Task ReplaceAllAsync(
        TrackerSettings settings,
        IReadOnlyCollection<PublicHoliday> holidays,
        IReadOnlyCollection<DayEntry> entries,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(holidays);
        ArgumentNullException.ThrowIfNull(entries);

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        await db.DayEntries.ExecuteDeleteAsync(cancellationToken);
        await db.PublicHolidays.ExecuteDeleteAsync(cancellationToken);

        settings.Id = TrackerSettings.SingletonId;
        db.Settings.Update(settings);
        db.PublicHolidays.AddRange(holidays);
        db.DayEntries.AddRange(entries);

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    // Catalog dates are hidden rather than deleted, so the startup sync does not add them again.
    private static Task<int> RemoveHolidayAsync(OfficeTrackerDbContext db, DateOnly day, CancellationToken cancellationToken) =>
        HolidayCatalog.Contains(day)
            ? db.PublicHolidays.Where(h => h.Date == day).ExecuteUpdateAsync(s => s.SetProperty(h => h.IsHidden, true), cancellationToken)
            : db.PublicHolidays.Where(h => h.Date == day).ExecuteDeleteAsync(cancellationToken);
}
