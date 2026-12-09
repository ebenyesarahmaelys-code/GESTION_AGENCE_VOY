# TransGest

Logiciel de gestion des réservations d'une compagnie de transport interurbain : vente au guichet avec plan du car interactif, billets PDF avec QR code, contrôle à l'embarquement, pilotage des voyages par le chef d'agence, administration, espace client.
C#, WPF, MySQL (WAMP), .NET 10. Toutes les machines du réseau partagent la même base.

Groupe 3 : EBENYE Sarah, FODOUOP Tracy, KACKTOM Louis, OMPIBA.

## Lancer le projet

1. Lancer WAMP (icône verte). Une seule fois : phpMyAdmin > SQL > contenu de `docs/installation-mysql.sql` > Exécuter.
2. Ouvrir `TransGest.sln` dans Visual Studio. `TransGest.App` est le projet de démarrage. F5.
3. Serveur : **localhost** sur la machine qui a WAMP, sinon son adresse IP.
4. Comptes de démonstration (mot de passe `demo`) : `admin`, `chef.yde`, `caissier.yde`, `controle.yde`, `caissier.dla`.
5. Plusieurs fenêtres d'un coup : `powershell -ExecutionPolicy Bypass -File .\Demo.ps1`

Plusieurs PC : voir `docs/INSTALLATION_RESEAU.md`.

## Organisation

| Projet | Contenu |
|---|---|
| `TransGest.App` | L'application WPF : un espace par rôle (guichet, chef d'agence, contrôleur, administrateur, client) |
| `TransGest.Metier` | Les modèles (entités), la programmation orientée objet et les règles métier (tarifs, bagages, pénalités, fidélité) |
| `TransGest.Donnees` | L'accès à la base MySQL utilisé par l'application : vente, réservations, planning, embarquement, rapports, statistiques |
| `TransGest.Core` et `TransGest.Data` | Les dépôts de l'équipe : un dépôt par entité qui implémente `IRepository<T>`. Les lignes, les cars, les chauffeurs et les clients sont enregistrés par ces dépôts (`TransGest.App/Services/DepotsEquipe.cs`) |
| `docs` | Cahier des charges, modélisation UML, installation de la base et du réseau |

## Fonctionnalités

| Rôle | Ce qu'il peut faire |
|---|---|
| Caissier | Vendre des billets (plan du car, plusieurs passagers, bagages), payer en espèces, Orange Money ou MTN MoMo (code secret), scanner la CNI, annuler, reporter, confirmer les réservations en ligne, historique des ventes. Le client fidèle est reconnu (téléphone, CNI ou nom) et sa réduction s'affiche toute seule. **Colis** : enregistrer un colis (prix selon le poids, étiquette PDF), le remettre au destinataire (code + CNI) |
| Chef d'agence | Programmer les départs (recherche d'un bus ou d'un chauffeur ; ceux dont les papiers sont expirés sont grisés), gérer les bus et chauffeurs de son agence, suivre les voyages, confirmer l'**arrivée** des cars en route, suivre les **papiers et l'entretien** (visite technique, assurance, permis, vidange), envoyer le rapport du jour, carte du Cameroun |
| Contrôleur | Embarquement des passagers (QR code, le téléphone peut servir de scanner), chargement des **colis**, bouton **GO** : le car part (il apparaît sur la carte) avec ses colis |
| Administrateur | Lignes et tarifs, bus et chauffeurs (avec leurs papiers), clients, comptes et rôles, promotions (sans code), programme fidélité, règles de vente et tarif des colis, rapports, journal, statistiques |
| Client | Créer un compte, réserver et payer en ligne (bande des 7 jours, propositions quand il n'y a aucun départ), **liste d'attente** sur un départ complet, voir ses voyages, suivre son car sur la carte, points fidélité, historique des notifications |

Une seule agence : les comptes employés sont tous rattachés à l'agence ; les « villes desservies » servent seulement aux lignes.

Mot de passe oublié : le voyageur reçoit un code par e-mail (Gmail de l'agence), ou passe au guichet avec sa CNI. Voir `docs/MOT_DE_PASSE_OUBLIE.md`.

Promotions et fidélité : la meilleure promotion en cours s'applique toute seule (aucun code à saisir). Fidélité : 5 points par voyage payé, -50 % sur le voyage suivant à 20 points, voyage gratuit à 40 points, puis le compteur repart à 0 (réglable par l'administrateur).

Colis : l'expéditeur et le destinataire reçoivent un e-mail à chaque étape (enregistré, en route, arrivé, retiré). Le car part au GO du contrôleur et arrive quand le chef d'agence confirme (la gare d'arrivée l'appelle) ; sans GPS, sa position sur la carte est estimée d'après l'heure du GO.

Liste d'attente : une place libérée (ou un car ajouté) est gardée 15 minutes pour le premier inscrit ; 2 h avant le départ, la liste se ferme et le prochain départ libre est proposé.

Installation sur un PC sans outils : `setup/` (voir `docs/INSTALLATION_RESEAU.md`).

## Machines interconnectées

Chaque écriture dans la base augmente un numéro de version (table `VersionDonnees`). Sur chaque machine, `Services/Surveillance.cs` relit ce numéro chaque seconde ; s'il a changé, les écrans se rechargent. Une vente au guichet d'un PC apparaît donc tout de suite chez le chef d'agence et l'administrateur sur un autre PC.

## Programmation orientée objet

| Notion | Où |
|---|---|
| Classe abstraite | `EntiteBase`, `Personne`, `TypeDeCar`, `ModePaiement`, `ProfilRole` (`TransGest.Metier/Models/Poo.cs`) ; `EntiteBase`, `Personne`, `Vehicule`, `Paiement` (`TransGest.Core/Modeles`) |
| Héritage | `Client`, `Chauffeur`, `Utilisateur` → `Personne` ; `CarStandard`, `CarVip` → `TypeDeCar` ; `PaiementEspeces`, `PaiementMobile` → `PaiementOrangeMoney`, `PaiementMtnMomo` ; les profils de rôle → `ProfilRole` |
| Polymorphisme | `TypeDeCar.SiegesParRangee` (plan du car 2+2 ou 2+1), `ModePaiement.Libelle` et `Reference`, les sections de l'écran de gestion (`SectionCrud` → `SectionPostes`, `SectionLignes`, `SectionCars`, `SectionChauffeurs`, `SectionClients`) |
| Encapsulation | propriétés calculées en lecture seule (`Depart.TauxRemplissage`, `Complet`…), accès à la base uniquement par les dépôts |
| Interface | `IRepository<T>` : implémentée par `DepotAdmin` et par les dépôts de `TransGest.Data/Depots` |

## Répartition

| Membre | Partie |
|---|---|
| EBENYE Sarah | Base du projet, interface, guichet et plan du car, annulation et report, scan de la CNI, paiements, version complète de l'application, fusion |
| FODOUOP Tracy | Cahier des charges, dépôts des lignes, des employés et des clients |
| KACKTOM Louis | Dépôts des cars, des chauffeurs et des départs (contrôle des conflits) |
| OMPIBA | Clients, paiements, billets, historique des ventes |

Pour travailler en équipe : lire `GUIDE_EQUIPE.md`.
