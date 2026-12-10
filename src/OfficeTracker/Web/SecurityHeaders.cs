using System.Security.Cryptography;

namespace OfficeTracker.Web;

/// <summary>
/// Adds defensive response headers. The Content Security Policy allows only this site's own files,
/// plus inline scripts that carry the per-request nonce (Blazor's import map) and inline style
/// attributes (progress bars set their width that way).
/// </summary>
public static class SecurityHeaders
{
    /// <summary>The <see cref="HttpContext.Items"/> key holding the current request's script nonce.</summary>
    public const string NonceKey = "csp-nonce";

    /// <summary>Adds the headers to every response.</summary>
    /// <param name="app">The application to configure.</param>
    /// <returns>The same application, for chaining.</returns>
    public static WebApplication UseSecurityHeaders(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);

        app.Use(async (context, next) =>
        {
            var nonce = Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
            context.Items[NonceKey] = nonce;

            var headers = context.Response.Headers;
            headers.XContentTypeOptions = "nosniff";
            headers["Referrer-Policy"] = "no-referrer";
            headers.ContentSecurityPolicy =
                "default-src 'self'; " +
                $"script-src 'self' 'nonce-{nonce}'; " +
                "style-src 'self'; style-src-attr 'unsafe-inline'; " +
                "img-src 'self' data:; connect-src 'self'; " +
                "object-src 'none'; base-uri 'self'; form-action 'self'; frame-ancestors 'self'";

            await next(context);
        });

        return app;
    }

    /// <summary>Returns the current request's script nonce, or null outside a request.</summary>
    /// <param name="context">The current HTTP context.</param>
    /// <returns>The nonce for inline scripts.</returns>
    public static string? Nonce(HttpContext? context) => context?.Items[NonceKey] as string;
}
