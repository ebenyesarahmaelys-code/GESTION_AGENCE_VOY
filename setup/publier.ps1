# Met TransGest dans le dossier "publish", prêt pour Inno Setup (TransGest-Setup.iss).
# « self-contained » : .NET est inclus, le PC qui installe n'a besoin de rien d'autre.
# À lancer depuis ce dossier :  powershell -ExecutionPolicy Bypass -File .\publier.ps1
$ErrorActionPreference = "Stop"
$ici = Split-Path -Parent $MyInvocation.MyCommand.Path
$projet = Join-Path $ici "..\TransGest.App\TransGest.App.csproj"
$sortie = Join-Path $ici "publish"
if (Test-Path $sortie) { Remove-Item $sortie -Recurse -Force }
dotnet publish $projet -c Release -r win-x64 --self-contained true -p:PublishSingleFile=false -o $sortie
if ($LASTEXITCODE -ne 0) { throw "La publication a échoué." }
Write-Host ""
Write-Host "Application publiée dans : $sortie" -ForegroundColor Green
Write-Host "Ouvrez maintenant TransGest-Setup.iss avec Inno Setup et faites Build > Compile (Ctrl+F9)." -ForegroundColor Green
