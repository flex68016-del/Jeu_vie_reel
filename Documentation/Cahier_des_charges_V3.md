# LOMÉ LIFE

## CAHIER DES CHARGES FONCTIONNEL ET TECHNIQUE COMPLET

Simulation de vie urbaine 3D · Monde persistant · Multijoueur · PC & Android

*Une ville. Des métiers. Des vies qui dépendent les unes des autres.*

**Version 3.0 — Document consolidé et enrichi**

Porteur du projet : ALY — Lomé, Togo

Date de référence : 14 décembre 2026

> Document de référence pour la conception, le développement, la production artistique, les tests et la préparation de la première version publique.

---

## SYNTHÈSE EXÉCUTIVE

Lomé Life est un jeu vidéo 3D multijoueur de simulation de vie urbaine inspiré de Lomé. Sa promesse
centrale est simple : les joueurs ne se contentent pas d'habiter une ville décorative ; ils font fonctionner
une partie de son économie et de ses services.

« Ici, ton métier sert à quelqu'un. »

Lorsqu'un directeur cherche un transport, il peut commander un zémidjan conduit par un autre joueur.
Lorsqu'une moto tombe en panne, son propriétaire peut solliciter un mécanicien. Une entreprise peut
recruter, un développeur livrer une prestation et un commerçant fournir les biens nécessaires à la vie
quotidienne.

Les PNJ sont conservés pour donner de la vie à la ville, guider les nouveaux joueurs et assurer un service
de secours lorsque l'offre humaine est insuffisante. Ils ne doivent pas se substituer à un joueur disponible
et qualifié lorsqu'une interaction est présentée comme une prestation entre personnes.

Décisions de conception retenues

Dimension             Décision

Monde                 Persistant : progression, biens, contrats et économie conservés côté serveur.

Univers               Un monde logique partagé ; infrastructure distribuée possible pour absorber la charge.

Caméra                Première et troisième personne, avec bascule contrôlée.

Métiers               Multi-métiers dans la vision cible ; prototype limité à deux rôles puis extension progressive.

Économie              Hybride : échanges entre joueurs et interventions système encadrées.

Plateformes           PC et Android, cross-platform et progression commune.

Population            Priorité aux joueurs humains ; PNJ d'ambiance et de secours uniquement.

Direction artistique  3D low-poly stylisée, références photographiques réelles de Lomé.

 Arbitrage important

  Le choix « métiers multi » est interprété comme la possibilité, à terme, de cumuler plusieurs professions
  sur un même personnage. Pour garder un gameplay lisible, un joueur n'exerce qu'un métier actif à la fois
  pendant une session de travail. Il peut changer de métier dans un lieu ou via une procédure prévue, avec
  conservation d'une réputation distincte par métier.

 Ce que le projet doit prouver en premier

 Deux joueurs peuvent se connecter depuis deux appareils et se voir en temps réel.
 Un client publie une demande de course, un conducteur humain l'accepte, négocie et réalise le trajet.
 Le paiement est autorisé et exécuté par le serveur, jamais par le client Unity.
 Les états du personnage et les transactions survivent à la déconnexion.
 Une petite zone de Lomé est suffisamment reconnaissable pour les testeurs togolais.

## 1. PRÉSENTATION, CONTEXTE ET

 POSITIONNEMENT

 1.1 Vision

  Créer une ville virtuelle inspirée de Lomé dans laquelle chaque joueur peut construire sa vie sociale et
  professionnelle, développer ses compétences, gagner de l'argent virtuel, rendre des services et participer à
  une communauté persistante.

 1.2 Différenciation

  Le projet se distingue par l'interdépendance des métiers et la place accordée aux prestations réalisées par
  de vrais joueurs. La comparaison avec GTB, Cazafonia, Babi City et Moto Wewa constitue un contexte de
  marché fourni dans les documents de travail ; toute affirmation comparative publique devra être précédée
  d'une étude vérifiable de ces jeux.

 1.3 Philosophie

 Chaque besoin peut devenir une opportunité de travail pour un autre joueur.
 La réputation se construit par la qualité, la ponctualité et la fiabilité.
 La ville ne se bloque pas lorsqu'un métier manque de joueurs : des solutions de secours limitées

     existent.
 Lomé doit être reconnaissable dans ses lieux, ses sons, ses usages, son architecture et ses détails.
 Des sessions courtes de 10 à 20 minutes doivent permettre une progression utile.

 1.4 Objectifs

 Valider le plaisir des interactions économiques et professionnelles entre joueurs.
 Livrer un prototype jouable avant de viser une ville complète.
 Faire reconnaître l'ambiance de Lomé par des testeurs locaux.
 Assurer une expérience acceptable sur Android modeste et réseau mobile instable.
 Construire une base technique pouvant évoluer vers un monde persistant plus peuplé.

## 2. EXPÉRIENCE JOUEUR ET BOUCLE DE JEU

### 2.1 Parcours d'arrivée

Étape       Comportement attendu

Compte      Inscription, authentification, acceptation des règles et choix du pseudonyme.

Personnage  Apparence, vêtements de départ et identité virtuelle.

Tutoriel    Mission guidée de moins de cinq minutes, avec un PNJ si nécessaire.

Métier      Choix du rôle initial et présentation des actions principales.

Ville       Arrivée dans une zone sûre, carte et téléphone virtuel accessibles.

