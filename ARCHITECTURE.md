# ARCHITECTURE — Lomé Life

Document d'architecture technique, basé sur la section 12 du [Cahier des charges V3](Documentation/Cahier_des_charges_V3.md). Ce fichier décrit la cible ; le code n'est pas encore implémenté.

## 1. Principes (CDC §12.1)

- **Architecture modulaire** : client de jeu, simulation réseau, backend métier et stockage persistant sont séparés.
- **Serveur autoritaire** : le client envoie une intention d'action, le serveur valide et décide.
- **Décisions mesurées** : le choix réseau (Photon Fusion vs Netcode for GameObjects) se fera après un essai comparatif chiffré (CDC §12.3), pas sur préférence.
- **Monde logique unique** : un univers unique peut être soutenu par plusieurs serveurs de zone ; le joueur ne choisit ni région ni shard permanent. La transition entre zones préserve identité, contrats et transactions.
- **Pas de promesse non mesurée** : la capacité cible est fixée après tests de charge (hypothèse : 8–16 joueurs par session au prototype).

## 2. Vue d'ensemble

```
┌─────────────────────┐         ┌──────────────────────────┐
│  Clients Unity      │         │  Backend métier (REST)   │
│  PC / Android       │         │  ASP.NET Core             │
│  (Photon Fusion /   │         │  Comptes, métiers,        │
│   NGO — à trancher) │         │  demandes, contrats,      │
└─────────┬───────────┘         │  paiements, admin         │
          │                     └──────┬───────────┬─────────┘
          │  temps réel (positions,    │           │
          │  véhicules, événements)    │           │
          ▼                            ▼           ▼
┌──────────────────────────┐   ┌────────────┐ ┌────────┐
│ Serveur de jeu           │   │ PostgreSQL │ │ Redis  │
│ autoritaire / dédié      │   │ persistance│ │ cache /│
│ (simulation zone)        │   │            │ │ présence│
└──────────────────────────┘   └────────────┘ └────────┘
```

### Responsabilités

