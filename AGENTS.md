# AGENTS.md — Règles du projet Lomé Life

Règles pour tout contributeur humain ou agent IA travaillant sur ce dépôt. Le cahier des charges de référence est `Documentation/Cahier_des_charges_V3.md` — le lire avant toute implémentation.

## 1. RÈGLE GIT — OBLIGATOIRE

- **JAMAIS** de trailer `Co-Authored-By`, **JAMAIS** de mention « Generated with … » ou tout crédit d'outil IA dans les messages de commit.
- Format de commit conventionnel : `<type>: <description>`
  - Types : `feat`, `fix`, `refactor`, `docs`, `test`, `chore`, `perf`, `ci`.
- Ne **pas** modifier la configuration git locale (auteur déjà configuré).
- Ne pas pousser ni committer sans demande explicite de l'utilisateur.

## 2. Principes de conception non négociables (CDC)

- **Serveur autoritaire** : le client Unity envoie des intentions ; le serveur valide. Soldes, paiements, inventaires, contrats : jamais modifiables côté client.
- **Idempotence** : toute opération financière ou à effet de bord exige `Idempotency-Key`.
- **Transactions financières** : atomiques, journalisées (LedgerEntries en partie double).
- **Monnaie** : FCFA virtuel sans valeur réelle ; non achetable ni convertible (CDC §18.3).
- **Un seul métier actif** à la fois par joueur (multi-métiers = acquisition multiple, usage unique — CDC §5.4).
- **PNJ de secours** : clairement identifiés, limités, jamais pour détourner une demande acceptée par un joueur qualifié.
- **Pas de chat libre ni vocal** au prototype : phrases prédéfinies et émoticônes (CDC §10.2).
- **Enseignes fictives** : aucune marque ou identité commerciale réelle (CDC §3.3).
- **Pas d'élément protégé** de GTA ou d'autres jeux (CDC §4.6).

## 3. Structure du dépôt

```
Documentation/           # CDC, fiches DA
Assets/_Project/         # (à venir) client Unity
  Scripts/{Core,Networking,Player,Camera,Jobs,Economy,Businesses,
           Transport,Commerce,Social,Inventory,World,Missions,UI,Security}
  ScriptableObjects/{Settings,Tests}
Backend/{Api,Application,Domain,Infrastructure,Workers,Tests}
```

Respecter la séparation des couches backend : `Api → Application → Domain` ; `Infrastructure`/`Workers` en périphérie. `ScriptableObjects/Settings` = configuration statique uniquement ; jamais de données de joueur dans les assets Unity.

## 4. Conventions de code

### C# / .NET

- `async/await` pour tout I/O ; pas de `.Result` / `.Wait()` bloquants dans le code async.
- DTO à la frontière API ; jamais d'entités EF exposées directement.
- Validation des entrées à la limite (contrôleurs / handlers) avec messages d'erreur clairs.
- Requêtes paramétrées uniquement (EF Core LINQ — pas de SQL concaténé).
- Pas de `Console.WriteLine` en production : logging structuré (`ILogger`).
- Immutabilité : préférer créer de nouveaux objets plutôt que muter.

### Unity (quand le client existera)

- Un script par fichier, nommage `PascalCase` ; un `MonoBehaviour` par fichier.
- La logique métier et financière vit dans le backend — le client n'affiche et ne soumet que des intentions.
- Cache local = réglages et données non autoritaires uniquement (CDC §12.8).

### Général

- **KISS / YAGNI** : pas de fonctionnalité spéculative, pas d'abstraction à usage unique.
- Changements chirurgicaux : ne toucher que ce qui est nécessaire.
- Fonctions courtes, fichiers cohérents, erreurs gérées explicitement, pas de secrets en dur.

## 5. Sécurité — règles absolues

- Aucun secret dans le code (clés API, mots de passe, tokens) : variables d'environnement / gestionnaire de secrets.
- Jamais d'exécution de texte utilisateur (`eval`, `exec`, commandes shell construites).
- Requêtes de base de données paramétrées uniquement.
- Confirmation explicite avant toute suppression.
- Ne jamais désactiver une protection (SSL/TLS, validation, rate limiting) pour « faire marcher ».
- Valider toutes les entrées utilisateur ; messages d'erreur sans fuite de données sensibles.

## 6. Tests

- Couverture cible ≥ 80 % sur le code backend.
- TDD pour les fonctionnalités et corrections : test d'abord, puis implémentation.
- Tests critiques : paiements (idempotence, double paiement), transitions d'états des `Requests`, permissions.

## 7. Documentation

- Mettre à jour `ARCHITECTURE.md` / `API_DOCUMENTATION.md` quand une décision ou un endpoint change.
- `CREDITS.md` et `LICENSES.md` doivent être tenus à jour pour chaque asset ajouté (vérifier la licence avant intégration).
- Les fiches `Documentation/Fiches DA/` guident la production artistique — ne pas y déroger sans validation du porteur.