Social      Invitation d'amis par code, blocage et signalement disponibles.

 2.2 Boucle principale

 Le joueur consulte son argent, ses besoins et les demandes autour de lui.

 Il passe en service dans son métier ou publie une demande de prestation.
 Une mise en relation se produit : proposition, acceptation ou contre-offre.
 Le service est exécuté, validé, payé et évalué.
 Le joueur dépense son revenu : repas, carburant, entretien, loyer ou équipement.
 Il améliore ses compétences, sa réputation et ses possibilités professionnelles.

 2.3 Exemple d'une journée

  07 h 00 : Afi ouvre son étal près d'Assigamé. Koffi, conducteur de zémidjan, fait le plein puis achète son
  petit-déjeuner. 08 h 30 : Mawuli, directeur d'une petite entreprise, publie une demande de transport vers
  l'Hôtel 2 Février. Koffi reçoit la demande, propose un tarif et vient chercher le client. 09 h 00 : Mawuli arrive
  à son rendez-vous et publie une mission informatique. Esi, développeuse, l'accepte. Après-midi : la moto de
  Koffi tombe en panne ; un mécanicien joueur intervient. Les besoins des uns deviennent le travail des
  autres.

 2.4 Caméras et commandes

  Le joueur peut basculer entre une vue à la première personne et une vue à la troisième personne. La
  caméra doit être compatible avec les animations, les interactions, les véhicules, les collisions et la visibilité
  réseau. Sur PC : clavier/souris et contrôles configurables. Sur Android : joystick virtuel, boutons
  contextuels, caméra tactile et interface adaptée.

## 3. MONDE, GÉOGRAPHIE ET ENVIRONNEMENT

### 3.1 Monde persistant et univers partagé

Le monde est unique du point de vue des joueurs : mêmes identités, économie, entreprises, contrats et
progression. Cela ne signifie pas qu'un seul ordinateur héberge la ville. L'infrastructure peut répartir les
zones, services et instances de simulation tout en maintenant une économie et un univers logiques
communs.

### 3.2 Découpage progressif

Zone                          Fonction de jeu                                            Priorité
                                                                                         Prototype visuel
Assigamé / Grand Marché Commerce, pagnes, restauration, flux piétons et livraisons.      prioritaire
                                                                                         Prototype
Centre administratif / Hôtel  Rendez-vous d'affaires, hackathon, bureaux et événements.
2 Février                                                                                Extension proche
                                                                                         Extension
Hédzranawoé                   Marché, commerces de proximité, rues et services.          Extension
                                                                                         Long terme
Kégué                         Résidentiel, sport, commerces et équipements collectifs.

Zone côtière                  Plage, promenade, restauration et événements.

Zone industrielle             Ateliers, entrepôts, production et logistique.

 3.3 Règles de représentation locale

 Ne pas concevoir une ville africaine générique : utiliser des références photographiques et des
     observations de terrain à Lomé.

 Reproduire des volumes urbains crédibles : immeubles bas et moyens, maisons en béton, boutiques en
     façade, concessions, murs, portails, auvents et enseignes.

 Intégrer les réalités de rue : trottoirs irréguliers, accotements en terre, caniveaux, poteaux, câbles
     aériens, panneaux, circulation de motos et taxis.

 Représenter les marchés par leurs étals, tissus, bâches, parasols, marchandises, vendeuses, clients et
     densité piétonne.

 Créer des enseignes fictives pour éviter l'usage non autorisé de marques et d'identités commerciales
     réelles.

 Les lieux emblématiques doivent être reconnaissables sans reproduire chaque détail à l'échelle réelle.

### 3.4 Niveaux d'interactivité des bâtiments

Niveau              Définition                                           Exemples

Décor               Visible mais non accessible.                         Façades secondaires, bâtiments d'arrière-plan.

Interactif          Entrée ou interface déclenchant une activité.        Boutique, banque, garage, arrêt de taxi.

Exploitable         Intérieur accessible et interactions synchronisées.  Maison, bureau, restaurant, atelier.

### 3.5 Carte compacte et distances

La première zone doit être compacte. Les distances peuvent être raccourcies pour préserver le rythme du
jeu, mais les relations spatiales, les repères visuels et les ambiances doivent rester crédibles. Le but est
une évocation jouable de Lomé, pas une copie cartographique exhaustive.

## 4. ENVIRONNEMENT GRAPHIQUE ET

DIRECTION ARTISTIQUE

### 4.1 Style

3D low-poly stylisée, lisible et chaleureuse, avec une palette tropicale naturelle. Le style doit conserver des
détails identitaires : matériaux de façades, tissus, motos, mobilier urbain, végétation, signalétique et objets
du quotidien. Le niveau de détail est modulé selon la distance et la plateforme.

### 4.2 Bibliothèque de références photographiques

Les références ci-dessous sont des photographies documentaires de Lomé ou de lieux précis de la ville.
Elles sont destinées à guider la recherche artistique, la modélisation et la composition des scènes. Les liens
ouvrent les pages sources où figurent les auteurs et licences.

Référence           À observer                                           Source
Sujet de référence
Grand Marché /      Utilisation dans le jeu                              Source photographique
Assigamé
Hôtel 2 Février     Étals, densité commerciale, tissus, vendeuses,       Vendeuse au marché d'Assigamé -- Step
Zémidjans           circulation et façades.                              may, CC BY-SA 4.0
                                                                         Dossier photographique du Grand Marché
