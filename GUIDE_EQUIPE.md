# TransGest : guide de l'équipe

## Répartition

**EBENYE Sarah**
- Base du projet : classes abstraites et interface IRepository
- Interface graphique : tous les écrans de l'application
- Connexion et rôles (écran d'accueil selon le rôle)
- Réservation : plan des sièges, choix d'un siège, pas deux ventes sur le même siège
- Annulation et report d'une réservation
- Scan de la CNI au guichet (bonus)
- Fusion des Pull Requests et tests finaux

**FODOUOP Tracy**
- Modélisation UML : cas d'utilisation, classes, séquence « réserver un billet » (dossier docs)
- Cahier des charges (7 pages maximum)
- CRUD des lignes : `TransGest.Data/Depots/DepotLignes.cs`
- CRUD des employés : `TransGest.Data/Depots/DepotEmployes.cs`

**KACKTOM Louis**
- CRUD des cars (BusStandard / BusVip) : `DepotVehicules.cs`
- CRUD des chauffeurs : `DepotChauffeurs.cs`
- Départs (créer, départs du jour, clôturer, pas de conflit d'horaire) : `DepotDeparts.cs`

**OMPIBA**
- CRUD des clients (saisie manuelle de la CNI) : `DepotClients.cs`
- Paiements Orange Money et MTN MoMo (polymorphisme) : `TransGest.Core/Modeles/Paiements/PaiementMobile.cs`
- Billets (numéro unique) et historique des ventes : `DepotBillets.cs`

Avant de commencer : installer WAMP et préparer la base (voir `docs/INSTALLATION_RESEAU.md`, 2 minutes).

Dans chaque fichier, ce qu'il faut faire est écrit en commentaire (`TODO`). Dans le SQL, les paramètres s'écrivent `@nom`, et chaque ajout, modification ou suppression se note avec `_db.Journaliser(c, "...")` pour que l'admin le voie en direct. L'exemple complet à copier est `DepotAgences.cs`. Vous écrivez les classes et la logique ; Sarah fait les écrans et branche votre code.

## Organisation actuelle du projet

| Projet | Rôle |
|---|---|
| `TransGest.App` | L'application (les écrans) |
| `TransGest.Metier` et `TransGest.Donnees` | Les modèles, les règles et la base de la version complète |
| `TransGest.Core` et `TransGest.Data` | Vos classes et vos dépôts (`TransGest.Data/Depots`) |

Vos dépôts sont branchés dans l'application par `TransGest.App/Services/DepotsEquipe.cs` : l'écran de gestion enregistre les lignes et les clients avec les dépôts de Tracy, les cars et les chauffeurs avec ceux de Louis. Ils travaillent dans la même base que l'application (`transgest_complet`). Les employés, les départs et les billets restent gérés par la version complète, car leurs tables y sont plus détaillées (plusieurs rôles par compte, places du car, passager et prix sur le billet).

## Les branches

Une fonctionnalité = une branche = une Pull Request. Toutes les branches partent de main et reviennent dans main.

| Personne | Branches |
|---|---|
| Sarah | feature/interface, feature/reservation-sieges, feature/annulation-report, feature/scan-cni |
| Tracy | feature/modelisation-uml, feature/crud-lignes, feature/crud-employes |
| Louis | feature/crud-cars, feature/crud-chauffeurs, feature/departs |
| Ompiba | feature/crud-clients, feature/paiements, feature/billets, feature/historique-ventes |

## Les commandes

Une seule fois au début :
```
git clone https://github.com/LIEN-DU-DEPOT
cd TransGest
```

Pour commencer une fonctionnalité (toujours depuis main à jour) :
```
git checkout main
git pull
git checkout -b feature/crud-lignes
```

Pendant le travail, à chaque petite étape qui marche :
```
git add .
git commit -m "Lignes : ajout de la méthode Lister"
git push origin feature/crud-lignes
```

Quand la fonctionnalité est finie : sur GitHub, **Compare & pull request**, deux lignes pour dire ce que vous avez fait, **Create pull request**, puis prévenir Sarah. Après la fusion, on repart de main pour la fonctionnalité suivante.

## Règles

- Ne jamais travailler ni pousser directement sur main.
- Ne jamais utiliser `git push --force`.
- Ne modifier que vos fichiers. Pour toucher à autre chose, demandez d'abord.
- Avant chaque Pull Request : le projet compile et votre partie marche.
- En cas de conflit ou d'erreur : ne forcez rien, envoyez une capture dans le groupe.

## Dates

- Mardi soir : modélisation et CRUD simples fusionnés
- Mercredi soir : paiements, billets, départs et réservation fusionnés
- Jeudi 12 h : tout est rendu, l'après-midi sert aux tests
- Vendredi : présentation
