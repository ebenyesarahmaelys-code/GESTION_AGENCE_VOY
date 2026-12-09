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
| Caissier | Vendre des billets (plan du car, plusieurs passagers, bagages), payer en espèces, Orange Money ou MTN MoMo (code secret), scanner la CNI, annuler, reporter, confirmer les réservations en ligne, historique des ventes |
| Chef d'agence | Programmer les départs, gérer les bus et chauffeurs de son agence, suivre les voyages, envoyer le rapport du jour à l'administrateur |
| Contrôleur | Contrôler les billets à l'embarquement (QR code, le téléphone peut servir de scanner) |
| Administrateur | Postes, lignes et tarifs, bus et chauffeurs, clients, comptes et rôles, promotions, règles de vente, rapports des agences, journal, statistiques |
| Client | Créer un compte, réserver et payer en ligne, voir ses voyages, points fidélité |

Mot de passe oublié : le voyageur reçoit un code par e-mail (Gmail de l'agence), ou passe au guichet avec sa CNI. Voir `docs/MOT_DE_PASSE_OUBLIE.md`.

Promotions et fidélité : la meilleure promotion en cours s'applique toute seule. Les clients fidèles ont une réduction automatique (Argent à 40 points : -5 %, Or à 100 points : -10 %).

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
