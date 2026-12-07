# Envoie la base en 7 commits. A lancer UNE fois, dans le dossier TransGest, apres "git init".
# Puis : git branch -M main ; git remote add origin <lien> ; git push -u origin main
$ErrorActionPreference = "Stop"

git add .gitignore README.md
git commit -m "Initialisation du projet TransGest"

git add docs TransGest.Core/TransGest.Core.csproj TransGest.Core/GlobalUsings.cs TransGest.Core/Modeles/Enums.cs TransGest.Core/Modeles/EntiteBase.cs
git commit -m "Modelisation : dossier docs, enumerations et classe abstraite EntiteBase"

git add TransGest.Core/Modeles/Personnes
git commit -m "Heritage : Personne, Client, Chauffeur et Employe avec ses roles"

git add TransGest.Core/Modeles/Agence.cs TransGest.Core/Modeles/Ligne.cs TransGest.Core/Modeles/Depart.cs TransGest.Core/Modeles/Reservation.cs TransGest.Core/Modeles/Billet.cs TransGest.Core/Modeles/Vehicules
git commit -m "Classes metier : agence, ligne, depart, reservation, billet et vehicules (BusStandard, BusVip)"

git add TransGest.Core/Modeles/Paiements TransGest.Core/Interfaces
git commit -m "Polymorphisme des paiements et interface IRepository pour le CRUD"

git add TransGest.Data
git commit -m "Acces aux donnees : base SQLite, mots de passe, CRUD complet des agences et depots a completer"

git add TransGest.sln TransGest.App GUIDE_EQUIPE.md commits.ps1
git commit -m "Interface WPF : connexion, menu selon le role, ecran Agences et guide de l'equipe"

git log --oneline
