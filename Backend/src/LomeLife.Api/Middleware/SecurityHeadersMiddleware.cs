namespace LomeLife.Api.Middleware;

/// <summary>
/// En-têtes de sécurité HTTP de base (sans dépendance externe) :
/// anti-sniffing, anti-clickjacking, politique de référent minimal.
/// </summary>
public sealed class SecurityHeadersMiddleware
{
    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.OnStarting(() =>
        {
            var headers = context.Response.Headers;
            headers["X-Content-Type-Options"] = "nosniff";
            headers["X-Frame-Options"] = "DENY";
            headers["Referrer-Policy"] = "no-referrer";
            return Task.CompletedTask;
        });

        await _next(context);
    }
}