Hédzranawoé         Silhouette de la tour, volumes, socle,
Rue de Lomé         environnement du centre administratif.               Hôtel 2 Février -- Hermannkass, CC BY-SA
                                                                         4.0
                    Motos, posture, circulation, relation
                    passager-conducteur et scène de rue.                 Zémidjans à Lomé -- Rtemanou, CC BY 4.0
                                                                         Étude mobilité urbaine -- station de
                    Organisation d'un marché de quartier, étals et       moto-taxis
                    environnement bâti.
                                                                         Marché de Hédzranawoé -- Manamarthe, CC
                    Chaussée, façades, circulation, échelle et mobilier  BY-SA 4.0
                    urbain.
                                                                         Rue de Lomé -- Minette Lontsie, CC BY-SA
                                                                         4.0
                                                                         Autres rues de Lomé

 Note d'intégration : les pages sources sont référencées dans ce document, mais
 les fichiers photographiques ne sont pas incorporés en pixels dans cette édition
 PDF. Les images doivent être téléchargées depuis leurs pages originales et
 fournies ou rendues accessibles au moment de la mise en page finale. Les licences
 et crédits sont à revérifier avant toute redistribution.

 4.3 Fiches de production graphique à créer

 Fiche Assigamé : plan de rue, typologies de stands, tissus, bâches, palettes, circulation et densité.
 Fiche Hôtel 2 Février : silhouette, façade, entrée, parvis, espaces de rendez-vous et intérieur

     événementiel.
 Fiche Hédzranawoé : marché, rues adjacentes, types de commerces et matériaux.
 Fiche Kégué : quartier résidentiel, équipements sportifs, rues et repères à documenter sur le terrain.
 Fiche zémidjan : types de motos, accessoires, vêtements, posture de conduite, stationnement et

     comportements.
 Fiche audio : ambiances de marché, circulation, klaxons, vendeurs, pluie, plage et intérieurs.

 4.4 Personnages et costumes

  Les personnages doivent refléter la diversité des habitants de Lomé sans caricature. Prévoir vêtements
  quotidiens, tenues professionnelles, pagnes, uniformes, casques, sacs, accessoires et variantes de
  silhouettes. Les animations de marche, course, conduite, attente, négociation, paiement et travail doivent
  être cohérentes.

 4.5 Lumière, météo et ambiance

  Cycle jour/nuit, soleil tropical, ciel couvert, pluie et orages. Les conditions météo peuvent modifier la
  visibilité, l'ambiance sonore, l'état de certaines routes et la demande de transport. Les effets météo
  doivent être simplifiés sur Android.

 4.6 Ressources et licences

  Sources envisagées : Kenney, Quaternius, Poly Haven, Mixamo, Unity Asset Store et Fab. Vérifier la licence
  de chaque ressource, notamment les conditions propres aux packs commerciaux et aux scans Quixel. Tenir
  à jour CREDITS.md et LICENSES.md. Aucun élément protégé de GTA ou d'un autre jeu ne doit être repris.

## 5. MÉTIERS, CARRIÈRES ET

INTERDÉPENDANCE

### 5.1 Règle de conception

Un métier n'est ajouté que s'il dispose d'au moins un client et d'un fournisseur dans l'écosystème existant.
Cette règle évite de multiplier les professions isolées qui ne créent aucune interaction.

### 5.2 Métiers du prototype

Métier / rôle       Tâches                                                 Dépenses et progression

Zémidjan            Se mettre en service, recevoir une course,             Carburant, repas, entretien, réparations
                    accepter/refuser, négocier, rejoindre le client,       ; réputation, moto améliorée et clientèle
                    conduire, livrer un colis, terminer la course.         fidèle.

Directeur / client  Publier une demande, choisir un service, négocier, se  Transport, repas, prestataires ; contrats
professionnel       rendre à un rendez-vous, publier des missions,         plus importants, réputation d'employeur
                    valider une livraison.                                 et développement d'entreprise.

### 5.3 Métiers suivants

Ordre Métier                           Mini-jeu ou activité                                 Clients possibles

3         Développeur                  Trouver un bug, corriger, tester et livrer avant     Directeur, commerçant,
                                       l'échéance.                                          entreprise.

4         Commerçant /                 Stock, prix, préparation, service et livraison.      Tous les joueurs.

          restaurateur

5         Mécanicien                   Diagnostic, pièces, réparation et essai.             Zémidjan, taxi, livreur.

6         Électricien / technicien     Diagnostic, intervention, remise en service.         Entreprise, commerce, domicile.

          réseau

7         Couturier                    Prise de commande, mesures, fabrication et délai. Tous les joueurs.

### 5.4 Multi-métiers et disponibilité

La vision cible autorise plusieurs métiers par personnage. Pour éviter qu'un joueur accepte simultanément
des missions incompatibles, un seul métier est actif à la fois. Chaque métier possède sa progression, ses
compétences, sa réputation et son équipement. Le changement de métier peut nécessiter un lieu prévu,
une durée de transition ou une validation.

### 5.5 Compétences

Les niveaux (débutant, intermédiaire, confirmé, expert, entrepreneur) sont des niveaux ludiques. Ils ne
constituent pas des certifications professionnelles réelles. Ils débloquent des missions plus complexes, des
équipements et des tarifs potentiellement supérieurs.

## 6. SYSTÈME UNIVERSEL DE DEMANDES ENTRE

JOUEURS

### 6.1 Fonctionnement

Le système de demandes est le coeur du jeu. Il doit être commun au transport, à la réparation, au
développement, à la restauration, à la livraison et aux autres prestations.

État                    Description
PUBLIÉE                 Le client décrit le service, le lieu, le délai et le prix proposé.

DIFFUSÉE                Les joueurs en service et éligibles sont alertés selon la proximité et les compétences.

NÉGOCIÉE                Le prestataire accepte ou propose une contre-offre.

RÉSERVÉE                Le client confirme ; le montant peut être bloqué virtuellement.

EN COURS                Le service commence ; progression et délai sont suivis.

TERMINÉE                Le prestataire déclare la prestation achevée et le client confirme ou conteste.

PAYÉE                   Le serveur exécute le règlement selon les règles du contrat.

NOTÉE                   Les parties peuvent s'évaluer.

