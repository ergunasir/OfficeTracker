using System.Globalization;
using Microsoft.AspNetCore.Localization;

namespace OfficeTracker.Localization;

/// <summary>
/// The UI languages the app ships with. English is the fallback for any other browser language.
/// </summary>
public static class Cultures
{
    public const string Default = "en";

    public static readonly IReadOnlyList<string> Supported = ["en", "tr"];

    public static bool IsSupported(string? culture) =>
        culture is not null && Supported.Contains(culture, StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Uses the culture cookie first, then the browser's Accept-Language header.
    /// </summary>
    /// <param name="app">The application to configure.</param>
    /// <returns>The same application, for chaining.</returns>
    public static WebApplication UseAppLocalization(this WebApplication app)
    {
        var cultures = Supported.Select(CultureInfo.GetCultureInfo).ToList();
        app.UseRequestLocalization(new RequestLocalizationOptions
        {
            DefaultRequestCulture = new RequestCulture(Default),
            SupportedCultures = cultures,
            SupportedUICultures = cultures,
        });

        return app;
    }

    /// <summary>
    /// Maps <c>/culture/{culture}?returnUrl=…</c>, which stores the choice in a cookie and reloads the page.
    /// </summary>
    /// <param name="app">The application to configure.</param>
    /// <returns>The same application, for chaining.</returns>
    public static WebApplication MapCultureSwitch(this WebApplication app)
    {
        app.MapGet("/culture/{culture}", (string culture, string? returnUrl, HttpContext context) =>
        {
            if (IsSupported(culture))
            {
                context.Response.Cookies.Append(
                    CookieRequestCultureProvider.DefaultCookieName,
                    CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                    new CookieOptions
                    {
                        Expires = DateTimeOffset.UtcNow.AddYears(1),
                        IsEssential = true,
                        HttpOnly = true,
                        SameSite = SameSiteMode.Lax,
                    });
            }

            // Only local paths, to avoid an open redirect.
            var target = returnUrl is { Length: > 0 } && returnUrl[0] == '/' && !returnUrl.StartsWith("//", StringComparison.Ordinal)
                ? returnUrl
                : "/";
            return Results.LocalRedirect(target);
        });

        return app;
    }
}
