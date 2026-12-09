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

## En cas de problème

- « Impossible de joindre le serveur » : vérifier que WAMP est vert, que l'IP est bonne, que les deux machines sont sur le même réseau et que le port 3306 est ouvert.
- « Access denied » : le script `installation-mysql.sql` n'a pas été lancé sur le serveur.