ANNULÉE / LITIGE        État de sortie encadré, avec remboursement ou arbitrage.

 6.2 Règles de secours PNJ

 Si aucune réponse humaine n'arrive après un délai paramétrable (ex. 30 secondes), le client peut choisir
     une solution PNJ.

 Le service PNJ est clairement identifié comme automatisé, moins flexible et potentiellement plus cher ou
     plus lent.

 Un PNJ ne doit jamais détourner une demande d'un joueur humain disponible, qualifié et ayant accepté
     les conditions.

 Les missions de secours doivent être limitées afin de ne pas créer une économie artificielle dominante.

 6.3 Déconnexion et litiges

  En cas de déconnexion, la demande entre dans un état d'attente limité. Le serveur conserve l'état de la
  prestation. Selon le stade d'avancement, il peut permettre une reconnexion, une reprise, une annulation,
  un remboursement ou un paiement partiel. Les règles doivent être annoncées avant la confirmation du
  contrat.

 6.4 Paiement

  Pour les prestations à montant fixe ou négocié, le système peut réserver le montant dans un portefeuille
  virtuel avant le début du service. Le paiement final est déclenché côté serveur après validation de
  l'exécution. Les transactions sont idempotentes afin d'éviter les doubles paiements.

## 7. ÉCONOMIE, ARGENT ET VIE QUOTIDIENNE

### 7.1 Monnaie

La monnaie du jeu est un FCFA virtuel sans valeur réelle. Au prototype, elle ne s'achète pas avec de
l'argent réel et ne peut pas être retirée. Cette séparation réduit les risques de fraude et facilite
l'équilibrage.

### 7.2 Économie hybride                                    Sorties d'argent
                                                        Carburant et entretien
  Entrées d'argent                                      Repas et boissons
  Prestations entre joueurs                             Réparations et pièces
  Contrats système limités                              Loyer et charges
  Récompenses de hackathon                              Équipement et frais de service
  Capital de départ encadré
  Récompenses de progression

 7.3 Règles d'équilibrage

 Les prix et récompenses doivent être configurables dans des données, sans recompilation.
 Des plafonds et détections limitent les transferts répétitifs anormaux entre les mêmes comptes.
 Les sources d'argent et les dépenses doivent être suivies pour mesurer l'inflation.
 Le système ne doit pas récompenser excessivement les missions automatiques au détriment des

     services entre joueurs.
 Les besoins du personnage diminuent lentement et ne doivent pas punir un joueur absent.

 7.4 Portefeuille et registre

  Le solde est calculé et validé côté serveur. Chaque opération conserve un identifiant, l'émetteur, le
  bénéficiaire, le montant, la date, le motif, le statut et la référence du contrat. Les écritures financières
  doivent être atomiques, auditées et protégées contre les doublons.

 7.5 Banque

  Une banque virtuelle pourra être ajoutée ultérieurement : compte courant, épargne, virements, frais, prêts
  ludiques et comptes professionnels. Les prêts ne sont pas prioritaires pour le prototype.

## 8. ENTREPRISES, EMPLOI, COMMERCE ET

 IMMOBILIER

 8.1 Entreprises

  Les joueurs pourront créer des entreprises selon des conditions de capital et de progression. Une
  entreprise possède un nom commercial fictif, un secteur, une adresse, un propriétaire, un compte, des
  employés, des contrats et un historique.

 8.2 Recrutement

 Publication d'une offre et description du poste.
 Candidature d'un joueur et sélection par l'employeur.
 Proposition et acceptation d'un contrat de travail virtuel.
 Suivi des tâches, horaires ludiques et objectifs.
 Paiement du salaire par le compte de l'entreprise.

 8.3 Commerce

  Les commerces peuvent publier des produits, gérer leurs stocks et prix, recevoir des commandes, accepter
  des paiements et organiser des livraisons. Les produits peuvent être fictifs ou inspirés de produits locaux,
  sans utiliser de marques réelles sans autorisation.

 8.4 Immobilier

  À terme, les joueurs pourront louer ou acheter des logements, personnaliser leur intérieur, stocker des
  objets, inviter d'autres joueurs et exploiter des locaux commerciaux. L'immobilier avancé n'est pas requis
  pour valider le premier prototype.

 8.5 Véhicules et équipements

  Les biens sont associés à des activités : moto pour zémidjan, ordinateur pour développeur, outils pour
  mécanicien, matériel de sonorisation pour technicien. L'entretien crée des demandes entre métiers.

## 9. TRANSPORT ET ZÉMIDJAN

### 9.1 Parcours d'une course

Étape          Action

1              Le client choisit son point de départ, sa destination et le type de service.

2              Le serveur diffuse la demande aux conducteurs disponibles.

3              Un conducteur accepte ou propose un tarif différent.

4              Le client confirme et le montant est réservé si nécessaire.

5              Le conducteur rejoint le client ; les deux confirment la prise en charge.

6              Le trajet est effectué ; la destination et l'arrivée sont confirmées.

7              Le paiement est exécuté et les évaluations sont proposées.

### 9.2 Réalisme ludique

Les trajets doivent intégrer des itinéraires alternatifs, des zones encombrées, la pluie, des points de
rendez-vous et des temps de parcours. La négociation du prix est un élément de gameplay inspiré des
usages locaux, mais elle doit rester simple et compréhensible.

### 9.3 Réputation du conducteur

Les critères peuvent inclure ponctualité, respect du trajet, conduite prudente, annulations et retours
clients. Les pénalités doivent être proportionnées et tenir compte des problèmes réseau.

### 9.4 Sécurité de jeu

Le prototype doit privilégier les déplacements et la qualité du service. Les armes, la violence, le vol entre
joueurs et les systèmes criminels sont hors périmètre initial.

## 10. COMMUNICATION, SOCIAL ET

MODÉRATION

### 10.1 Téléphone virtuel

Application            Fonction

Lomé Connect           Profil et fil social simplifié.

TogoRide               Demandes et suivi de transport.

JobLomé                Offres, candidatures et missions.

Lomé Market            Produits, commandes et boutiques.

Lomé Bank              Solde, transactions et services bancaires.

Lomé Maps              Carte et navigation.

Lomé Services          Prestations et demandes de services.

Lomé Events            Hackathons et événements.

