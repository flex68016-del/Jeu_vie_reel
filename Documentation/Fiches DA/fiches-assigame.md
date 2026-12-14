# Fiche DA — Assigamé / Grand Marché

> Fiche de production graphique (CDC §4.3). Zone prioritaire du prototype : commerce, pagnes, restauration, flux piétons et livraisons (CDC §3.2). **Prototype visuel prioritaire.**

## Position et coordonnées

- **Lieu** : Grand marché de Lomé, quartier Adawlato / Assigamé, commune du Golfe 1.
- **Coordonnées** : **6°07′32″N, 1°13′32″E** — soit **6.1256° N, 1.2254° E** (Wikidata Q6669569 / Wikipedia). Point d'ancrage central du Grand Marché ; Assigamé = l'ensemble des rues et passages autour (approximativement 6.124–6.130 N, 1.222–1.228 E).
- **Usage Unity** : point d'origine de la zone prototype ; rayon de jeu dense ~150–250 m autour du marché (distances raccourcies, CDC §3.5).
- **Repères réels à proximité** : cathédrale du Sacré-Cœur (visible en arrière-plan sur plusieurs photos), avenue de la Libération, accès aux taxis.

## À observer

- **Marché** : étals, densité commerciale, tissus/pagne, vendeuses, circulation et façades (réf. Step may + photos locales ci-dessous).
- **Typologies de stands** : bâches, parasols, étals de tissus, marchandises empilées.
- **Rues** : trottoirs irréguliers, accotements en terre, caniveaux, poteaux, câbles aériens, panneaux, circulation de motos et taxis (CDC §3.3).
- **Bâti** : boutiques en façade, concessions, murs, portails, auvents, enseignes **fictives**.
- **Ambiance de rue** : flux piétons dense, négociations, livraison.

## Typologies de bâtiments et objets à modéliser

- **Marché couvert et étals extérieurs** :
  - Passages couverts par grandes bâches (toile colorée/rouille), piliers métalliques.
  - Étals bas : tables pliante + bâche, étals de tissus déployés au sol, cages/étagères métalliques.
  - Parasols et ombrelles de marché, bric-à-brac empilé (caisses, sacs, ballots de pagnes).
  - Marchandises signature : pagnes wax (atlas de motifs), tissus en rouleaux, friperie en tas, fruits/légumes en caisses (quincaillerie,Mode, restauration).
- **Rues et voirie** :
  - Chaussée macadam dégradée, accotements en terre, caniveaux à ciel ouvert, nids-de-poule.
  - Trottoirs en dalles irrégulières ou terre tassée, passages piétons non matérialisés.
  - Poteaux électriques et téléphoniques en bord de rue, **câbles aériens en faisceaux** (signature visuelle Lomé — voir photos).
  - Panneaux publicitaires fictifs, poteaux de signalisation, arrêts de taxis informels.
- **Bâti environnant** :
  - Boutiques en façade avec devanture ouverte, auvents en bâche ou tôles, enseignes peintes.
  - Immeubles bas 2–4 étages en béton, façades chaulées (blanc cassé) ou peintes (orange, ocre).
  - Concessions murées, portails métalliques, barres d'immeuble, citernes sur toit.
- **Véhicules et vie** : motos-zémidjans stationnées en files, taxis, camions de livraison, charrettes.

## Ambiance

- **Densité** : très forte — 3–5 couches de piétons dans les passages du marché, clients accroupis devant les étals, vendeuses debout derrière leurs marchandises.
- **Couleurs** : explosion de couleurs (pagne wax, bâches, enseignes) sur fond gris de béton et terre.
- **Lumière** : soleil tropical dur, ombres courtes ; passages couverts = lumière tamisée, contrastée. Ciel couvert fréquent, averses brutales.
- **Sons** : brouhaha continu (négociations, appels de vendeuses « achats ! »), klaxons de motos, Radios portatives, coupures de courant occasionnelles (CDC §11.2).
- **Flux** : entrées de piétons par les rues latérales, livraisons matinales, taxis en attente aux abords.

## Palette de couleurs

