using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using LomeLife.Api.Middleware;
using LomeLife.Api.Security;
using LomeLife.Application;
using LomeLife.Application.Services;
using LomeLife.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// ---------- Services ----------
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddSingleton(new AuthOptions(
    builder.Configuration.GetSection("Auth:AdminEmails").Get<string[]>()
        ?.ToHashSet(StringComparer.OrdinalIgnoreCase) ?? new HashSet<string>(StringComparer.OrdinalIgnoreCase)));
builder.Services.AddSingleton(new EconomyOptions(
    builder.Configuration.GetValue<long>("Economy:StartingBalance", 1000),
    builder.Configuration["Economy:Currency"] ?? "XOF_VIRTUEL"));
builder.Services.AddSingleton<TokenService>();

// ---------- JWT Bearer ----------
var jwtKey = TokenService.ResolveKey(builder.Configuration); // fail-fast si absent
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "lome-life";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "lome-life-client";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,
            ValidateAudience = true,
            ValidAudience = jwtAudience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),
            NameClaimType = System.Security.Claims.ClaimTypes.NameIdentifier,
            RoleClaimType = System.Security.Claims.ClaimTypes.Role
        };
    });
builder.Services.AddAuthorization();

// ---------- Rate limiting (CDC §13.3) ----------
// Global : fenêtre fixe par IP. Policy "auth" : fenêtre glissante stricte
// sur register/login (protection anti force-brute / énumération).
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(ctx =>
        RateLimitPartition.GetFixedWindowLimiter(
            ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = builder.Configuration.GetValue("RateLimiting:PermitLimit", 120),
                Window = TimeSpan.FromSeconds(builder.Configuration.GetValue("RateLimiting:WindowSeconds", 60)),
                QueueLimit = 0
            }));

    var authPermitLimit = builder.Configuration.GetValue("RateLimiting:AuthPermitLimit", 5);
    var authWindowSeconds = builder.Configuration.GetValue("RateLimiting:AuthWindowSeconds", 300);
    options.AddPolicy("auth", httpContext =>
        RateLimitPartition.GetSlidingWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new SlidingWindowRateLimiterOptions
            {
                PermitLimit = authPermitLimit,
                Window = TimeSpan.FromSeconds(authWindowSeconds),
                SegmentsPerWindow = 6,
                QueueLimit = 0
            }));

    options.OnRejected = async (ctx, ct) =>
    {
        ctx.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        ctx.HttpContext.Response.ContentType = "application/json; charset=utf-8";
        await ctx.HttpContext.Response.WriteAsJsonAsync(new
        {
            success = false,
            data = (object?)null,
            error = new { code = "RATE_LIMITED", message = "Trop de requêtes. Réessayez plus tard." }
        }, ct);
    };
});

// CORS : origines explicites via Cors:AllowedOrigins (jamais AllowAnyOrigin
// en production, et jamais AllowCredentials avec AllowAnyOrigin).
// Défaut = origines de dev locales ; surcharger via appsettings/env.
var configuredOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins").Get<string[]>();
var allowedOrigins = configuredOrigins is { Length: > 0 }
    ? configuredOrigins
    : new[] { "http://localhost:3000", "http://localhost:5173", "http://localhost:8080" };

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy => policy
        .WithOrigins(allowedOrigins)
        .AllowAnyMethod()
        .AllowAnyHeader()));

// ---------- Pipeline ----------
var app = builder.Build();

app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseMiddleware<ApiExceptionMiddleware>();
app.UseCors();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

// Point d'entrée visible pour WebApplicationFactory (tests d'intégration).
public partial class Program { }