Messages               Notifications et messages privés.

 10.2 Communication du prototype

  Au prototype, privilégier des phrases prédéfinies et des émoticônes, sans chat libre ni vocal. Cela réduit le
  coût de modération, le risque de harcèlement et la complexité technique. Le chat libre et la voix pourront
  être étudiés après la bêta.

 10.3 Langues

  Langue principale : français. Des expressions en éwé peuvent être intégrées après validation par un
  locuteur compétent. Exemples proposés dans la documentation : « Woez » pour accueillir et « Akpe » pour
  remercier ; orthographe, accents et contexte d'usage à valider localement.

 10.4 Modération

 Blocage et signalement accessibles en deux gestes.
 Filtrage des pseudonymes et contenus lorsque le chat libre sera activé.
 Outils d'administration pour examiner les signalements et sanctionner.
 Journal des décisions de modération et procédure de contestation.
 Collecte minimale des données personnelles et suppression de compte prévue.

## 11. TEMPS, MÉTÉO ET ÉVÉNEMENTS

 11.1 Horloge

  Une horloge commune s'applique à tous les joueurs d'une même zone de simulation. Proposition de départ
  issue du document Claude : une journée virtuelle dure 48 minutes réelles. Cette valeur est un paramètre à
  tester, non une décision définitive.

 11.2 Événements dynamiques

 Heures de pointe : demande accrue de transport.
 Jour de grand marché : activité commerciale renforcée.
 Pluie : circulation ralentie et ambiance sonore modifiée.
 Coupure de courant : missions temporaires pour les électriciens.
 Événements collectifs : hackathons, concerts, foires et compétitions.

 11.3 Hackathon

  Le hackathon se déroule à l'Hôtel 2 Février. Une équipe cible de trois joueurs dispose de jauges code,
  design et énergie. Les rôles sont répartis, chacun réalise un mini-jeu court, et des imprévus surviennent :
  bug de dernière minute, coupure de courant ou fatigue. L'équipe peut commander un repas et un transport
  de matériel à d'autres joueurs. Un PNJ peut compléter une équipe incomplète uniquement pour permettre
  le déroulement de l'événement.

## 12. ARCHITECTURE TECHNIQUE

 12.1 Principes

  Architecture modulaire, serveur autoritaire et séparation entre client de jeu, simulation réseau, backend
  métier et stockage persistant. Les décisions finales de technologie réseau doivent être prises après un
  essai comparatif mesuré, et non sur la seule base d'une préférence.

### 12.2 Technologies candidates

Couche            Technologies / choix

Moteur            Unity LTS, C#.

Réseau de jeu     Photon Fusion ou Unity Netcode for GameObjects ; essai comparatif obligatoire.

Serveur           Serveur dédié ou mode serveur autoritaire hébergé.

Backend           ASP.NET Core / C# pour les services métiers.

API               REST pour les opérations classiques ; canaux temps réel pour les événements adaptés.

Base de données   PostgreSQL pour les données persistantes.

Cache / présence  Redis selon les besoins.

Stockage          Stockage objet pour images, fichiers et contenus.

Versionnement     Git, GitHub et intégration continue.

Monitoring        Logs structurés, métriques, alertes et suivi de disponibilité.

### 12.3 Comparatif réseau à réaliser

Critère           Photon Fusion                                      Netcode for GameObjects
                                                                     Intégration native dans l'écosystème Unity.
Intégration       Évaluer les modes réseau et l'hébergement
                  disponibles.                                       Valider le déploiement et l'exploitation du
                                                                     serveur dédié.
Autorité serveur  Valider les coûts et le modèle de serveur dédié.
                                                                     Mesurer coût d'infrastructure, exploitation et
Coût              Mesurer coût par utilisateur, bande passante et    services associés.
                  hébergement.
Cross-platform                                                       Prototype PC/Android et tests de latence.
Évolutivité       Prototype PC/Android et tests de latence.
                                                                     Tester les limites de session et le besoin
                  Tester la répartition de charge et les limites de  d'architecture distribuée.
                  session.

 12.4 Architecture logique

  Clients Unity (PC/Android)  serveur de jeu autoritaire pour les positions, déplacements, véhicules et
  événements temps réel ; backend applicatif pour comptes, métiers, demandes, contrats, paiements et
  administration ; PostgreSQL pour la persistance, Redis pour cache et présence lorsque nécessaire.

 12.5 Monde logique unique

  Un univers unique peut être soutenu par plusieurs serveurs de zone, services et bases réparties. Le joueur
  ne doit pas choisir une région ou un shard permanent. La transition entre zones doit préserver l'identité, les
  contrats et les transactions. La capacité cible est fixée après tests de charge ; aucun nombre de milliers de
  joueurs ne doit être promis sans preuve.

 12.6 Serveur autoritaire

 Le client envoie une intention d'action, le serveur valide et décide.
 Les soldes, paiements, inventaires et contrats ne sont jamais modifiables directement par le client.
 Les déplacements sont contrôlés selon vitesse, collisions, limites et plausibilité.
 Les transactions sont idempotentes, atomiques et journalisées.
 Le serveur contrôle l'horloge commune et les récompenses.

### 12.7 Arborescence Unity recommandée

LomeLife/
 Assets/_Project/
  Art/Characters, Environments, Vehicles, UI
  Audio/Animations/Scenes/Prefabs/Materials
  Scripts/Core, Networking, Player, Camera, Jobs, Economy,
   Businesses, Transport, Commerce, Social, Inventory,
   World, Missions, UI, Security
  ScriptableObjects/Settings/Tests
 Backend/Api, Application, Domain, Infrastructure, Workers, Tests
 Documentation/Builds/README.md/CREDITS.md/LICENSES.md

### 12.8 Scripts et modules

Module                     Responsabilité

GameManager                Cycle de vie du client et état général.

NetworkManager             Connexion, reconnexion, sessions et synchronisation.

PlayerController /         Déplacement, actions, caméra première/troisième personne.
CameraController

CharacterManager           Apparence et identité du personnage.

