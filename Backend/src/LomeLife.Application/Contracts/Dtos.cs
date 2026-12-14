namespace LomeLife.Application.Contracts;

// ---------- Auth ----------
public sealed record RegisterRequestDto(string Pseudo, string Email, string Password, bool AcceptedRules);
public sealed record LoginRequestDto(string Email, string Password);
public sealed record AuthResponseDto(Guid UserId, string SessionToken, Guid? CharacterId);

// ---------- Personnage ----------
public sealed record CharacterResponseDto(
    Guid Id,
    string DisplayName,
    int? SkinTone,
    string? Outfit,
    string? ActiveJobKey,
    int Level);

public sealed record UpdateCharacterRequestDto(string? DisplayName, int? SkinTone, string? Outfit);

// ---------- Métiers ----------
public sealed record JobResponseDto(
    string JobId,
    string Name,
    string Description,
    string ProvidedServiceType,
    bool IsActive,
    int Reputation,
    int CompletedMissions);

public sealed record ActivateJobRequestDto(string JobId);
public sealed record ActivateJobResponseDto(string ActiveJobId, int Reputation);
public sealed record MyJobsResponseDto(string? ActiveJobKey, IReadOnlyList<JobResponseDto> Jobs);

// ---------- Demandes ----------
public sealed record CreateRequestDto(
    string ServiceType,
    string Description,
    long ProposedAmount,
    string? PickupLabel,
    string? DestinationLabel,
    string? PickupZoneId,
    string? DestinationZoneId,
    DateTime? Deadline);

public sealed record RequestResponseDto(
    Guid Id,
    string State,
    string ServiceType,
    string? PickupLabel,
    string? DestinationLabel,
    string? Description,
    long ProposedAmount,
    long? AgreedAmount,
    long? CounterAmount,
    string? CounterMessage,
    Guid ClientCharacterId,
    Guid? ProviderCharacterId,
    bool IsPnjEligible,
    int? ClientScore,
    int? ProviderScore,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc,
    DateTime? DiffusedAtUtc,
    DateTime? CompletedAtUtc,
    DateTime? PaidAtUtc);

public sealed record AcceptRequestDto(long Amount);
public sealed record CounterOfferDto(long Amount, string? Message);
public sealed record RateRequestDto(int Score);

// ---------- Économie ----------
public sealed record WalletResponseDto(long Balance, string Currency, DateTime UpdatedAtUtc);

public sealed record PaymentRequestDto(
    Guid? RequestId,
    Guid? ToUserId,
    long? Amount,
    string? Reason);

public sealed record PaymentResponseDto(Guid TransactionId, int LedgerEntries, long NewBalance);

public sealed record TransactionResponseDto(
    Guid Id,
    string Kind,
    long Amount,
    string Currency,
    string? Reason,
    Guid? FromUserId,
    Guid? ToUserId,
    Guid? RequestId,
    DateTime CreatedAtUtc);

// ---------- Transport (alias du flux Requests — CDC §9.1) ----------
public sealed record RideLocationDto(string? ZoneId, string? Label);
public sealed record CreateRideDto(
    RideLocationDto? Pickup,
    RideLocationDto? Destination,
    string? ServiceType,
    int Passengers,
    long? ProposedAmount);
public sealed record RideResponseDto(Guid RideId, string State);

// ---------- Modération ----------
public sealed record CreateReportDto(string TargetType, Guid TargetId, string Reason, string? Details);
public sealed record ReportResponseDto(Guid Id, string Status, DateTime CreatedAtUtc);
public sealed record AdminReportResponseDto(
    Guid Id,
    Guid ReporterUserId,
    string TargetType,
    Guid TargetId,
    string Reason,
    string? Details,
    string Status,
    DateTime CreatedAtUtc);
