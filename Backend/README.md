# Backend — Lomé Life

API métier ASP.NET Core 8 (comptes, personnages, métiers, demandes, économie, modération).
Architecture : `Api → Application → Domain`, `Infrastructure` en périphérie (EF Core / PostgreSQL, services hébergés).

## Prérequis

- .NET SDK 8.0.x
- Docker (pour PostgreSQL 16 + Redis 7) — ou un PostgreSQL existant
- `dotnet-ef` pour les migrations : `dotnet tool install -g dotnet-ef --version 8.0.11`

## Variables d'environnement

| Variable | Requis | Description |
|---|---|---|
| `JWT_KEY` | **oui** | Clé de signature JWT (≥ 32 caractères). Alternative : `Jwt:Key` dans la config. |
| `ConnectionStrings__Postgres` | **oui** (provider Postgres) | Chaîne Npgsql, ex. `Host=localhost;Port=5432;Database=lome_life;Username=postgres;Password=…` |
| `ConnectionStrings__Sqlite` | si `Database:Provider=Sqlite` | Base SQLite (tests / dev léger) |
| `Database__Provider` | non | `Postgres` (défaut) ou `Sqlite` |
| `Auth__AdminEmails__0…n` | non | Emails promus rôle `Admin` à l'inscription |
| `Economy__StartingBalance` | non | Capital de départ FCFA (défaut 1000) |
| `Requests__PnjDelaySeconds` | non | Délai avant éligibilité PNJ (défaut 30) |
| `Requests__DiffusionDelaySeconds` | non | Délai avant diffusion d'une demande (défaut 5) |
| `Requests__PollSeconds` | non | Intervalle du service lifecycle (défaut 5) |
| `RateLimiting__PermitLimit` / `__WindowSeconds` | non | Rate limiting par IP (défaut 120/min) |

`appsettings.json` ne contient **aucun secret**. `appsettings.Development.json` contient
uniquement des credentials **locaux de développement** (postgres/docker + clé JWT jetable) ;
remplacez-les par les variables d'environnement hors de votre machine.

## Démarrage

```bash
# 1. Infra (depuis Backend/)
docker compose up -d

# 2. Migrations (crée les tables)
dotnet ef database update -p src/LomeLife.Infrastructure -s src/LomeLife.Api

# 3. Lancer l'API (http://localhost:5xxx selon launchSettings)
JWT_KEY="votre-cle-secrete-32-caracteres-min" \
ConnectionStrings__Postgres="Host=localhost;Port=5432;Database=lome_life;Username=postgres;Password=postgres" \
dotnet run --project src/LomeLife.Api
```

## Tests

```bash
dotnet test          # 39 tests : machine à états, idempotence wallet, intégration API (SQLite)
dotnet build         # compile les 5 projets
```

## Endpoints (enveloppe `{success, data, error}`)

| Endpoint | Auth | Idempotence |
|---|---|---|
| `POST /api/auth/register` · `POST /api/auth/login` | non | non |
| `GET/PATCH /api/characters/me` · `GET /api/characters/{id}` | oui | — |
| `GET /api/jobs` · `POST /api/jobs/activate` · `GET /api/jobs/me` | oui | activate : oui |
| `POST /api/requests` · `GET /api/requests` · `GET /api/requests/{id}` | oui | create : oui |
| `POST /api/requests/{id}/accept` · `/counter-offer` · `/confirm` · `/start` · `/complete` · `/cancel` · `/dispute` · `/rate` | oui | oui |
| `GET /api/wallet` · `GET /api/transactions?cursor&limit` | oui | — |
| `POST /api/payments` | oui | **obligatoire** |
| `POST /api/transport/rides` (alias Requests, CDC §9.1) | oui | oui |
| `POST /api/reports` · `GET /api/admin/reports` (rôle Admin) | oui / Admin | oui |

Machine à états des demandes : `PUBLISHED → DIFFUSED → NEGOTIATING → RESERVED → IN_PROGRESS → COMPLETED → PAID → RATED` (+ `CANCELLED`, `DISPUTED`).

## Dettes techniques connues

- Litiges (`DISPUTED`) : pas encore d'arbitrage admin — transitions manuelles uniquement.
- Escrow comptable : comptes `escrow:{requestId}` dans LedgerEntries (pas de table Wallet dédiée).
- Réservation/annulation PNJ : marquage `IsPnjEligible` uniquement — aucun PNJ n'exécute encore la prestation.
- CORS ouvert (`AllowAnyOrigin`) : à restreindre aux origines clients avant production.
- `GET /api/transactions` : curseur par date (pas de tri stable id+date composite).
- Redis provisionné (docker-compose) mais pas encore consommé (cache/présence futurs).
- Tests : EF SQLite fichier temporaire (les migrations PostgreSQL ne sont pas exercées en test).
