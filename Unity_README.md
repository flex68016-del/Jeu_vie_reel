# LomeLife — Projet Unity (client)

Client Unity du jeu **Lomé Life** (monde virtuel de Lomé, Togo). Ce dépôt contient le
projet Unity à la racine : `Packages/`, `ProjectSettings/`, `Assets/_Project/`.

Références : `AGENTS.md` (règles), `ARCHITECTURE.md` (architecture cible),
`Documentation/Cahier_des_charges_V3.md` (CDC de référence).

## Ouvrir le projet

1. **Prérequis** : Unity Editor **6000.0.87f1** ou supérieur (Unity 6 LTS).
   Le fichier `ProjectSettings/ProjectVersion.txt` impose cette version.
   Une licence Unity (Personnel gratuite suffit pour le prototype) est requise.
2. Ouvrir Unity Hub → *Add project from disk* → sélectionner ce dossier.
3. Premier import : Unity génère `ProjectSettings/ProjectSettings.asset`, les `.meta`
   et importe les packages du `Packages/manifest.json` (URP, Input System,
   Addressables, Netcode for GameObjects, Test Framework, uGUI).
4. **Scène de démarrage** : créer `Assets/_Project/Scenes/Bootstrap.unity`
   (nom imposé par le CDC §12.7), y placer un GameObject avec `GameBootstrap`
   et les managers listés dans ses champs sérialisés, puis l'ajouter
   dans *File → Build Settings → Scenes In Build*.

## Packages (manifest.json)

| Package | Usage |
|---|---|
| `com.unity.render-pipelines.universal` | Rendu URP — style low-poly stylisé (CDC §4) |
| `com.unity.inputsystem` | Entrées PC (clavier/souris/manette) + tactile Android |
| `com.unity.addressables` | Chargement à la demande (perf, CDC §14) |
| `com.unity.netcode.gameobjects` | Réseau temps réel — **version provisoire 2.14.0** |
| `com.unity.ugui` | Interface utilisateur (HUD, téléphone virtuel) |
| `com.unity.test-framework` | Tests EditMode (`LomeLife.Tests`) |

Si Unity refuse une version au premier import, laisser le Package Manager
résoudre la version compatible la plus proche (Window → Package Manager →
mettre à jour) et ajuster `manifest.json` en conséquence.

## ⚠️ Décision réseau à trancher (CDC §12.3)

**Photon Fusion vs Netcode for GameObjects doit être décidé par un essai
comparatif mesuré** (intégration, autorité serveur, coût, cross-platform,
évolutivité — voir le tableau CDC §12.3), pas sur préférence.

Le projet utilise **provisoirement NGO 2.x** (2.14.0) car :
- intégration native Unity, pas de service externe obligatoire au prototype ;
- la ligne 3.x de NGO exige Unity 6000.7+ (incompatible avec 6000.0.87f1).

Toute la couche réseau passe par `Scripts/Networking/NetworkManager.cs`
(wrapper isolé) et `ApiClient.cs` (backend métier REST) pour limiter le
coût d'une éventuelle migration vers Fusion. **Ne pas ajouter Photon**
avant l'essai comparatif.

## Architecture du code (vertical slice)

- `Scripts/Core` : `GameBootstrap` (point d'entrée, injection), `GameManager`
  (états Bootstrap / InWorld / InMenu).
- `Scripts/Networking` : `NetworkManager` (wrapper NGO, intentions uniquement),
  `ApiClient` (REST backend, `Idempotency-Key` sur les POST — CDC §12.6).
- `Scripts/Player`, `Scripts/Camera` : déplacement 3e personne, interactions,
  caméra 1re/3e personne (touche C / bouton UI, souris tactile).
- `Scripts/Jobs` : `JobManager` (un seul métier actif, réputation) +
  `RequestManager` (publish/accept/counter-offer/complete via API).
- `Scripts/Economy` : `MoneyManager` — affichage seul, serveur autoritaire.
- `Scripts/Transport` : `TransportManager` — états de course zémidjan (CDC §9.1).
- `Scripts/World` : `TimeManager` (jour = 48 min paramétrable, CDC §11.1),
  `WeatherManager`, `NPCController` (ambiance + PNJ de secours « PNJ »).
- `Scripts/UI` : `VirtualPhone` — 9 apps du CDC §10.1, phrases prédéfinies
  uniquement (pas de chat libre, CDC §10.2).
- `Scripts/Security` : `InputValidator` — validation client, le serveur revalide.
- `ScriptableObjects/Settings` : `JobData` (config statique, CDC §12.9).
- `ScriptableObjects/Tests` : tests EditMode `LomeLife.Tests` (asmdef dédiée).

Pas de `ServiceLocator` : injection par champs sérialisés dans `GameBootstrap`
(KISS — ajouter un locator seulement si le graphe de dépendances grossit).

## Règles à respecter (AGENTS.md)

- Serveur autoritaire : le client n'envoie que des intentions ; jamais de
  soldes/contrats/inventaires modifiés localement.
- Un seul métier actif par joueur (CDC §5.4).
- PNJ de secours clairement identifiés, jamais pour détourner une demande
  acceptée par un joueur qualifié.
- Enseignes fictives, pas de chat libre, pas de secrets dans le code.
- Tests critiques (paiements, transitions de requests) : côté backend
  (`Backend/Tests`), pas dans ce projet.

## Prochaines étapes

1. Installer Unity 6000.0.87f1+, ouvrir le projet, laisser l'import se faire.
2. Créer `Bootstrap.unity`, configurer les références de `GameBootstrap`,
   ajouter la scène aux Build Settings.
3. Configurer `ApiClient._baseUrl` vers le backend (`Backend/`), créer les
   assets `JobData` (zemidjan, directeur) dans `ScriptableObjects/Settings`.
4. Essai comparatif réseau Photon Fusion vs NGO (CDC §12.3) avant tout engagement.
5. Art : suivre `Documentation/Fiches DA/` (low-poly stylisé, CDC §4).
