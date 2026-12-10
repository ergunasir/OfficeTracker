using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using OfficeTracker.Application;
using OfficeTracker.Application.Backup;
using OfficeTracker.Application.Calendar;
using OfficeTracker.Application.Entries;
using OfficeTracker.Application.Settings;
using OfficeTracker.Application.Summaries;
using OfficeTracker.Infrastructure.Persistence;

namespace OfficeTracker.Infrastructure;

/// <summary>
/// Registers the infrastructure services and prepares the database at startup.
/// </summary>
public static partial class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException(
                "Connection string 'Default' is missing. Set ConnectionStrings__Default.");

        services.AddDbContextFactory<OfficeTrackerDbContext>(options => options.UseNpgsql(connectionString));
        services.AddDataProtection()
            .SetApplicationName("OfficeTracker")
            .PersistKeysToDbContext<OfficeTrackerDbContext>();

        services.AddSingleton(TimeProvider.System);
        services.AddScoped<ITrackerRepository, TrackerRepository>();
        services.AddScoped<MonthlySummaryService>();
        services.AddScoped<YearlySummaryService>();
        services.AddScoped<MonthViewService>();
        services.AddScoped<DayEntryService>();
        services.AddScoped<SettingsService>();
        services.AddScoped<BackupService>();

        return services;
    }

    /// <summary>
    /// Applies pending migrations and syncs the reference data (settings row, official holidays)
    /// before the app starts serving requests.
    /// </summary>
    /// <param name="app">The built application.</param>
    /// <returns>A task that completes when the database is up to date.</returns>
    public static async Task MigrateDatabaseAsync(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);

        var factory = app.Services.GetRequiredService<IDbContextFactory<OfficeTrackerDbContext>>();
        await using var db = await factory.CreateDbContextAsync();
        await db.Database.MigrateAsync();

        var today = DateOnly.FromDateTime(app.Services.GetRequiredService<TimeProvider>().GetLocalNow().DateTime);
        var changes = await ReferenceData.SyncAsync(db, today);
        if (changes.Any)
        {
            LogHolidaySync(app.Logger, changes.Added.Count, changes.Updated.Count, changes.Removed.Count);
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Holiday catalog synced: {Added} added, {Updated} corrected, {Removed} removed.")]
    private static partial void LogHolidaySync(ILogger logger, int added, int updated, int removed);
}
