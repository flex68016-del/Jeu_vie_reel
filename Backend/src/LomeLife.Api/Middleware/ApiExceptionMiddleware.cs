using System.Text.Json;
using LomeLife.Application.Contracts;
using LomeLife.Domain.Errors;
using Microsoft.EntityFrameworkCore;

namespace LomeLife.Api.Middleware;

/// <summary>
/// Traduit les exceptions métier en enveloppe {success:false, data:null, error:{...}}.
/// Ne fuit jamais de détail interne sur les erreurs 500.
/// </summary>
public sealed class ApiExceptionMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly RequestDelegate _next;
    private readonly ILogger<ApiExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ApiExceptionMiddleware(RequestDelegate next, ILogger<ApiExceptionMiddleware> logger,
        IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            if (context.Response.HasStarted)
            {
                throw;
            }
            await WriteErrorAsync(context, ex);
        }
    }

    private async Task WriteErrorAsync(HttpContext context, Exception ex)
    {
        var (status, code, message, details) = ex switch
        {
            LomeLifeException lle => (lle.StatusCode, lle.Code, lle.Message,
                lle.Details.Select(d => new FieldErrorDto(d.Field, d.Issue)).ToList()),
            DbUpdateConcurrencyException => (409, "CONFLICT",
                "Conflit de concurrence — réessayez.", (IReadOnlyList<FieldErrorDto>?)null),
            _ => (500, "INTERNAL_ERROR",
                _env.IsDevelopment() ? ex.ToString() : "Erreur interne.",
                (IReadOnlyList<FieldErrorDto>?)null)
        };

        if (status >= 500)
        {
            _logger.LogError(ex, "Erreur interne API.");
        }
        else
        {
            _logger.LogWarning("Erreur API {Code} ({Status}) : {Message}", code, status, message);
        }

        var envelope = new ApiResponse<object?>(false, null,
            new ApiError(code, message, details));

        context.Response.StatusCode = status;
        context.Response.ContentType = "application/json; charset=utf-8";
        await context.Response.WriteAsync(JsonSerializer.Serialize(envelope, JsonOptions));
    }
}
