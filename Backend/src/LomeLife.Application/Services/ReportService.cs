using LomeLife.Application.Abstractions;
using LomeLife.Application.Contracts;
using LomeLife.Domain.Entities;
using LomeLife.Domain.Errors;
using Microsoft.EntityFrameworkCore;

namespace LomeLife.Application.Services;

public interface IReportService
{
    Task<ReportResponseDto> CreateAsync(Guid userId, CreateReportDto dto, CancellationToken ct = default);
    Task<IReadOnlyList<AdminReportResponseDto>> ListForAdminAsync(int limit, CancellationToken ct = default);
}

/// <summary>Modération : signalement joueur/contenu (CDC §10.4).</summary>
public sealed class ReportService : IReportService
{
    private static readonly HashSet<string> AllowedTargetTypes = new(StringComparer.OrdinalIgnoreCase)
    { "user", "request", "message", "content" };

    private readonly IAppDbContext _db;

    public ReportService(IAppDbContext db) => _db = db;

    public async Task<ReportResponseDto> CreateAsync(Guid userId, CreateReportDto dto, CancellationToken ct = default)
    {
        var errors = new List<FieldError>();

        if (string.IsNullOrWhiteSpace(dto.TargetType) || !AllowedTargetTypes.Contains(dto.TargetType.Trim()))
        {
            errors.Add(new FieldError("targetType", "must_be_user_request_message_or_content"));
        }
        if (dto.TargetId == Guid.Empty)
        {
            errors.Add(new FieldError("targetId", "required"));
        }
        var reason = (dto.Reason ?? string.Empty).Trim();
        if (reason.Length is < 1 or > 64)
        {
            errors.Add(new FieldError("reason", "length_must_be_1_64"));
        }
        if (dto.Details is { Length: > 2000 })
        {
            errors.Add(new FieldError("details", "max_length_2000"));
        }

        if (errors.Count > 0)
        {
            throw LomeLifeException.Validation("Signalement invalide.", errors.ToArray());
        }

        var report = new Report
        {
            ReporterUserId = userId,
            TargetType = dto.TargetType.Trim().ToLowerInvariant(),
            TargetId = dto.TargetId,
            Reason = reason,
            Details = dto.Details?.Trim()
        };

        _db.Reports.Add(report);
        await _db.SaveChangesAsync(ct);
        return new ReportResponseDto(report.Id, report.Status, report.CreatedAtUtc);
    }

    public async Task<IReadOnlyList<AdminReportResponseDto>> ListForAdminAsync(int limit, CancellationToken ct = default)
    {
        limit = Math.Clamp(limit, 1, 200);
        var rows = await _db.Reports.AsNoTracking()
            .OrderByDescending(r => r.CreatedAtUtc)
            .Take(limit)
            .ToListAsync(ct);

        return rows.Select(r => new AdminReportResponseDto(
            r.Id, r.ReporterUserId, r.TargetType, r.TargetId, r.Reason, r.Details, r.Status, r.CreatedAtUtc)).ToList();
    }
}
