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
        endpoints.MapGet("/backup", async (HttpContext context, BackupService backups, CancellationToken cancellationToken) =>
        {
            // Another site must not be able to trigger the download (it would drop a file into Downloads).
            if (!IsSameSiteRequest(context.Request))
            {
                return Results.StatusCode(StatusCodes.Status403Forbidden);
            }

            context.Response.Headers.CacheControl = "no-store";
            var document = await backups.ExportAsync(cancellationToken);
            var fileName = string.Create(CultureInfo.InvariantCulture, $"officetracker-{document.ExportedAt:yyyy-MM-dd-HHmm}.json");
            return Results.File(BackupService.Serialize(document), "application/json", fileName);
        });

        return endpoints;
    }

    /// <summary>
    /// Returns whether the request comes from this site or straight from the user (address bar,
    /// bookmark). Browsers send Sec-Fetch-Site; tools such as curl do not, and are allowed.
    /// </summary>
    /// <param name="request">The incoming request.</param>
    /// <returns>False for requests started by another site.</returns>
    internal static bool IsSameSiteRequest(HttpRequest request) =>
        request.Headers["Sec-Fetch-Site"].ToString() is "" or "same-origin" or "none";
}