| Élément | Hex |
|---|---|
| Terre / accotement | `#B5651D`, `#8B5A2B` |
| Macadam | `#5C5F63` |
| Tôle rouillée / zinc | `#8A8F96`, `#7A6A5A` |
| Blanc chaulé | `#EDE6D6` |
| Bâches marché | `#C77B3F`, `#C62B2B`, `#F2C230`, `#3E8E5A` |
| Pagne wax (motifs) | `#D9268A`, `#E8641C`, `#1F6FB2`, `#F2C230` |
| Feuillage bord de rue | `#2F6B3A`, `#7FB069` |
| Ciel / distance | `#9FD3E8` |

## Assets nécessaires

### Depuis les sources libres (à vérifier licence par asset)

- **Kenney** : City Kit (Commercial) pour boutiques/façades ; Nature Kit pour végétation ; Car Kit pour taxis/voitures ; Mini Characters / Furniture Kit pour PNJ et mobilier.
- **Quaternius** : Ultimate Modular City / Urban Pack pour volumes de rues ; Stylized Nature pour arbres.
- **Poly Haven** : textures CC0 — macadam dégradé, terre, béton (normal/roughness maps).
- **Mixamo** : animations humanoïdes — marche, course, accroupi/vendeuse, attente, transaction (retargetage vers rig PNJ).

### À modéliser sur mesure

- **Obligatoire custom** : étals de marché et typologies de stands (bâche+table, étal de tissus au sol, cages métalliques), pagnes wax (atlas de motifs), faisceaux de câbles aériens en spline, enseignes fictives peintes, marchandises empilées spécifiques (ballots, caisses, sacs).
- **Possiblement custom** : silhouette du Grand Marché (toiture en bâches, structure légère) — l'échelle réelle est trop grande pour être reproduite, viser un volume évocateur (CDC §3.3).
- **Motos-zémidjans** : voir `fiche-zemidjan.md` (modèle custom recommandé, aucune base libre fidèle).

## Références photographiques (fichiers locaux)

Photos archivées dans `Documentation/References/Photos/` — licences depuis `_INDEX.json` :

| Sujet | Fichier | Auteur | Licence |
|---|---|---|---|
| Grand marché (vue d'ensemble) | `Grand marché de Lomé.jpg` | twohundred 2010 | CC BY-SA 2.0 |
| Grand Marché, cathédrale en fond | `Photograph of Lomé Grand Market.jpg` | Tonio94 | CC BY-SA 1.0 |
| Grand Marché en pleine activité | `Lomé Grand Market in full swing.jpg` | Francisco Anzola | CC BY 2.0 |
| Parking / abords du marché | `Parking Marché Lomé.jpg` | Minette Lontsie | CC BY-SA 4.0 |
| Tissu urbain de Lomé (contexte) | `Ville de Lomé.jpg` | Essowoe | CC BY-SA 4.0 |

| Référence externe (CDC Annexe A, non archivée) | Source | Auteur | Licence |
|---|---|---|---|
| Commerce au grand marché de Lomé | Step may | Step may | CC BY-SA 4.0 |
| Grand Marché de Lomé (dossier) | Quefairealome, p. 32 | — | À vérifier |
| Grand Marché de Lomé | Ministère du Tourisme, 13/11/2025 | — | À vérifier |

> Les photos locales sont des **références de conception** uniquement, pas des assets 3D (CDC Annexe A). Crédits à conserver dans `CREDITS.md`/`LICENSES.md` si les images sont redistribuées.

## À observer sur le terrain (ni photo ni satellite ne donnent)

- **Flux piétons réels** : sens de circulation dans les passages, points de goulot, densité par heure (6h–18h, pic midi).
- **Hiérarchie des étals** : quels produits par zone, quels étals reçoivent le plus de monde (photographier les axes forts).
- **Câbles aériens** : tracé réel des faisceaux (photo impossible en lumière rasante — mesurer positions approximatives).
- **Ambiance sonore** : enregistrement sur place — intensité du brouhaha, types d'appels, klaxons, musiques (radio, musique en boucle), annonces.
- **Usages non visibles** : où se stationnent les taxis, zones de chargement des camions, points d'eau/toilettes, caches des vendeuses.
- **Heures creuses** : état du marché tôt le matin (livraisons) et en fin de journée (nettoyage, fermeture progressive).
- **Jour de grand marché** : différencier la configuration des jours ordinaires (périphérie du marché vs cœur).
