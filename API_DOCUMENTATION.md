# API DOCUMENTATION — Lomé Life

API REST du backend métier (ASP.NET Core). Base : `/api`. Ce document décrit les **endpoints indicatifs** du CDC §12.11 ; les schémas exacts seront affinés lors de l'implémentation.

## Conventions

### Enveloppe de réponse

Toutes les réponses JSON utilisent une enveloppe cohérente :

```json
{
  "success": true,
  "data": { },
  "error": null
}
```

En cas d'erreur :

```json
{
  "success": false,
  "data": null,
  "error": {
    "code": "VALIDATION_ERROR",
    "message": "Le montant proposé est invalide.",
    "details": [ { "field": "amount", "issue": "must_be_positive" } ]
  }
}
```

### Codes HTTP

| Code | Usage |
|---|---|
| `200 OK` | Lecture ou action réussie |
| `201 Created` | Ressource créée (Location fournie) |
| `202 Accepted` | Action acceptée, traitement asynchrone (ex. diffusion d'une demande) |
| `400 Bad Request` | Validation échouée (`error.code = VALIDATION_ERROR`) |
| `401 Unauthorized` | Authentification requise / session expirée |
| `403 Forbidden` | Authentifié mais non autorisé |
| `404 Not Found` | Ressource inexistante ou hors périmètre |
| `409 Conflict` | Conflit d'état (ex. demande déjà acceptée) |
| `422 Unprocessable Entity` | Règle métier violée |
| `429 Too Many Requests` | Rate limiting |
| `500 Internal Server Error` | Erreur interne (ne fuit jamais de détail sensible) |

### Authentification

- Sessions par token (JWT ou cookie httpOnly — à trancher à l'implémentation).
- Header : `Authorization: Bearer <token>`.

### Idempotence

Toute opération **financière ou à effet de bord** (paiements, acceptations, complétions) exige le header :

```
Idempotency-Key: <uuid généré par le client>
```

- Le serveur garantit qu'une même clé rejouée retourne le même résultat sans double effet.
- Durée de rétention des clés : au moins 24–72 h (à configurer).
- Les lectures (`GET`) n'exigent pas de clé.

### Format des données

- Identifiants : **UUID**.
- Montants : entiers en plus petite unité ou FCFA virtuel — convention à figer (recommandé : entier, FCFA sans décimales).
- Dates : ISO 8601 UTC.
- Pagination : `?cursor=` / `?limit=` sur les listes.

---

## Endpoints

### Authentification

#### `POST /api/auth/register`

Inscription : crée le compte, le personnage initial et la session.

```json
// Request
{
  "pseudo": "Koffi_Express",
  "email": "joueur@example.com",
  "password": "********",
  "acceptedRules": true
}
// Response 201
{ "success": true, "data": { "userId": "uuid", "sessionToken": "...", "characterId": "uuid" }, "error": null }
```

#### `POST /api/auth/login`

Connexion, retourne un token de session.

```json
// Request
{ "email": "joueur@example.com", "password": "********" }
// Response 200
{ "success": true, "data": { "userId": "uuid", "sessionToken": "..." }, "error": null }
```

### Personnage

#### `GET /api/characters/me`

Retourne le personnage du joueur authentifié (apparence, métier actif, niveau).

#### `PATCH /api/characters/me`

Mise à jour de l'apparence / identité du personnage.

```json
// Request (champs optionnels)
{ "displayName": "Koffi", "appearance": { "skinTone": 3, "outfit": "taxi_driver" } }
```

### Métiers et compétences

#### `GET /api/jobs`

Liste des métiers disponibles (données de configuration + état de déblocage du joueur).

#### `POST /api/jobs/activate`

Active un métier pour le joueur (un seul métier actif à la fois — CDC §5.4). Peut exiger un lieu ou une durée de transition.

```json
// Request
{ "jobId": "uuid" }
// Response 200
{ "success": true, "data": { "activeJobId": "uuid", "reputation": { } }, "error": null }
```

#### `GET /api/jobs/me`

Métiers du joueur, compétences et réputation par métier.

### Demandes et contrats (cœur du jeu — CDC §6)

#### `POST /api/requests`

Publie une demande de prestation (transport, réparation, développement, etc.).

```json
// Request
{
  "serviceType": "transport",
  "pickupZoneId": "uuid",
  "destinationZoneId": "uuid",
  "description": "Rendez-vous Hôtel 2 Février",
  "proposedAmount": 500,
  "deadline": "2026-12-15T09:00:00Z"
}
// Header : Idempotency-Key requis
// Response 201
{ "success": true, "data": { "requestId": "uuid", "state": "PUBLISHED" }, "error": null }
```

États possibles : `PUBLISHED → DIFFUSED → NEGOTIATING → RESERVED → IN_PROGRESS → COMPLETED → PAID → RATED` (+ `CANCELLED` / `DISPUTED`).

#### `POST /api/requests/{id}/accept`

Le prestataire accepte la demande (ou une contre-proposition est refusée).

```json
// Request
{ "amount": 600 }   // montant accepté (peut différer du proposé)
// Header : Idempotency-Key requis
```

#### `POST /api/requests/{id}/counter-offer`

Contre-offre du prestataire.

```json
{ "amount": 700, "message": "Supplément bagages" }
```

#### `POST /api/requests/{id}/complete`

Déclare la prestation achevée ; déclenche la confirmation client puis le paiement serveur.

```json
{ "completed": true }
```

> Endpoints complémentaires prévus (non listés dans le CDC, à documenter lors de l'implémentation) : `GET /api/requests` (diffusion/filtres), `POST /api/requests/{id}/cancel`, `POST /api/requests/{id}/confirm`, `POST /api/requests/{id}/dispute`.

### Économie

#### `GET /api/wallet`

Solde courant, devise (FCFA virtuel) et projection contrôlée par le serveur.

```json
{ "success": true, "data": { "balance": 12500, "currency": "XOF_VIRTUEL", "updatedAt": "..." }, "error": null }
```

#### `GET /api/transactions`

Historique paginé des transactions du joueur.

```
GET /api/transactions?cursor=...&limit=20
```

#### `POST /api/payments`

Exécute un paiement manuel entre joueurs (hors contrat) ou déclenche le règlement d'un contrat.

```json
// Request
{
  "requestId": "uuid",        // optionnel : règlement lié à un contrat
  "toUserId": "uuid",         // optionnel
  "amount": 500,
  "reason": "course_zemidjan"
}
// Header : Idempotency-Key obligatoire
// Response 200
{ "success": true, "data": { "transactionId": "uuid", "ledgerEntries": 2, "newBalance": 12000 }, "error": null }
```

### Entreprises

#### `POST /api/businesses`

Création d'une entreprise (nom commercial fictif, secteur, adresse, capital).

```json
{ "name": "Chez Afi Resto", "sector": "restauration", "addressZoneId": "uuid" }
```

#### `POST /api/businesses/{id}/recruit`

Publie une offre de recrutement.

```json
{ "title": "Commis de cuisine", "description": "...", "salary": 3000, "requirements": {} }
```

### Transport

#### `POST /api/transport/rides`

Publie une course (alternative au flux `Requests` générique — à unifier lors de l'implémentation).

```json
// Request
{
  "pickup": { "zoneId": "uuid", "label": "Assigamé" },
  "destination": { "zoneId": "uuid", "label": "Hôtel 2 Février" },
  "serviceType": "zemidjan",
  "passengers": 1
}
// Response 201
{ "success": true, "data": { "rideId": "uuid", "state": "SEARCHING_DRIVER" }, "error": null }
```

### Modération

#### `POST /api/reports`

Signalement d'un joueur ou d'un contenu (blocage et signalement en deux gestes — CDC §10.4).

```json
// Request
{ "targetType": "user", "targetId": "uuid", "reason": "harassment", "details": "..." }
// Response 201
{ "success": true, "data": { "reportId": "uuid" }, "error": null }
```

---

## Règles transverses rappelées

- **Serveur autoritaire** : le client n'envoie que des intentions ; toute validation (montant, état, solde) est faite côté serveur (CDC §12.6).
- **Transactions financières** : atomiques, idempotentes, journalisées dans `LedgerEntries`.
- **PNJ de secours** : si aucune réponse humaine après délai paramétrable, une solution PNJ identifiée peut être proposée — jamais pour détourner une demande acceptée par un joueur qualifié.
- **Rate limiting** sur tous les endpoints (CDC §13.3).
