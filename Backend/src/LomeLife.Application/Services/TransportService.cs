using LomeLife.Application.Contracts;
using LomeLife.Domain;

namespace LomeLife.Application.Services;

public interface ITransportService
{
    Task<RideResponseDto> CreateRideAsync(Guid userId, CreateRideDto dto, CancellationToken ct = default);
}

/// <summary>
/// Transport : alias adaptateur du flux Requests (CDC §9.1).
/// NOTE CDC : le CDC décrit à la fois un endpoint dédié /transport/rides (§12.11)
/// et le « système universel de demandes » (§6) comme flux principal.
/// Pour éviter deux machines à états parallèles, cet endpoint traduit
/// la course en Request de type "transport" — le zémidjan reste un métier
/// comme les autres et la négociation/réservation/paiement sont mutualisés.
/// </summary>
public sealed class TransportService : ITransportService
{
    private readonly IRequestService _requests;

    public TransportService(IRequestService requests) => _requests = requests;

    public async Task<RideResponseDto> CreateRideAsync(Guid userId, CreateRideDto dto, CancellationToken ct = default)
    {
        var pickup = dto.Pickup?.Label ?? dto.Pickup?.ZoneId;
        var destination = dto.Destination?.Label ?? dto.Destination?.ZoneId;

        if (string.IsNullOrWhiteSpace(pickup) || string.IsNullOrWhiteSpace(destination))
        {
            throw new Domain.Errors.LomeLifeException(
                "VALIDATION_ERROR", "pickup et destination (label ou zoneId) sont requis.", 400,
                new[] { new Domain.Errors.FieldError("pickup/destination", "required") });
        }
        if (dto.Passengers is < 1 or > 8)
        {
            throw new Domain.Errors.LomeLifeException(
                "VALIDATION_ERROR", "passengers doit être entre 1 et 8.", 400,
                new[] { new Domain.Errors.FieldError("passengers", "must_be_1_8") });
        }
        if (dto.ProposedAmount is null or <= 0)
        {
            throw new Domain.Errors.LomeLifeException(
                "VALIDATION_ERROR", "proposedAmount (entier FCFA > 0) est requis pour une course.", 400,
                new[] { new Domain.Errors.FieldError("proposedAmount", "must_be_positive_integer") });
        }

        // Alias client : "zemidjan"/"taxi"/"course" → transport (API doc §transport).
        var serviceType = (dto.ServiceType ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "" or "zemidjan" or "taxi" or "course" => ServiceTypes.Transport,
            var other => other
        };

        var created = await _requests.CreateAsync(userId, new CreateRequestDto(
            ServiceType: serviceType,
            Description: $"Course {pickup} → {destination} ({dto.Passengers} passager(s))",
            ProposedAmount: dto.ProposedAmount.Value,
            PickupLabel: pickup,
            DestinationLabel: destination,
            PickupZoneId: dto.Pickup?.ZoneId,
            DestinationZoneId: dto.Destination?.ZoneId,
            Deadline: null), ct);

        return new RideResponseDto(created.Id, created.State);
    }
}