| Composant | Responsabilité |
|---|---|
| Clients Unity (PC/Android) | Rendu, entrées, HUD, caméra 1ʳᵉ/3ᵉ personne, présentation des données serveur |
| Serveur de jeu autoritaire | Positions, déplacements, véhicules, événements temps réel ; validation des actions de jeu |
| Backend métier (ASP.NET Core) | Comptes, métiers, demandes, contrats, paiements, entreprises, administration |
| PostgreSQL | Persistance : comptes, progression, économie, contrats, historique |
| Redis | Cache et présence lorsque nécessaire (état de session, files temps réel) |
| Stockage objet | Images, fichiers, contenus (à choisir lors de l'implémentation) |

## 3. Règles du serveur autoritaire (CDC §12.6)

1. Le client envoie une **intention d'action** ; le serveur valide et décide.
2. Soldes, paiements, inventaires et contrats **ne sont jamais modifiables directement par le client**.
3. Déplacements contrôlés : vitesse, collisions, limites de zone et plausibilité.
4. Transactions **idempotentes, atomiques et journalisées**.
5. Le serveur contrôle l'horloge commune et les récompenses.

## 4. Arborescence Unity cible (CDC §12.7)

```
LomeLife/
└── Assets/_Project/
    ├── Art/
    │   ├── Characters/
    │   ├── Environments/
    │   ├── Vehicles/
    │   └── UI/
    ├── Audio/
    ├── Animations/
    ├── Scenes/
    ├── Prefabs/
    ├── Materials/
    ├── Scripts/
    │   ├── Core/            # GameManager, bootstrap, états généraux
    │   ├── Networking/      # NetworkManager, session, reconnexion, synchro
    │   ├── Player/          # PlayerController, CharacterManager
    │   ├── Camera/          # CameraController (1ʳᵉ / 3ᵉ personne)
    │   ├── Jobs/            # JobManager, SkillManager, ReputationManager
    │   ├── Economy/         # MoneyManager (affichage), appels API wallet
    │   ├── Businesses/      # BusinessManager, recrutement, salaires
    │   ├── Transport/       # TransportManager, courses, itinéraires
    │   ├── Commerce/        # Produits, commandes, boutiques
    │   ├── Social/          # Amis, blocage, signalement, messages
    │   ├── Inventory/       # Inventaire local (cache non autoritaire)
    │   ├── World/           # TimeManager, WeatherManager, zones, PNJ
    │   ├── Missions/        # Requests, contrats, hackathon
    │   ├── UI/              # HUD, téléphone virtuel, menus
    │   └── Security/        # Validation côté client, anti-triche léger
    ├── ScriptableObjects/
    │   ├── Settings/        # JobData, TaskData, EventData, ServiceData,
    │   │                    # PriceData, ItemData, VehicleData, BusinessTypeData
    │   └── Tests/
    └── (Tests/ hors Assets si EditMode/PlayMode tests)
```

Note : `ScriptableObjects/Settings` contient les **données de configuration statiques** (CDC §12.9). Les données dynamiques (joueurs, soldes, transactions) résident côté serveur et en base — jamais dans des assets.

### Modules principaux (CDC §12.8)

| Module | Responsabilité |
|---|---|
| GameManager | Cycle de vie du client et état général |
| NetworkManager | Connexion, reconnexion, sessions, synchronisation |
| PlayerController / CameraController | Déplacement, actions, caméra 1ʳᵉ/3ᵉ personne |
| CharacterManager | Apparence et identité du personnage |
| TimeManager / WeatherManager | Horloge et météo partagées |
| JobManager / SkillManager | Métiers, compétences, changement de métier |
| RequestManager | Demandes, négociation, réservation, états de prestation |
| MoneyManager / EconomyManager | Affichage du solde ; règles financières côté serveur |
| ReputationManager | Notes, pénalités, réputation par métier |
| BusinessManager | Entreprises, employés, salaires, contrats |
| TransportManager | Courses, conducteurs, itinéraires, livraisons |
| HackathonManager | Équipes, jauges, mini-jeux, récompenses |
| NPCController | Ambiance, tutoriel, secours PNJ limités |
| Save/Sync services | Synchronisation backend ; stockage local limité aux réglages et cache non autoritaire |

## 5. Arborescence Backend cible (CDC §12.7)

```
Backend/
├── Api/              # ASP.NET Core : contrôleurs/minimal APIs, auth, middlewares
├── Application/      # Cas d'usage, DTO, interfaces (dépend de Domain)
├── Domain/           # Entités, value objects, règles métier pures
├── Infrastructure/   # EF Core / PostgreSQL, Redis, stockage objet, HTTP clients
├── Workers/          # Tâches de fond : expiration contrats, PNJ de secours, métriques
└── Tests/            # Tests unitaires et d'intégration
```

Règles de dépendance : `Api → Application → Domain` ; `Infrastructure` et `Workers` référencent `Application`/`Domain`. Le domaine ne dépend d'aucune infrastructure.

## 6. Modèle de données minimal (CDC §12.10)

UUID recommandés pour tous les identifiants. Les opérations financières conservent un registre d'écritures, des clés d'idempotence et des références de contrat. Le solde affiché est une **projection contrôlée par le serveur**.

| Domaine | Entités principales |
|---|---|
| Identité | Users, Characters, Sessions, CharacterAppearance |
| Progression | Jobs, CharacterJobs, Skills, Reputation |
| Économie | Wallets, Transactions, LedgerEntries |
| Travail | Requests, Contracts, ServiceOffers, WorkHistory |
| Entreprise | Businesses, Employees, JobOffers, Payroll |
| Transport | Vehicles, Rides, Routes, DriverAvailability |
| Commerce | Products, Inventory, Orders, Storefronts |
| Monde | Zones, Properties, Rentals, Events, WorldState |
| Social | Friendships, Messages, Blocks, Reports, ModerationActions |

### Invariants financiers

- `Wallets` : solde courant (projection) + version pour contrôle de concurrence.
- `Transactions` : intention d'opération (idempotency key, montant, motif, statut).
- `LedgerEntries` : écritures en partie double (débit/crédit) — append-only, jamais modifiées.
- Toute opération : **atomique** (transaction SQL unique), **idempotente** (`Idempotency-Key`), **journalisée**.

## 7. Flux types

### Course de zémidjan (résumé CDC §9.1)

1. Client publie une demande (origine, destination, type de service) → `POST /api/transport/rides` ou système de `Requests`.
2. Serveur diffuse aux conducteurs éligibles à proximité.
3. Conducteur accepte ou contre-offre → `POST /api/requests/{id}/accept` / `counter-offer`.
4. Client confirme ; montant réservé sur le portefeuille virtuel.
5. Prise en charge confirmée par les deux parties.
6. Trajet ; arrivée confirmée.
7. Paiement exécuté côté serveur (idempotent) ; évaluations.

### Déconnexion (CDC §13.2)

État enregistré, personnage retiré de la simulation active, contrats suivis côté serveur, restauration à la reconnexion. Aucune activité ne continue hors ligne sauf règle explicite.

## 8. Considérations transverses

- **Performance (CDC §14)** : LOD, occlusion culling, instancing, Addressables, interest management, synchronisation adaptée à la distance ; 30 FPS visés sur Android 3 Go de RAM, 60 FPS PC ; application < 200 Mo visée.
- **Sécurité (CDC §13.3)** : authentification et sessions, rate limiting, validation serveur, détection de duplication, sauvegardes testées, RBAC admin.
- **Vie privée (CDC §13.4)** : collecte minimale, pas de géolocalisation réelle, suppression de compte, conformité loi togolaise n° 2019-014 à vérifier avec un juriste.
