# Installer la base MySQL (WAMP) et relier les machines

L'application utilise une base **MySQL** sur une machine qui sert de **serveur** (celle qui a WAMP).
Toutes les autres machines se connectent à cette base : elles voient donc les mêmes données.
Exemple : quand la caisse vend un billet sur un PC, le chef d'agence et l'admin le voient sur leur PC en 1 à 2 secondes.

## 1. Sur chaque machine qui développe (pour tester seul)

1. Installer WampServer et le lancer (icône verte).
2. Ouvrir http://localhost/phpmyadmin, onglet **SQL**, coller le contenu de `installation-mysql.sql`, **Exécuter**.
3. Lancer TransGest : il se connecte à **localhost** tout seul. Comptes de démo (mot de passe `demo`) : admin, chef.yde, caissier.yde, controle.yde, caissier.dla.

Remarque : WAMP propose MySQL (port 3306) et MariaDB (port 3307). L'application utilise **MySQL, port 3306**.

## 2. Pour la démo en réseau (plusieurs machines)

**Sur la machine serveur (WAMP) :**
1. Faire l'étape 1 ci-dessus.
2. Trouver son adresse IP : dans un terminal, taper `ipconfig` et noter l'« Adresse IPv4 » (ex. 192.168.1.20).
3. Ouvrir le port 3306 dans le pare-feu. Dans un terminal **lancé en administrateur** :
   ```
   netsh advfirewall firewall add rule name="MySQL TransGest" dir=in action=allow protocol=TCP localport=3306
   ```

**Sur les autres machines (même Wi-Fi ou même réseau) :**
1. Pas besoin de WAMP.
2. Lancer TransGest : s'il ne trouve pas de serveur sur ce PC, une fenêtre demande l'adresse. Taper l'IP du serveur (ex. 192.168.1.20).
3. L'adresse est retenue pour la prochaine fois. On peut aussi lancer `TransGest.exe --serveur 192.168.1.20`.

## 3. Installer TransGest sur un PC qui n'a pas les outils (setup)

Le PC de test n'a besoin ni de Visual Studio, ni de .NET, ni de WAMP : tout est dans `TransGest-Setup.exe`.

**Fabriquer le setup (sur le PC qui a Visual Studio) :**
1. Installer Inno Setup 6 (gratuit) : https://jrsoftware.org/isdl.php
2. Dans le dossier `setup`, lancer : `powershell -ExecutionPolicy Bypass -File .\publier.ps1`
3. Ouvrir `setup\TransGest-Setup.iss` avec Inno Setup, puis **Build > Compile** (Ctrl+F9).
4. Le fichier `setup\Output\TransGest-Setup.exe` est prêt : le copier sur une clé USB.

**Sur le PC de test :**
1. Lancer `TransGest-Setup.exe` (il demande les droits administrateur pour le pare-feu) et suivre l'assistant.
2. Lancer TransGest : la fenêtre demande l'adresse du serveur. Taper l'IP du PC qui a WAMP (étape 2).
3. Pour les e-mails (colis, liste d'attente, mot de passe oublié) : créer le fichier `%AppData%\TransGest\gmail.txt` sur ce PC (voir `MOT_DE_PASSE_OUBLIE.md`). Ce fichier n'est jamais sur Git.

## En cas de problème

- « Impossible de joindre le serveur » : vérifier que WAMP est vert, que l'IP est bonne, que les deux machines sont sur le même réseau et que le port 3306 est ouvert.
- « Access denied » : le script `installation-mysql.sql` n'a pas été lancé sur le serveur.
