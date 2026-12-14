# Lomé Life

> **Une ville. Des métiers. Des vies qui dépendent les unes des autres.**

Jeu vidéo 3D multijoueur de simulation de vie urbaine inspiré de Lomé (Togo). Les joueurs ne se contentent pas d'habiter une ville décorative : ils font fonctionner une partie de son économie et de ses services. Un directeur commande un zémidjan conduit par un autre joueur ; une moto en panne appelle un mécanicien joueur ; une entreprise recrute, un développeur livre une prestation, un commerçant fournit les biens du quotidien.

- **Version du CDC :** 3.0 (14 décembre 2026)
- **Porteur du projet :** ALY — Lomé, Togo
- **Statut :** fondation du dépôt — aucun code de jeu n'est encore implémenté.

## Vision

Créer une ville virtuelle inspirée de Lomé dans laquelle chaque joueur construit sa vie sociale et professionnelle, développe ses compétences, gagne de la monnaie virtuelle et participe à une communauté persistante. Les PNJ servent à l'ambiance, au tutoriel et de secours limité — jamais pour remplacer un joueur humain disponible.

Décisions de conception retenues (CDC § Synthèse) :

| Dimension | Décision |
|---|---|
| Monde | Persistant : progression, biens, contrats et économie conservés côté serveur |
| Univers | Un monde logique partagé ; infrastructure distribuée possible |
| Caméra | Première et troisième personne, bascule contrôlée |
| Métiers | Multi-métiers en vision cible ; prototype limité à deux rôles puis extension |
| Économie | Hybride : échanges entre joueurs et interventions système encadrées |
| Plateformes | PC et Android, cross-platform, progression commune |
| Direction artistique | 3D low-poly stylisée, références photographiques réelles de Lomé |

## Stack technique

| Couche | Technologie |
|---|---|
| Moteur client | Unity LTS, C# (cible PC + Android) |
| Réseau de jeu | Photon Fusion ou Unity Netcode for GameObjects — essai comparatif obligatoire (CDC §12.3), non encore tranché |
| Serveur de jeu | Serveur dédié / mode serveur autoritaire |
| Backend métier | ASP.NET Core / C# |
| API | REST + canaux temps réel pour les événements adaptés |
| Base de données | PostgreSQL |
| Cache / présence | Redis selon les besoins |
| Stockage fichiers | Stockage objet (à définir) |
| Versionnement | Git, GitHub, CI |

## Structure du dépôt

```
Jeu_vie_reel/
├── README.md                  # Ce fichier
├── ARCHITECTURE.md            # Architecture technique (modulaire, serveur autoritaire)
├── API_DOCUMENTATION.md       # Endpoints REST et conventions (enveloppe, idempotence)
├── AGENTS.md                  # Règles du projet pour les agents IA (conventions + règle Git)
├── CREDITS.md                 # Crédits des assets et sources (CDC §4.6)
├── LICENSES.md                # Registre des licences des ressources
├── Documentation/
│   ├── Cahier_des_charges_V3.md   # CDC complet (source de vérité fonctionnelle)
│   └── Fiches DA/                 # Fiches de production graphique (Assigamé, Hôtel 2 Février, etc.)
└── (à venir)
    ├── Assets/_Project/           # Projet Unity : Art, Audio, Scripts, ScriptableObjects...
    └── Backend/                   # Solution .NET : Api, Application, Domain, Infrastructure, Workers, Tests
```

L'arborescence détaillée Unity et backend est décrite dans `ARCHITECTURE.md` (§ Arborescences cibles).

## Documentation

| Document | Contenu |
|---|---|
| [Documentation/Cahier_des_charges_V3.md](Documentation/Cahier_des_charges_V3.md) | Cahier des charges fonctionnel et technique complet (23 sections + annexes) |
| [ARCHITECTURE.md](ARCHITECTURE.md) | Architecture modulaire, modèle de données, règles serveur autoritaire |
| [API_DOCUMENTATION.md](API_DOCUMENTATION.md) | API REST indicative, conventions d'enveloppe et d'idempotence |
| [AGENTS.md](AGENTS.md) | Conventions de code et règles Git pour les contributeurs IA |
| [CREDITS.md](CREDITS.md) / [LICENSES.md](LICENSES.md) | Sources d'assets et suivi des licences |
| `Documentation/Fiches DA/` | Fiches artistiques par lieu (Assigamé, Hôtel 2 Février, Hédzranawoé, Kégué, zémidjan) |

## État d'avancement

| Phase | Contenu | Statut |
|---|---|---|
| Fondations | Structure du dépôt, documentation, conventions | En cours — socle documentaire posé |
| 0. Essai réseau | Deux joueurs PC/Android qui se voient et se déplacent | Non démarré |
| 0.1–0.5, 1.0 | Voir planning CDC §16 | Non démarré |

Aucun gameplay, aucune API et aucune scène Unity n'existe encore. Le dépôt contient uniquement la documentation de référence et les conventions.

## Getting started

### Backend (ASP.NET Core)

Le backend n'existe pas encore. Quand la solution `Backend/` sera créée (structure : `Api`, `Application`, `Domain`, `Infrastructure`, `Workers`, `Tests`), le démarrage attendu sera :

```bash
cd Backend/Api
dotnet restore
dotnet run
```

Prérequis : .NET SDK (LTS), PostgreSQL local ou de test, Redis optionnel. Les variables de connexion seront passées par variables d'environnement / `appsettings.Development.json` (jamais de secrets en dur — voir `AGENTS.md`).

### Client Unity

Le client Unity n'existe pas encore. Quand `Assets/_Project/` sera peuplé, ouvrir le dossier du projet (celui contenant `Assets/`) dans **Unity Hub** avec la version LTS retenue, laisser l'éditeur importer les assets, puis ouvrir la scène principale.

### Vérifications rapides

```bash
git status          # working tree propre hors fichiers de travail
```

## Règles essentielles

- **Serveur autoritaire** : le client Unity envoie des intentions ; soldes, paiements, inventaires et contrats ne sont jamais modifiables côté client (CDC §12.6).
- **Idempotence** : toutes les opérations financières exigent une clé d'idempotence.
- **Git** : commits au format conventionnel `<type>: <description>`, aucun crédit d'outil IA ni trailer `Co-Authored-By` (voir `AGENTS.md`).
