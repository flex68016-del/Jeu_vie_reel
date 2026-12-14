# Fiche DA — Zémidjan

> Fiche de production graphique (CDC §4.3). Véhicule et métier emblématiques du prototype — **course complète joueur↔joueur dès la v0.2** (CDC §15). Référence photo : Rtemanou, CC BY 4.0.

## Position et coordonnées

- **Nature** : le zémidjan n'est pas un lieu mais un **métier + véhicule** — ses « coordonnées » sont les points de stationnement et d'activité sur toute la carte.
- **Points chauds réels** :
  - Parvis/abords du Grand Marché (~6.1256° N, 1.2254° E) — stationnement dense.
  - Place de l'Indépendance / Hôtel 2 Février (~6.1285° N, 1.2151° E) — dépose minute.
  - Arrêts le long des avenues de transit (sorties de quartier).
  - Marché de Hédzranawoé (~6.182° N, 1.240° E) — stationnement périphérique.
- **Usage Unity** : système de spawn/déspawn des motos PNJ le long des axes routiers ; points de stationnement balisés aux abords des zones d'intérêt (voir `fiche-coherence-globale.md` §6).

## À observer

- **Types de motos** : cylindrée, carénage, état (neuve ↔ usée), marques fictives.
- **Accessoires** : coffre top-case, sacoches, repose-pieds arrière, pot d'échappement, antirouille.
- **Vêtements** : casque (obligatoire visuellement), gilet, tenue de travail, pagne pour passagère éventuelle.
- **Posture de conduite** : position assise, appui, conduite urbaine.
- **Stationnement** : alignement en bord de rue, appui sur béquille, zones de stationnement.
- **Comportements** : attente de course, chargement passager/collis, négociation tarif, course (CDC §9).
- **Coquille visuelle** : le zémidjan togolais = moto type « zem »/CG, souvent 100–150cc, customisation très variable.

## Typologies de motos et objets à modéliser

- **Variantes de moto** :
  - Cylindrée basse (100–125cc, usage quotidien) ↔ cylindrée moyenne (150cc+).
  - États : neuve (peinture vive) ↔ usée (écaillée, rouille au pot, stickers fantômes).
  - Carénages : avec carénage avant (style scooter) ↔ sans (barre).
  - Options : top-case arrière, sacoches latérales, porte-bagages, antenne, phare led/ampoule.
- **Couleurs** : palette très variée — rouge, bleu, jaune, vert, noir, blanc + deux tons ; liserés.
- **Conducteur** :
  - Casque (intégral ou jet) — obligatoire visuellement ; gilet réfléchissant orange pour les pros.
  - Tenue : chemise/pagne, tenue de travail, sandales/chaussures, pagne passager.
- **Stationnement** : béquille latérale, file le long du bord de rue, clustering aux arrêts, motos en travers (non conforme mais réel).
- **Comportements à animer** :
  - Attente (bascule, discussion, téléphone).
  - Chargement passager (passager monte, conducteur ajuste rétroviseur).
  - Course : conduite urbaine (virages, dépassements, stops).
  - Négociation : geste de la main, discussion au bord de route.
  - Ravitaillement : station-service, jerrican d'essence.

## Ambiance

- **Flux** : motos partout — circulation, dépassements, files aux heures de pointe (CDC §11.2).
- **Son** : moteur 2 temps/4 temps, klaxon (« Bi-bi »), vent, appels entre motos.
- **Rôle social** : le zémidjan est le transport de masse — PNJ en attente aux arrêts, clients qui hèlent, courses négociées au comptant (FCFA virtuel, CDC §7.1).
- **Posture pro** : en service (app disponible), le conducteur affiche une attitude professionnelle — tenue, gilet, casque.

## Palette de couleurs

| Élément | Hex |
|---|---|
| Motos (base) | `#C62B2B`, `#1F6FB2`, `#F2C230`, `#2F6B3A`, `#333333`, `#EDE6D6` |
| Chrome / métal | `#B8B8B8`, `#8A8F96` |
| Pneus | `#2B2B2B` |
| Casque conducteur pro | `#F2C230` (jaune), `#1F6FB2` (bleu), `#C62B2B` (rouge) |
| Gilet réfléchissant | `#F28C28` |
| Pagne passager | motifs wax — voir `fiches-assigame.md` palette |

## Assets nécessaires

### Depuis les sources libres

- **Quaternius / Kenney** : véhicules 2 roues basiques existent dans certains packs, mais **aucun ne reproduit la silhouette zémidjan togolaise** — base possible pour le châssis, custom pour la carrosserie.
- **Mixamo** : animations conducteur (conduite, attente, monter) — les poses moto sont limitées ; prévoir IK/poses custom ou bibliothèques tierces vérifiées.
- **Poly Haven** : textures — métal oxydé, chrome, caoutchouc, peinture écaillée.

### À modéliser sur mesure (recommandé)

- **Modèle moto-zémidjan** : châssis low-poly + variantes (couleur, état, options) — **custom obligatoire** pour la fidélité (CDC §4.1, §4.3).
- **Accessoires** : top-case, sacoches, repose-pieds, antenne, stickers.
- **Équipement conducteur** : casques (2–3 formes), gilets, pagnes.
- **PNJ conducteur** : rig + poses de conduite spécifiques (pas de pack Mixamo « moto » fiable — à créer).

## Références photographiques (fichiers locaux)

| Sujet | Fichier | Auteur | Licence |
|---|---|---|---|
| Zémidjan à Lomé | `Zemidjan à Lomé_ Togo.jpg` | Rtemanou | CC BY 4.0 |
| Stationnement / flux au marché (contexte) | `Parking Marché Lomé.jpg` | Minette Lontsie | CC BY-SA 4.0 |
| Scène de rue / circulation (contexte) | `Lomé Grand Market in full swing.jpg` | Francisco Anzola | CC BY 2.0 |

| Référence externe (non archivée) | Source | Auteur | Licence |
|---|---|---|---|
| Étude mobilité urbaine — station de moto-taxis | Banque mondiale / SSATP, p. 54 | — | À vérifier |

> **Action** : récupérer le document Banque mondiale/SSATP (étude mobilité urbaine Lomé) pour les données de stationnement et flux — non archivé localement.

## À observer sur le terrain

- **Variabilité réelle des motos** : photographier 20–30 motos au même endroit pour la distribution des couleurs/états/options.
- **Posture de conduite** : photos/vidéos en action — position exacte (dos droit ? penché ?), prise des genoux, geste des mains.
- **Accessoires réels** : quels top-cases/sacoches dominent, comment sont fixés, état d'usure.
- **Stationnement** : alignement réel, distance au bord de route, zones de stationnement formelles vs informelles, files d'attente aux arrêts.
- **Comportements** : négociation du tarif (gestes, langues — éwé probable, CDC §10.3), chargement (passager assis derrière, colis sur le top-case), attente (groupes, positionnement).
- **Ambiance sonore** : enregistrement — intensité des klaxons, moteur dominant, annonces desconducteurs (« Woez » — valider l'usage éwé avant implémentation, CDC §10.3).
- **Points de station-service** : type de ravitaillement (pompe ? jerrican ?), entretien (mécaniciens de rue).
