# Fiche DA — Hôtel 2 Février

> Fiche de production graphique (CDC §4.3). Lieu de rendez-vous d'affaires, hackathon et événements collectifs (CDC §3.2, §11.3). **Extension proche.**

## Position et coordonnées

- **Lieu** : Hôtel 2 Février, Place de l'Indépendance, Lomé (face au Palais des Congrès).
- **Coordonnées** : **6°07′42″N, 1°12′54″E** — soit **6.1285° N, 1.2151° E** (listing cartographique de l'hôtel ; adresse : Place de l'Indépendance, BP 131).
- **Éléments réels adjacents** : Palais des Congrès (face), Monument de l'Indépendance (avenue du 2 Février), axe vers le boulevard du 13 Janvier et le centre-ville.
- **Usage Unity** : zone événementielle au nord-ouest du centre ; ~100–200 m de jeu autour du parvis + intérieur (CDC §3.5). Distance indicatives vers Assigamé ~10–15 min de trajet en jeu.

## À observer

- **Silhouette de la tour** et volumes du centre administratif (réf. Hermannkass + site officiel).
- **Socle, parvis et entrée** : espace de rendez-vous client ↔ zémidjan (CDC §9.1 étape 5).
- **Environnement du centre administratif** : rues adjacentes, bureaux, stationnement.
- **Intérieur événementiel** : salle pour hackathon (3 joueurs + PNJ éventuel), scène, estrade.
- Rendre le lieu **reconnaissable sans reproduction exhaustive** (CDC §3.3).
- **Données réelles du lieu** (site officiel, à styliser) : ~9 espaces événementiels, grand auditorium « Concorde » ~800 m², dôme « Evala » ~260 m², salle de bal « Fazao » ~1 350 m², ~320 chambres — dimensions utiles pour calibrer les intérieurs.

## Typologies de bâtiments et objets à modéliser

- **Extérieur — la tour** :
  - Immeuble en hauteur (silhouette fine, ~15–20 étages équivalent) en béton, baies vitrées, corniches.
  - Socle commercial : rez-de-chaussée avec entrées, marquise auvent, colonnes.
  - Parvis : esplanade minérale, emplacements taxis/zémidjans, drapeaux, jardinières.
  - Enseigne fictive en lettres stylisées (pas de logo réel) + éclairage architectural.
- **Rues adjacentes** :
  - Bureaux, ambassades, immeubles moyens — le « centre administratif » est plus propre et plus dégagé que le marché : trottoirs en dalles, haies, stationnement automobile.
  - Moins de câbles aériens sauvages, mais still présente en périphérie.
- **Intérieur événementiel** :
  - Grande salle type auditorium (rangs de chaises orientés vers scène), estrade, pupitre, micros.
  - Salle de hackathon : tables regroupées en îlots, chaises, prises, écran(s) de projection, signalétique intérieure fictive (panneaux « Salle Concorde », « Salle Evala » — noms réels du lieu mais génériques, à valider).
  - Hall : réception, banque, escalator (bâtiment haut), ascenseurs.
- **Éclairage** : projecteurs de façade, enseigne lumineuse la nuit, éclairage de parvis.

## Ambiance

- **Jour** : flux de cadres et clients, taxis en dépose minute, séminaristes entre deux sessions.
- **Événement (hackathon)** : concentration, écrans lumineux, café, passage de PNJ livreurs.
- **Soir** : tour illuminée, enseigne allumée, parvis éclairé — **point de repère nocturne de la carte** (voir fiche cohérence globale §5).
- **Son** : intérieur — climatiseur, conversations posées, applause épars ; extérieur — avenue plus calme que le marché, klaxons ponctuels.

## Palette de couleurs

| Élément | Hex |
|---|---|
| Façade béton de la tour | `#C9C4B8`, `#B8B2A4` |
| Vitrages | `#2E4A5E`, `#4A6B7E` (jour) / `#F2C230` (intérieur allumé) |
| Socle / marbre parvis | `#D8D2C4`, `#CFC8B8` |
| Accent signature | `#1F6FB2` (bleu institutionnel fictif) |
| Enseigne nuit | `#F2C230` (lumière chaude) |
| Voie / stationnement | `#5C5F63` |

## Assets nécessaires

### Depuis les sources libres

- **Quaternius** : Ultimate Modular City — immeubles moyens et tours stylisées ; building kits pour le socle.
- **Kenney** : Furniture Kit (tables, chaises de conférence), City Kit Commercial ; Mini Characters pour PNJ.
- **Poly Haven** : textures CC0 — béton, marbre, vitres (PBR léger).
- **Mixamo** : animations — assis/écoute, frappe clavier (hackathon), conversation, présentation.
- **Unity** : ascenseurs/escalator (kit), lumières de façade.

### À modéliser sur mesure

- **Silhouette de la tour** : le bâtiment réel est spécifique ; créer une version stylisée reconnaissable (hauteur, socle vitré, marquise) sans reproduction exhaustive (CDC §3.3).
- **Intérieur hackathon** : agencement de la salle (tables îlots, écrans, estrade) — probablement custom selon le level design validé.
- **Enseigne fictive + éclairage de façade**.
- **Mobilier de réception/banque** si non couvert par Kenney.

## Références photographiques

| Sujet | Fichier local | Auteur | Licence |
|---|---|---|---|
| Tissu urbain / centre de Lomé (contexte) | `Ville de Lomé.jpg` | Essowoe | CC BY-SA 4.0 |

| Référence externe (non archivée) | Source | Auteur | Licence |
|---|---|---|---|
| Hôtel 2 Février (tour, lieu) | Wikimedia Commons — Hermannkass | Hermannkass | CC BY-SA 4.0 |
| Salle d'événements / congrès | Site officiel 2fevrier.com | — | Documentation descriptive, pas photo |

> **Action** : la photo Wikimedia de Hermannkass doit être téléchargée depuis sa page source et archivée dans `Documentation/References/Photos/` avec mise à jour de `_INDEX.json` (elle n'est pas encore dans le lot local). Voir CDC Annexe A.

## À observer sur le terrain

- **Parvis réel** : dimensions, matériaux (dalles ? pelouse ?), zones d'attente taxi/zémidjan, accès piéton.
- **Entrée et sas** : flux d'arrivée, vérification d'accès, affichage.
- **Salle d'événements** : plan réel (disposition tables/chaises), hauteur sous plafond, éclairage, emplacements caméras — indispensable pour le level design hackathon (CDC §11.3).
- **Rues adjacentes** : quel niveau d'animation (bureaux, ambassades), stationnement, passage piéton.
- **Nuit** : quelles façades sont illuminées, couleur de l'éclairage (photo de nuit à prendre).
- **Ambiance sonore** : hall d'hôtel (réverbération), extérieur Place de l'Indépendance aux heures de pointe.
