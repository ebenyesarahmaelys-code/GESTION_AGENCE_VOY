# Installer la base MySQL (WAMP) et relier les machines

L'application utilise une base **MySQL** sur une machine qui sert de **serveur** (celle qui a WAMP).
Toutes les autres machines se connectent à cette base : elles voient donc les mêmes données.
Exemple : quand la caisse vend un billet, l'administrateur le voit tout de suite dans « Activité en direct ».

## 1. Sur chaque machine qui développe (pour tester seul)

1. Installer WampServer et le lancer (icône verte).
2. Ouvrir http://localhost/phpmyadmin, onglet **SQL**, coller le contenu de `installation-mysql.sql`, **Exécuter**.
3. Lancer TransGest, laisser **localhost** dans « Serveur », se connecter avec admin / admin123.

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
2. Lancer TransGest et taper l'adresse IP du serveur dans « Serveur » (ex. 192.168.1.20).
3. Se connecter. L'adresse est retenue pour la prochaine fois.

## En cas de problème

- « Impossible de joindre le serveur » : vérifier que WAMP est vert, que l'IP est bonne, que les deux machines sont sur le même réseau et que le port 3306 est ouvert.
- « Access denied » : le script `installation-mysql.sql` n'a pas été lancé sur le serveur.