TimeManager /              Horloge et météo partagées.
WeatherManager

JobManager / SkillManager  Métiers, compétences et changement de métier.

RequestManager             Demandes, négociation, réservation et états de prestation.

MoneyManager /             Affichage du solde et règles financières côté serveur.
EconomyManager

ReputationManager          Notes, pénalités et réputation par métier.

BusinessManager            Entreprises, employés, salaires et contrats.

TransportManager           Courses, conducteurs, itinéraires et livraisons.

HackathonManager           Équipes, jauges, mini-jeux et récompenses.

NPCController              Ambiance, tutoriel et secours limités.

Save/Sync services         Synchronisation avec le backend ; stockage local limité aux réglages et cache non
                           autoritaire.

### 12.9 ScriptableObjects

Données de configuration statiques : JobData, TaskData, EventData, ServiceData, PriceData, ItemData,
VehicleData et BusinessTypeData. Les données dynamiques des joueurs, soldes et transactions résident
côté serveur et dans la base de données.

### 12.10 Modèle de données minimal

Domaine      Entités principales

Identité     Users, Characters, Sessions, CharacterAppearance.

Progression  Jobs, CharacterJobs, Skills, Reputation.

Économie     Wallets, Transactions, LedgerEntries.

Travail      Requests, Contracts, ServiceOffers, WorkHistory.

Entreprise   Businesses, Employees, JobOffers, Payroll.

Transport    Vehicles, Rides, Routes, DriverAvailability.

Commerce     Products, Inventory, Orders, Storefronts.

Monde        Zones, Properties, Rentals, Events, WorldState.

Social       Friendships, Messages, Blocks, Reports, ModerationActions.

UUID recommandés pour les identifiants. Les opérations financières doivent conserver un registre
d'écritures, des clés d'idempotence et des références de contrat. Le solde affiché est une projection
contrôlée par le serveur.

### 12.11 API indicative

POST /api/auth/register
POST /api/auth/login
GET /api/characters/me
PATCH /api/characters/me
GET /api/jobs
POST /api/jobs/activate
GET /api/jobs/me
POST /api/requests
POST /api/requests/{id}/accept
POST /api/requests/{id}/counter-offer
POST /api/requests/{id}/complete
GET /api/wallet
GET /api/transactions
POST /api/payments
POST /api/businesses
POST /api/businesses/{id}/recruit
POST /api/transport/rides
POST /api/reports

## 13. PERSISTANCE, SÉCURITÉ ET VIE PRIVÉE

 13.1 Données persistantes

 Compte, personnage, apparence et progression.
 Métiers, compétences et réputation.
 Solde, transactions, inventaires et biens.
 Entreprises, employés, contrats et commandes.
 Véhicules, propriétés, locations et événements.
 Historique de modération et sécurité, avec durée de conservation définie.

 13.2 Déconnexion

  Lorsqu'un joueur quitte le monde, son état est enregistré et son personnage est retiré de la simulation
  active. Les contrats restent suivis côté serveur. À la reconnexion, l'état est restauré. Une activité ne
  continue hors ligne que si les règles du jeu le prévoient explicitement.

 13.3 Sécurité

 Authentification sécurisée et gestion des sessions.
 Limitation de fréquence des API et protections contre les requêtes abusives.
 Validation serveur des mouvements, paiements, inventaires et récompenses.
 Détection de duplication, transferts anormaux et exploitation de bugs.
 Sauvegardes automatiques, restauration testée et journaux d'audit.
 Accès administrateur par rôles et permissions minimales.

 13.4 Vie privée

  Collecter le minimum nécessaire : identifiant de connexion, pseudonyme et données de progression. Ne
  pas utiliser la position réelle du téléphone. Prévoir une procédure de suppression de compte et une
  politique de conservation. La conformité à la loi togolaise n° 2019-014 relative à la protection des données
  à caractère personnel doit être vérifiée avec un juriste compétent avant lancement.

## 14. PERFORMANCE, RÉSEAU ET

COMPATIBILITÉ

### 14.1 Objectifs indicatifs

Indicateur               Cible initiale à tester

Android modeste          30 FPS visés sur un appareil de référence avec 3 Go de RAM ; résultat à confirmer.

PC                       60 FPS cible sur configuration minimale définie.

Taille de l'application  Objectif indicatif inférieur à 200 Mo pour le prototype, selon contenus et compression.

Réseau mobile            Connexion stable sous latence variable et pertes ponctuelles.

Reconnexion              Reprise automatique après courte coupure, sans duplication de paiement.

Consommation de données  Mesurée dès le premier test et communiquée aux testeurs.

 14.2 Optimisations

 LOD, occlusion culling, instancing et batching.
 Chargement asynchrone des quartiers et Addressables.
 Textures compressées et budgets mémoire par appareil.
 Réduction du nombre d'objets synchronisés.
 Interest management : ne transmettre que les informations pertinentes à proximité.
 Fréquence de synchronisation adaptée à la priorité et à la distance.
 Qualité graphique réglable et effets météo simplifiés sur Android.

### 14.3 Population et capacité

Le prototype commence avec 8 à 16 joueurs par partie selon la proposition Claude, mais cette capacité doit
être validée sur les appareils, la bande passante et le serveur réellement utilisés. Une partie de test n'est
pas encore le monde public persistant. L'architecture cible doit permettre d'évoluer vers un univers logique
commun, sans promettre une capacité non mesurée.

## 15. PÉRIMÈTRE ET VERSIONS

Version               Fonctionnalités incluses                                            Validation
0.1 -- Essai réseau
                      Deux joueurs, PC/Android, connexion, personnage, déplacements       Deux appareils se voient et se
