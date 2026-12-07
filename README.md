# TransGest

Logiciel de gestion des réservations pour une compagnie de transport interurbain (C#, WPF, MySQL avec WAMP, .NET 10). Les machines du réseau partagent la même base..

## Lancer le projet

1. Lancer WAMP et préparer la base une fois : voir `docs/INSTALLATION_RESEAU.md`.
2. Ouvrir `TransGest.sln` dans Visual Studio.
3. Clic droit sur `TransGest.App` puis « Définir comme projet de démarrage ».
4. F5.
5. Serveur : **localhost** (ou l'IP de la machine WAMP). Se connecter avec **admin / admin123** (compte créé au premier lancement).

Les tables sont créées toutes seules au premier lancement.

## Organisation

| Projet | Contenu |
|---|---|
| `TransGest.Core` | Les classes métier et les interfaces (programmation orientée objet) |
| `TransGest.Data` | L'accès à la base MySQL : un dépôt par entité, et le journal d'activité partagé |
| `TransGest.App` | Les écrans WPF |
| `docs` | La modélisation UML, le cahier des charges et l'installation de la base (WAMP, réseau) |

## Où voir la programmation orientée objet

| Notion | Où |
|---|---|
| Classe abstraite | `EntiteBase`, `Personne`, `Employe`, `Vehicule`, `Paiement` |
| Héritage | `Personne` → `Client`, `Chauffeur`, `Employe` → `Caissier`, `ChefAgence`, `Controleur`, `Administrateur` ; `Vehicule` → `BusStandard`, `BusVip` ; `Paiement` → `PaiementEspeces`, `PaiementOrangeMoney`, `PaiementMtnMomo` |
| Polymorphisme | `Employe.PeutFaire()` et `EcranAccueil` (menu selon le rôle), `Paiement.Frais()` et `Valider()`, `Vehicule.SiegesParRangee` |
| Encapsulation | propriétés qui vérifient leurs valeurs : `Personne.Nom`, `Agence.Code`, `Vehicule.Capacite`, `Ligne.PrixStandard` |
| Interface | `IRepository<T>` : le CRUD commun à tous les dépôts |

## Machines interconnectées

Toutes les machines utilisent la même base MySQL. Chaque action importante est notée dans la table `Activites` avec `_db.Journaliser(...)`. L'écran **Activité en direct** de l'administrateur relit cette table toutes les 3 secondes : il voit ce que fait la caisse sur une autre machine.

L'exemple complet de CRUD à copier : `DepotAgences.cs` (données) et `AgencesView.xaml` (écran).

Pour travailler en équipe : lire `GUIDE_EQUIPE.md`.
