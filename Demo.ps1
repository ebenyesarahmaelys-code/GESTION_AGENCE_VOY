# Présentation : ouvre 5 fenêtres TransGest qui partagent la même base MySQL (WAMP).
# Chaque fenêtre demande de se CONNECTER (identifiant + mot de passe), comme dans une vraie agence.
# Ce qui est fait dans l'une (voyage programmé, billet vendu, passager embarqué, tarif changé…)
# apparaît dans les autres en 1 à 2 secondes. Ça marche aussi entre plusieurs PC (voir docs/INSTALLATION_RESEAU.md).
#
# Avant : WAMP lancé (icône verte) et docs/installation-mysql.sql exécuté une fois dans phpMyAdmin.
# Utilisation (dans le dossier qui contient TransGest.sln) :
#     powershell -ExecutionPolicy Bypass -File .\Demo.ps1
#     powershell -ExecutionPolicy Bypass -File .\Demo.ps1 192.168.1.20     (serveur WAMP sur un autre PC)

param([string]$Serveur = "localhost")

dotnet build TransGest.sln
if ($LASTEXITCODE -ne 0) { Write-Host "La compilation a échoué." -ForegroundColor Red; exit 1 }

$exe = Join-Path $PSScriptRoot "TransGest.App\bin\Debug\net10.0-windows10.0.19041.0\TransGest.exe"

Start-Process $exe "--serveur $Serveur"               # 1re fenêtre : elle prépare la base
Start-Sleep -Seconds 3
Start-Process $exe "--serveur $Serveur"               # 4 fenêtres employés au total (admin, chef, caissier, contrôleur)
Start-Process $exe "--serveur $Serveur"
Start-Process $exe "--serveur $Serveur"
Start-Process $exe "--voyageur --serveur $Serveur"    # l'espace voyageur (connexion client)

Write-Host "5 fenêtres ouvertes : connectez chacune avec un compte différent (mot de passe : demo)." -ForegroundColor Green