0.2 -- Première       synchronisés, serveur de test.                                      déplacent sur réseau mobile.
course
0.3 -- Quartier       Zémidjan, directeur/client, demande, négociation, course,           Deux joueurs terminent une
vivant                paiement, PNJ de secours.                                           course et le paiement est exact.

                      Assigamé compact, horloge, dépenses, réputation, ambiance           Les testeurs reconnaissent le
                      locale, tests 8 joueurs.                                            quartier et les interactions
                                                                                          restent stables.
0.4 -- Développeur    Troisième métier, demandes techniques, équipes de trois,
et hackathon          mini-jeux et récompenses.                                           Hackathon complet avec
                                                                                          interactions humaines.
0.5 -- Société        Commerces, entreprises, recrutement, contrats et inventaires.
                                                                                          Une entreprise recrute et
1.0 -- Bêta publique  Persistance, sécurité, administration, optimisation, PC/Android et  rémunère un joueur.
limitée               support.
                                                                                          Tests de charge, tests de
                                                                                          sécurité et retours
                                                                                          communautaires validés.

 15.1 Hors périmètre initial

 Ville complète et reproduction exhaustive de Lomé.
 Multijoueur massif sans limites de capacité validées.
 Chat vocal et chat libre au premier prototype.
 Tous les métiers dès la première livraison.
 Système politique complexe, guerre, armes et criminalité avancée.
 Conduite libre de tous les véhicules.
 Économie avec argent réel, retraits ou conversion en FCFA réel.

## 16. PLANNING ET JALONS

Le calendrier doit être recalé après constitution de l'équipe, validation du budget et choix de la solution
réseau. La proposition consolidée ci-dessous est une base de planification, pas une garantie de délai.

Phase                 Durée            Contenu                                                Jalon

0. Essai réseau       indicative

                                       Deux joueurs se voient et se déplacent sur Android et  Connexion stable en
                      1 mois           PC.                                                    données mobiles.

1. Première course 2 mois              Zémidjan, directeur, demande, négociation, paiement    Course complète entre

                                       et secours PNJ.                                        deux appareils.

2. Quartier vivant 2 mois              Décor local, horloge, dépenses, réputation et          Test à 8 joueurs.

                                       ambiance.

Phase                Durée             Contenu                                                             Jalon
                     indicative

3. Bêta fermée       1 mois            Corrections, optimisation, tests et retours.                        Critères de réussite

initiale                                                                                                   atteints.
                     2 mois            Troisième métier, équipes et événement.                             Hackathon complet.

4. Développeur et

hackathon            À estimer         Comptes, contrats, entreprises, sauvegarde et                       Données fiables après
                                       administration.                                                     reconnexion.

5. Entreprises et

persistance

### 16.1 Règle de validation

Chaque phase possède une démonstration jouable, une liste d'anomalies, un rapport de test, une décision
de validation et une liste des tâches restantes. Aucun nouveau grand module ne doit masquer un défaut
fondamental du réseau ou de l'économie.

## 17. ÉQUIPE ET RESPONSABILITÉS

Rôle                                   Responsabilités

Porteur du projet -- ALY               Vision, financement, contenu local, arbitrages et validation.

Game Designer                          Règles, missions, économie, progression et documentation gameplay.

Développeur Unity / gameplay Personnages, caméra, interface, métiers et interactions.

Développeur réseau                     Synchronisation, serveur dédié, reconnexion et tests de charge.

Développeur backend                    API, base de données, paiements virtuels, persistance et sécurité.

Graphiste 3D                           Environnements, personnages, véhicules, matériaux et adaptation locale.

UI/UX Designer                         HUD, téléphone virtuel, menus et ergonomie PC/Android.

Audio                                  Ambiances, bruitages et musique originale ou licenciée.

QA / testeurs                          Tests fonctionnels, appareils Android, réseau, ambiance et bugs.

Community Manager /                    Animation, support et règles communautaires.
modération

Dans une petite équipe, plusieurs rôles peuvent être regroupés. Les responsabilités réseau, backend,
sécurité et direction artistique doivent toutefois être explicitement attribuées.

## 18. BUDGET, HÉBERGEMENT ET MODÈLE

 ÉCONOMIQUE

 18.1 Postes budgétaires à chiffrer

 Développement Unity et backend.
 Serveurs de jeu, base de données, stockage, trafic et sauvegardes.
 Licences, assets payants et outils de production.
 Graphisme 3D, animations et audio.
 Téléphones Android de test et PC de référence.
 Comptes développeur des boutiques, support, modération et communication.
 Tests de sécurité et conformité juridique.

### 18.2 Modèle économique envisagé

Après validation du gameplay, pistes possibles : cosmétiques, vêtements, personnalisation des logements,
événements sponsorisés et partenariats locaux clairement identifiés. Aucun avantage payant ne doit
fausser l'équilibre économique ou donner une domination injustifiée.

### 18.3 Principe

Au prototype, aucun FCFA virtuel ne doit être achetable contre de l'argent réel ni
convertible en argent réel. La priorité est de démontrer une économie ludique
saine et des interactions humaines utiles.

## 19. CRITÈRES DE RÉUSSITE ET INDICATEURS

Critère                                Mesure
Connexion                              Le prototype démarre et plusieurs joueurs rejoignent la même zone.
Course humaine                         Deux joueurs accomplissent la demande, l'acceptation, le trajet et le paiement.
Adoption de l'offre humaine            Objectif proposé : au moins 70 % des demandes sont prises par un joueur lorsque 8 joueurs
                                       éligibles sont connectés ; à valider par expérimentation.
Reconnaissance locale                  Les testeurs togolais reconnaissent l'ambiance et les lieux représentés.
Performance                            Le jeu reste fluide sur les appareils de référence.
Rétention                              La majorité des testeurs souhaitent revenir après la première session.

 19.1 Indicateurs de suivi

 Joueurs actifs quotidiens et mensuels.
 Durée moyenne des sessions et taux de retour.
 Nombre de demandes publiées, acceptées et terminées.
 Part des prestations réalisées par des joueurs vs PNJ.
 Volume et vitesse de circulation de la monnaie virtuelle.
 Nombre de contrats, courses et entreprises actives.
 Taux d'annulation, litiges, signalements et reconnexions.
 Latence, pertes de paquets, FPS et consommation de données.

