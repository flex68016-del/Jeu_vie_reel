namespace LomeLife.Domain.Errors;

/// <summary>Erreur métier remontée à la frontière API (enveloppe {success,data,error}).</summary>
public class LomeLifeException : Exception
{
    public int StatusCode { get; }
    public string Code { get; }
    public IReadOnlyList<FieldError> Details { get; }

    public LomeLifeException(string code, string message, int statusCode = 400,
        IReadOnlyList<FieldError>? details = null)
        : base(message)
    {
        Code = code;
        StatusCode = statusCode;
        Details = details ?? Array.Empty<FieldError>();
    }

    public static LomeLifeException Validation(string message, params FieldError[] details)
        => new("VALIDATION_ERROR", message, 400, details);

    public static LomeLifeException NotFound(string message = "Ressource introuvable.")
        => new("NOT_FOUND", message, 404);

    public static LomeLifeException Conflict(string code, string message)
        => new(code, message, 409);

    public static LomeLifeException Forbidden(string message = "Action non autorisée.")
        => new("FORBIDDEN", message, 403);

    public static LomeLifeException Unprocessable(string code, string message)
        => new(code, message, 422);

    public static LomeLifeException Unauthorized(string message = "Authentification requise.")
        => new("UNAUTHORIZED", message, 401);
}

public sealed record FieldError(string Field, string Issue);
