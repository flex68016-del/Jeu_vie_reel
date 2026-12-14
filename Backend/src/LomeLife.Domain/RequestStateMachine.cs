using LomeLife.Domain.Entities;
using LomeLife.Domain.Errors;

namespace LomeLife.Domain;

/// <summary>
/// Machine à états des demandes (CDC §6.1).
/// PUBLIÉE → DIFFUSÉE → NÉGOCIÉE → RÉSERVÉE → EN COURS → TERMINÉE → PAYÉE → NOTÉE
/// + ANNULÉE / LITIGE.
/// </summary>
public static class RequestStateMachine
{
    private static readonly HashSet<(RequestState From, RequestState To)> Allowed = new()
    {
        // Cycle nominal
        (RequestState.PUBLISHED, RequestState.DIFFUSED),
        (RequestState.PUBLISHED, RequestState.NEGOTIATING), // acceptation directe
        (RequestState.PUBLISHED, RequestState.CANCELLED),

        (RequestState.DIFFUSED, RequestState.NEGOTIATING),
        (RequestState.DIFFUSED, RequestState.CANCELLED),

        (RequestState.NEGOTIATING, RequestState.RESERVED),   // confirmation client
        (RequestState.NEGOTIATING, RequestState.CANCELLED),  // client annule avant réservation
        (RequestState.NEGOTIATING, RequestState.DIFFUSED),   // contre-offre rejetée → rediffusion

        (RequestState.RESERVED, RequestState.IN_PROGRESS),   // début de prestation
        (RequestState.RESERVED, RequestState.CANCELLED),     // annulation + remboursement escrow
        (RequestState.RESERVED, RequestState.DISPUTED),

        (RequestState.IN_PROGRESS, RequestState.COMPLETED),
        (RequestState.IN_PROGRESS, RequestState.DISPUTED),

        (RequestState.COMPLETED, RequestState.PAID),         // règlement serveur
        (RequestState.COMPLETED, RequestState.DISPUTED),

        (RequestState.PAID, RequestState.RATED),

        // Issue d'un litige (arbitrage ultérieur — slice : retour manuel encadré)
        (RequestState.DISPUTED, RequestState.PAID),
        (RequestState.DISPUTED, RequestState.CANCELLED)
    };

    public static bool CanTransition(RequestState from, RequestState to)
        => Allowed.Contains((from, to));

    /// <summary>Valide et retourne le nouvel état, ou lève une erreur 409.</summary>
    public static RequestState Transition(Request request, RequestState to)
    {
        if (!CanTransition(request.State, to))
        {
            throw LomeLifeException.Conflict(
                "INVALID_STATE_TRANSITION",
                $"Transition impossible : {request.State} → {to}.");
        }

        request.State = to;
        request.UpdatedAtUtc = DateTime.UtcNow;
        return to;
    }
}