## 20. RISQUES ET MESURES PRÉVENTIVES

Risque                                 Réponse
Ville vide ou métiers absents          PNJ de secours clairement identifiés, sessions communautaires, invitations et primes
                                       temporaires ciblées.
Un métier n'attire personne            Ajuster la rémunération, la difficulté, les coûts et les besoins clients.
Réseau mobile instable                 Essais précoces, données réseau limitées, reconnexion et états transactionnels persistants.
Triche et duplication                  Serveur autoritaire, idempotence, journaux et détection d'anomalies.
Harcèlement                            Phrases prédéfinies, blocage, signalement et modération.
Coût d'infrastructure                  Parties de petite taille au prototype, mesure du coût par joueur et optimisation.
Projet trop ambitieux                  Priorisation, jalons obligatoires et contrôle du périmètre.
Références graphiques                  Photos de Lomé, visites terrain et validation par testeurs locaux.
génériques

## 21. LIVRABLES

 Projet Unity versionné, compilable et documenté.
 Client PC et version Android installable pour les versions concernées.
 Serveur de jeu et configuration de déploiement.
 Backend et schéma de base de données.
 README.md, ARCHITECTURE.md, API_DOCUMENTATION.md et DEPLOYMENT.md.
 CREDITS.md et LICENSES.md pour tous les assets et images.
 Rapports de tests, anomalies connues et liste des tâches restantes.
 Fiches de références graphiques pour Assigamé, Hôtel 2 Février, Hédzranawoé, Kégué et les zémidjans.

## 22. POINTS À ARBITRER AVANT PRODUCTION

Sujet                                  Décision attendue
Solution réseau                        Photon Fusion ou Netcode for GameObjects après prototype comparatif.
Capacité initiale                      8 à 16 joueurs par session comme hypothèse à tester.
Journée virtuelle                      48 minutes réelles comme proposition à tester.
Multi-métiers                          Plusieurs métiers acquis ; un seul métier actif simultanément.
Zone prototype                         Délimitation précise du quartier et distances de gameplay.
PNJ de secours                         Délai, tarif, vitesse, limites et conditions de disponibilité.
Budget / équipe                        Effectifs, prestataires, hébergement, appareils de test.
Âge minimum                            À déterminer selon contenu, communication et obligations applicables.
Nom final                              Lomé Life reste le nom de travail à confirmer.

## 23. CONCLUSION ET RECOMMANDATION DE

 PRODUCTION

  Lomé Life doit d'abord démontrer qu'une petite portion de ville devient vivante grâce aux interactions
  entre personnes. Le premier succès n'est pas une carte immense : c'est une rue où un client trouve un
  conducteur, un conducteur gagne sa journée, un commerçant vend son repas et un mécanicien reçoit une
  mission.

 Recommandation : commencer par un vertical slice de 8 à 16 joueurs maximum,
 deux rôles jouables (client/directeur et zémidjan), une course complète, un
 portefeuille virtuel serveur, une petite zone inspirée d'Assigamé et une
 sauvegarde persistante. Ajouter ensuite le développeur et le hackathon.

  LOMÉ LIFE -- Une ville. Des métiers. Des vies qui dépendent les unes des autres.

## ANNEXE A -- SOURCES PHOTOGRAPHIQUES ET

LICENCES

Les liens ci-dessous renvoient aux pages de description des photographies. Les images sont des références
de conception et ne constituent pas des assets 3D prêts à intégrer dans le jeu. Les auteurs, licences et
conditions doivent être revérifiés au moment de toute réutilisation ou redistribution.
· Zémidjan à Lomé, Togo.jpg -- Rtemanou -- CC BY 4.0
· Commerce au grand marché de Lomé.jpg -- Step may -- CC BY-SA 4.0
· Marché hedjranawoe Lomé 01.jpg -- Manamarthe -- CC BY-SA 4.0
· Rue de Lomé.jpg -- Minette Lontsie -- CC BY-SA 4.0
· Hôtel 2 Février -- Hermannkass -- CC BY-SA 4.0
· Étude mobilité urbaine -- Banque mondiale / SSATP, page 54
· Grand Marché de Lomé -- dossier Quefairealome, page 32
· Grand Marché de Lomé -- Ministère du Tourisme, 13 novembre 2025

Note sur les photographies

Cette édition PDF comprend les références et liens cliquables vers les photographies documentaires, mais
les fichiers images ne sont pas incorporés en tant que pixels. L'accès réseau de l'environnement de
génération n'a pas permis de récupérer les fichiers originaux. Pour obtenir une édition illustrée avec les
photographies réellement intégrées, il faudra fournir les fichiers téléchargés ou les joindre à la
conversation ; ils pourront alors être placés dans les pages de direction artistique avec crédits et licences.

## ANNEXE B -- GLOSSAIRE

Terme                   Définition
Monde persistant        Univers dont les données importantes sont conservées après la déconnexion.
Univers logique unique  Monde partagé par tous, même si plusieurs serveurs techniques le font fonctionner.
PNJ                     Personnage contrôlé par le jeu ; ambiance, tutoriel ou secours limité.
Serveur autoritaire     Serveur qui valide les actions et détient la vérité sur les données sensibles.
Cross-platform          Joueurs de plateformes différentes pouvant jouer ensemble.
Idempotence             Protection garantissant qu'une même demande répétée ne produit pas plusieurs paiements.
Interest management     Transmission des informations utiles selon proximité, visibilité et priorité.
LOD                     Niveau de détail graphique adapté à la distance.
ScriptableObject        Conteneur Unity pour données de configuration réutilisables.
Vertical slice          Petit morceau représentatif du jeu final, jouable de bout en bout.
