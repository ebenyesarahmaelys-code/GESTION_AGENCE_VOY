; =====================================================================
;  Installateur de TransGest (Inno Setup 6, gratuit : https://jrsoftware.org/isdl.php)
;  1. Lancer publier.ps1 (à côté de ce fichier) : il met l'application dans le dossier "publish"
;  2. Ouvrir ce fichier avec Inno Setup, puis Build > Compile (Ctrl+F9)
;  3. Le setup est créé dans le dossier "Output" : TransGest-Setup.exe
;  Le PC qui installe n'a besoin de RIEN d'autre (ni .NET, ni Visual Studio) : tout est dans le setup.
;  La base de données reste sur le PC serveur (WAMP) : voir docs/INSTALLATION_RESEAU.md
; =====================================================================

#define AppName "TransGest"
#define AppVersion "1.0"
#define AppExe "TransGest.exe"
#define PublishDir "publish"

[Setup]
AppId={{3B6E2C1D-8F4A-4D2B-9C7E-5A1F0E2D4B6C}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher=Projet C# - TransGest
DefaultDirName={autopf}\TransGest
DefaultGroupName=TransGest
OutputDir=Output
OutputBaseFilename=TransGest-Setup
Compression=lzma2
SolidCompression=yes
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
; Droits administrateur : nécessaires pour la règle du pare-feu (téléphone scanner du contrôleur)
PrivilegesRequired=admin
WizardStyle=modern

[Languages]
Name: "french"; MessagesFile: "compiler:Languages\French.isl"

[Tasks]
Name: "desktopicon"; Description: "Créer une icône sur le Bureau"; GroupDescription: "Raccourcis :"

[Files]
; Tout le contenu du dossier publish (TransGest.exe autonome + ses fichiers)
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExe}"
Name: "{group}\Désinstaller {#AppName}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExe}"; Tasks: desktopicon

[Run]
; Le téléphone du contrôleur (scanner) se connecte au PC sur le port 5050 : on l'autorise dans le pare-feu (réseaux privés)
Filename: "netsh"; Parameters: "advfirewall firewall add rule name=""TransGest"" dir=in action=allow program=""{app}\{#AppExe}"" enable=yes profile=private,domain"; Flags: runhidden
Filename: "{app}\{#AppExe}"; Description: "Lancer {#AppName}"; Flags: nowait postinstall skipifsilent

[UninstallRun]
Filename: "netsh"; Parameters: "advfirewall firewall delete rule name=""TransGest"""; Flags: runhidden; RunOnceId: "DelFirewallRule"
