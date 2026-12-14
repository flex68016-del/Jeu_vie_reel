namespace LomeLife.Domain.Entities;

/// <summary>Signalement de modération (CDC §10.4 — blocage et signalement).</summary>
public class Report
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ReporterUserId { get; set; }

    /// <summary>Type de cible : "user", "request", "message", "content".</summary>
    public string TargetType { get; set; } = string.Empty;

    public Guid TargetId { get; set; }

    public string Reason { get; set; } = string.Empty;

    public string? Details { get; set; }

    /// <summary>Open / Reviewed / Dismissed / Actioned.</summary>
    public string Status { get; set; } = "Open";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
