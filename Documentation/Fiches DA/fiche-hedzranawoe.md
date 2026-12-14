# Fiche DA — Hédzranawoé

> Fiche de production graphique (CDC §4.3). Marché de quartier, commerces de proximité, rues et services (CDC §3.2). **Extension.**

## Position et coordonnées

- **Lieu** : quartier Hédzranawoé (Hédjranawoé / Xédranawoe), commune du Golfe 2, nord-ouest de Lomé.
- **Coordonnées marché** : environ **6°10′55″N, 1°14′26″E** — soit **6.1820° N, 1.2404° E** (bus stop « Marché Hédzranawoé », OpenStreetMap node 6031875738 ; listing marché ~6.1817 N, 1.2415 E).
- **Coordonnées quartier (centre)** : **6°11′43″N, 1°14′47″E** — soit **6.1953° N, 1.2464° E** (Wikipedia « Xédranawoe »).
- **Contexte** : quartier commercial né du dégonflement du Grand Marché vers le nord ; chef-lieu de la commune du Golfe 2 ; proche de l'aéroport, du centre togolais des expositions (Togo 2000), du stade de Kégué (~3 km au sud-est). Marché de friperie et de quartier, horaires ~6h–17h.
- **Usage Unity** : zone d'extension au nord de la carte ; étendre le rayon de jeu vers le nord-ouest avec continuité de modules de rues (CDC §3.5).

## À observer

- **Organisation d'un marché de quartier** : étals plus modestes qu'Assigamé, densité moindre, commerce de proximité (photos Manamarthe + Akouete ci-dessous).
- **Types de commerces** : boutiques de quartier, quincaillerie, restauration locale, services (banques, poste, pharmacie).
- **Matériaux** : murs en parpaings/béton, bardages, tôles, peintures délavées, auvents improvisés.
- **Rues adjacentes** : circulation locale, motos stationnées, enfants, vie de quartier.
- **Identité du marché** : marché de friperie (vêtements d'occasion en tas) + marché alimentaire local — différent du Grand Marché par sa specialisation.

## Typologies de bâtiments et objets à modéliser

- **Marché de quartier** :
  - Étals simples : tables + bâche ou parasol, étalage au sol sur bâche/plastique.
  - Spécialités : friperie (vêtements triés en tas/piles), friperie d'enfants, bazin/pagne, produits locaux.
  - Structure moins dense qu'Assigamé : étals en éventail depuis le centre vers les rues.
- **Commerces de proximité** :
  - Boutiques de quartier avec devanture, vitrines simples, auvents.
  - Quincaillerie (étalage de matériel au sol/derrière la boutique), restauration locale (table-plastique, abri), services (banque, poste, pharmacie — enseignes fictives).
- **Bâti résidentiel adjacent** :
  - Maisons en béton 1–2 étages, concessions murées, cours intérieures, portails métalliques, toits en tôle ou dalle.
  - Peintures délavées, bardages en tôle ondulée, citernes.
- **Équipements urbains** : poteaux, câbles aériens (plus domestiques), poubelles, stationnement motos en bord de rue.

## Ambiance

- **Densité** : modérée — marché actif mais rues respirables, alternance commerce/résidentiel.
- **Horaires** : pic le matin (6h–10h) et midi ; calme après 17h — différent du rythme du Grand Marché.
- **Couleurs** : plus terreux, délavé — toits de tôle rouille, peintures pastel fanées, pagnes colorés en touches.
- **Sons** : ambiance de quartier — marché local, radios (musique togolaise), motos, discussions de rue, appels à la prière (muezzin occasionnel).
- **Vie** : enfants jouant dans les rues, résidents aux portes, taxis-motos en attente.

## Palette de couleurs

| Élément | Hex |
|---|---|
| Murs béton / parpaing | `#D8C9B0`, `#C9B896` |
| Tôle rouillée | `#8A6A55`, `#7A5A48` |
| Peinture délavée | `#B8A88E`, `#9A8E7A` |
| Terre / cour | `#B5651D`, `#A0522D` |
| Pagne / friperie (accents) | `#D9268A`, `#3E8E5A`, `#F2C230`, `#1F6FB2` |
| Macadam | `#5C5F63` |
| Végétation | `#2F6B3A`, `#7FB069` |

## Assets nécessaires

### Depuis les sources libres

- **Quaternius** : Urban Pack / houses low-poly pour le résidentiel ; reuse des modules de rues communs.
- **Kenney** : City Kit Commercial (boutiques), Nature Kit (végétation), Furniture Kit (intérieur boutique si accessible).
- **Poly Haven** : textures — parpaing/béton apparent, tôle ondulée rouillée, terre.
- **Mixamo** : marche, attente, accroupi (tri friperie), conversation.

### À modéliser sur mesure

- **Étals de quartier** : variantes compactes (table+bâche, étal au sol) — sous-ensemble du kit marché d'Assigamé, réutiliser les meshes avec LOD réduit.
- **Friperie** : tas/piles de vêtements colorés (instancing de petits volumes), étals de vêtements.
- **Façades délavées** : textures/variantes de peinture fanée (atlas partagé).
- **Enseignes fictives de quartier** : peintures artisanales génériques (pas de marques).

## Références photographiques (fichiers locaux)

| Sujet | Fichier | Auteur | Licence |
|---|---|---|---|
| Marché de Hédzranawoé (vue) | `Marché de Hédzranawoe au Togo 03.jpg` | Akouete | CC BY-SA 4.0 |
| Marché Hédzranawoé — étals | `Marché hedjranawoe Lomé 01.jpg` | Manamarthe | CC BY-SA 4.0 |
| Marché Hédzranawoé — ambiance | `Marché hedjranawoe Lomé 03.jpg` | Manamarthe | CC BY-SA 4.0 |
| Marché Hédzranawoé — rue/commerces | `Marché hedjranawoe Lomé 07.jpg` | Manamarthe | CC BY-SA 4.0 |

| Référence externe | Source | Auteur | Licence |
|---|---|---|---|
| Rue de Lomé (rue adjacente) | Minette Lontsie (Wikimedia, non archivée) | Minette Lontsie | CC BY-SA 4.0 |

> **Action** : télécharger « Rue de Lomé » de Minette Lontsie depuis Wikimedia Commons et l'ajouter à `_INDEX.json` si utilisée pour les rues adjacentes. Photos locales = références de conception uniquement.

## À observer sur le terrain

- **Quelles spécialités par allée** : friperie vs alimentaire vs artisanat — cartographier les axes.
- **Flux piétons et densité réelle** : comparer à Assigamé (photos insuffisantes pour le ratio).
- **Commerces de proximité** : types exacts (quincaillerie, boutique de tissu, resto, pharmacie), horaires, signalétique réelle.
- **État des matériaux** : degré réel de délabrement des façades, toitures, fils apparents.
- **Ambiance sonore** : enregistrement — intensité vs Grand Marché, musiques de rue, appels.
- **Accès et repères** : avenue d'accès depuis le centre, points de repère (mosquée Saad Ibn Abi Waqas mentionnée dans les sources), parking.
- **Usages** : où les motos stationnent, points de chargement, zones de vie communautaire.
