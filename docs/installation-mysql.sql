-- A lancer UNE SEULE FOIS sur la machine qui a WAMP (le serveur) :
-- phpMyAdmin (http://localhost/phpmyadmin) > onglet SQL > coller ce texte > Exécuter.
-- Crée la base et le compte « transgest » utilisé par l'application, depuis cette machine et depuis le réseau.

CREATE DATABASE IF NOT EXISTS transgest CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

CREATE USER IF NOT EXISTS 'transgest'@'localhost' IDENTIFIED BY 'transgest';
CREATE USER IF NOT EXISTS 'transgest'@'%' IDENTIFIED BY 'transgest';

GRANT ALL PRIVILEGES ON transgest.* TO 'transgest'@'localhost';
GRANT ALL PRIVILEGES ON transgest.* TO 'transgest'@'%';

FLUSH PRIVILEGES;

-- Les tables sont créées automatiquement par l'application au premier lancement.
