# TransGest

Logiciel de gestion des réservations pour une compagnie de transport interurbain (C#, WPF, SQLite, .NET 10).

## Lancer le projet

1. Ouvrir `TransGest.sln` dans Visual Studio.
2. Clic droit sur `TransGest.App` puis « Définir comme projet de démarrage ».
3. F5.
4. Se connecter avec **admin / admin123** (compte créé au premier lancement).

La base de données est créée toute seule dans `%AppData%\TransGest\transgest.db`.

## Organisation

| Projet | Contenu |
|---|---|
| `TransGest.Core` | Les classes métier et les interfaces (programmation orientée objet) |
| `TransGest.Data` | L'accès à la base SQLite : un dépôt par entité |
| `TransGest.App` | Les écrans WPF |
| `docs` | La modélisation UML et le cahier des charges |

## Où voir la programmation orientée objet

| Notion | Où |
|---|---|
| Classe abstraite | `EntiteBase`, `Personne`, `Employe`, `Vehicule`, `Paiement` |
| Héritage | `Personne` → `Client`, `Chauffeur`, `Employe` → `Caissier`, `ChefAgence`, `Controleur`, `Administrateur` ; `Vehicule` → `BusStandard`, `BusVip` ; `Paiement` → `PaiementEspeces`, `PaiementOrangeMoney`, `PaiementMtnMomo` |
| Polymorphisme | `Employe.PeutFaire()` et `EcranAccueil` (menu selon le rôle), `Paiement.Frais()` et `Valider()`, `Vehicule.SiegesParRangee` |
| Encapsulation | propriétés qui vérifient leurs valeurs : `Personne.Nom`, `Agence.Code`, `Vehicule.Capacite`, `Ligne.PrixStandard` |
| Interface | `IRepository<T>` : le CRUD commun à tous les dépôts |

L'exemple complet de CRUD à copier : `DepotAgences.cs` (données) et `AgencesView.xaml` (écran).

Pour travailler en équipe : lire `GUIDE_EQUIPE.md`.
