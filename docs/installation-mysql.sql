-- A lancer UNE SEULE FOIS sur la machine qui a WAMP (le serveur) :
-- phpMyAdmin (http://localhost/phpmyadmin) > onglet SQL > coller ce texte > Exécuter.
-- Crée la base « transgest_complet » et le compte « transgest » utilisé par l'application.

CREATE DATABASE IF NOT EXISTS transgest_complet CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

CREATE USER IF NOT EXISTS 'transgest'@'localhost' IDENTIFIED BY 'transgest';
CREATE USER IF NOT EXISTS 'transgest'@'%' IDENTIFIED BY 'transgest';

GRANT ALL PRIVILEGES ON transgest_complet.* TO 'transgest'@'localhost';
GRANT ALL PRIVILEGES ON transgest_complet.* TO 'transgest'@'%';

FLUSH PRIVILEGES;

-- Les tables et les données de démonstration sont créées automatiquement au premier lancement.
