using Microsoft.AspNetCore.HostFiltering;
using Microsoft.EntityFrameworkCore;
using OfficeTracker.Components;
using OfficeTracker.Endpoints;
using OfficeTracker.Infrastructure;
using OfficeTracker.Infrastructure.Persistence;
using OfficeTracker.Localization;
using OfficeTracker.Web;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);

// Requests without a Host header get 400 instead of failing later in Blazor's NavigationManager.
builder.Services.Configure<HostFilteringOptions>(options => options.AllowEmptyHosts = false);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseSecurityHeaders();
app.UseAppLocalization();
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapStaticAssets();
app.MapCultureSwitch();
app.MapBackupDownload();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// HEAD too, for uptime checkers that only ask whether the address answers.
app.MapMethods("/health", [HttpMethods.Get, HttpMethods.Head], async (IDbContextFactory<OfficeTrackerDbContext> factory, CancellationToken ct) =>
{
    await using var db = await factory.CreateDbContextAsync(ct);
    var databaseUp = await db.Database.CanConnectAsync(ct);
    return databaseUp
        ? Results.Ok(new { status = "healthy", database = "up" })
        : Results.Json(new { status = "unhealthy", database = "down" }, statusCode: StatusCodes.Status503ServiceUnavailable);
});

await app.MigrateDatabaseAsync();
await app.RunAsync();
