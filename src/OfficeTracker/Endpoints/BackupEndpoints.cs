using System.Globalization;
using OfficeTracker.Application.Backup;

namespace OfficeTracker.Endpoints;

/// <summary>
/// HTTP endpoint for downloading a backup. Restoring happens on the settings page.
/// </summary>
internal static class BackupEndpoints
{
    public static IEndpointRouteBuilder MapBackupDownload(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/backup", async (BackupService backups, CancellationToken cancellationToken) =>
        {
            var document = await backups.ExportAsync(cancellationToken);
            var fileName = string.Create(CultureInfo.InvariantCulture, $"officetracker-{document.ExportedAt:yyyy-MM-dd-HHmm}.json");
            return Results.File(BackupService.Serialize(document), "application/json", fileName);
        });

        return endpoints;
    }
}
