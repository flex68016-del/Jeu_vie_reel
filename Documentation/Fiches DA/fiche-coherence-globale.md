# Fiche DA — Cohérence globale du monde de Lomé

> Fiche de production graphique transverse (CDC §4.1, §4.5, §3.5). Règles communes à toutes les fiches de zone : style, marques, palette, LOD, budgets Android, cycle jour/nuit et météo, échelle de la carte.

## 1. Style 3D low-poly stylisé

- **Style** : low-poly stylisé, lisible, chaleureux (CDC §4.1). Silhouettes simples, facettes assumées, pas de PBR lourd sur les assets de proximité.
- **Règle des détails identitaires** : le style doit conserver les éléments qui font « Lomé » — matériaux de façades (béton, parpaings, tôles), tissus wax, motos, mobilier urbain, signalétique, objets du quotidien (CDC §4.1, §3.3).
- **LOD systématique** : 2–3 niveaux de détail par asset (proximité / milieu / fond). Les bâtiments d'arrière-plan restent en niveau « décor » (CDC §3.4).
- **Un seul moteur de matériaux** : palette via vertex colors ou atlas de textures partagé ; éviter les matériaux uniques par objet.

## 2. Règles communes (non négociables)

- **Enseignes fictives** : aucune marque, enseigne ou identité commerciale réelle (CDC §3.3, AGENTS.md §2). Textes d'enseignes en formes abstraites ou typographie générique inventée.
- **Pas de marques réelles** : motos, voitures, produits — marques inventées ou génériques. Vérifier chaque asset tiers (Kenney, Quaternius, etc.) : pas de logo tiers visible.
- **Aucune référence protégée** : rien de GTA ou d'autres jeux (CDC §4.6).
- **Données de joueur hors assets** : les ScriptableObjects contiennent la configuration statique uniquement (AGENTS.md §4) — aucune donnée de joueur dans les assets Unity.
- **Licence avant intégration** : tout asset externe est consigné dans `CREDITS.md` et `LICENSES.md` avant commit (AGENTS.md §7).

## 3. Palette tropicale partagée

Palette de base commune à toutes les zones (les fiches de zone peuvent l'affiner) :

| Rôle | Hex | Usage |
|---|---|---|
| Terre / terre cuite | `#B5651D` | Accotements, sols non revêtus |
| Terre foncée | `#6E4B2A` | Murs anciens, bois |
| Macadam | `#5C5F63` | Chaussées |
| Tôle / zinc | `#8A8F96` | Toitures, bardages |
| Blanc cassé | `#EDE6D6` | Murs, façades chaulées |
| Jaune savane | `#F2C230` | Toitures, signalétique |
| Orange brique | `#C77B3F` | Façades, commerces |
| Rouge pagne | `#C62B2B` | Textiles, accents |
| Vert feuille | `#2F6B3A` / `#7FB069` | Végétation, ombrage |
| Bleu ciel Lomé | `#9FD3E8` | Ciel de base, lointain |
| Bleu nuit | `#1F2A44` | Ciel nocturne, silhouettes |

Tex tiles wax : générer par atlas (motifs géométriques abstraits) plutôt que de reproduire des tissus réels.

## 4. Budgets Android

- Cible : mobile milieu de gamme (CDC §14.1). Triangles par zone, draw calls limités.
- Textures : 512 px max pour la plupart des assets, 1024 px pour les héros (Grand Marché, Hôtel 2 Février).
- Regroupement : static batching sur le bâti, GPU instancing pour les étals/objets répétés (tables, chaises, motos en station).
- Effets météo simplifiés sur Android (CDC §4.5) : pluie = particules + son + assombrissement, pas de shader lourd.

## 5. Cycle jour/nuit et météo (CDC §4.5, §11)

- **Cycle** : une journée virtuelle = 48 min réelles (paramètre à tester, CDC §11.1).
- **Heures de pointe** (CDC §11.2) : densité de motos et de piétons accrue, klaxons plus fréquents.
- **Jour de grand marché** : activité commerciale renforcée à Assigamé.
- **Pluie** : circulation ralentie, ambiance sonore modifiée, état des routes visuellement dégradé (boue, flaques simplifiées).
- **Orages** : ciel couvert → éclaircies ; éclairage plus contrasté.
- **Nuit** : éclairage domestique (Hédzranawoé, Kégué), enseignes et lampes de rue allumées, tour de l'Hôtel 2 Février illuminée comme point de repère.
- **Éclairage** : soleil tropical dur, ombres courtes ; nuit = point lights sparingly (budget).

## 6. Échelle et carte compacte (CDC §3.5)

- **Distances raccourcies** pour le rythme de jeu, mais **relations spatiales et repères visuels crédibles** : le joueur doit pouvoir se repérer par les masses (marché, tour, stade) et les axes (avenues).
- **Ratio indicatif** : 1 unité Unity ≈ 2–3 m réels dans la zone prototype ; à valider en playtest.
- **Repères forts par zone** : Grand Marché (volume, bric-à-brac coloré), Hôtel 2 Février (tour éclairée), stade de Kégué (ovale vert), mer (limite ouest/nord selon orientation retenue).
- **Continuité urbaine** : mêmes modules de rues, poteaux et câbles aériens traversent les zones — la ville doit se lire d'une zone à l'autre.

## 7. Assets mutualisés entre fiches

Produire une **bibliothèque commune** une seule fois, réutilisée par toutes les zones :

- Bâches, parasols, tables/étals génériques, pagnes/tissus (atlas)
- Poteaux électriques, câbles aériens (spline), panneaux, poubelles
- Motos-zémidjans (voir `fiche-zemidjan.md`), taxis, voitures citadines
- PNJ de base (marche, attente, transaction) — Mixamo + retargeting
- Ambiances audio : marché, rue, pluie, nuit (voir §4.3 CDC — fiche audio à créer séparément)

> Sources candidates (CDC §4.6) : Kenney, Quaternius, Poly Haven, Mixamo, Unity Asset Store / Fab. Vérifier chaque licence avant intégration ; tenir `CREDITS.md` et `LICENSES.md` à jour (AGENTS.md §7).
