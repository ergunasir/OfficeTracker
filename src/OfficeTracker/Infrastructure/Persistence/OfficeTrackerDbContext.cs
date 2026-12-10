using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OfficeTracker.Domain;

namespace OfficeTracker.Infrastructure.Persistence;

/// <summary>
/// EF Core context for the external PostgreSQL database. Also stores the ASP.NET Core
/// data protection keys, so sessions survive container rebuilds.
/// </summary>
/// <param name="options">Options configured by dependency injection.</param>
public sealed class OfficeTrackerDbContext(DbContextOptions<OfficeTrackerDbContext> options)
    : DbContext(options), IDataProtectionKeyContext
{
    public DbSet<DataProtectionKey> DataProtectionKeys => Set<DataProtectionKey>();

    public DbSet<DayEntry> DayEntries => Set<DayEntry>();

    public DbSet<PublicHoliday> PublicHolidays => Set<PublicHoliday>();

    public DbSet<TrackerSettings> Settings => Set<TrackerSettings>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OfficeTrackerDbContext).Assembly);
        modelBuilder.Entity<DataProtectionKey>().ToTable("data_protection_keys");
    }
}
