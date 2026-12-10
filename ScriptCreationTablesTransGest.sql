-- WampServer / MySQL 127.0.0.1:3306 - utilisateur root (sans mot de passe)
-- Ajout hors arborescence demandée : indispensable pour que les dépôts fonctionnent.
CREATE DATABASE IF NOT EXISTS transgest CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE transgest;

CREATE TABLE IF NOT EXISTS clients (
    id            INT AUTO_INCREMENT PRIMARY KEY,
    nom           VARCHAR(150) NOT NULL,
    telephone     VARCHAR(15)  NOT NULL,
    numero_cni    VARCHAR(20)  NOT NULL,
    CONSTRAINT uq_clients_numero_cni UNIQUE (numero_cni),
    INDEX ix_clients_telephone (telephone)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS paiements_mobiles (
    id                     INT AUTO_INCREMENT PRIMARY KEY,
    client_id              INT           NOT NULL,
    operateur              VARCHAR(20)   NOT NULL,            -- ORANGE_MONEY | MTN_MOMO
    numero_telephone       VARCHAR(15)   NOT NULL,
    montant                DECIMAL(12,0) NOT NULL,
    reference_transaction  VARCHAR(60)   NOT NULL,
    statut                 VARCHAR(15)   NOT NULL DEFAULT 'EN_ATTENTE',
    date_paiement          DATETIME      NOT NULL,
    CONSTRAINT uq_paiements_reference UNIQUE (reference_transaction),
    CONSTRAINT fk_paiements_client FOREIGN KEY (client_id) REFERENCES clients(id)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS billets (
    id              INT AUTO_INCREMENT PRIMARY KEY,
    numero_unique   VARCHAR(20)   NOT NULL,
    paiement_id     INT           NOT NULL,
    client_id       INT           NOT NULL,
    depart_id       INT           NOT NULL,   -- TODO : ajouter la FK vers la table des départs du projet
    numero_place    INT           NOT NULL,
    montant         DECIMAL(12,0) NOT NULL,
    date_emission   DATETIME      NOT NULL,
    CONSTRAINT uq_billets_numero_unique UNIQUE (numero_unique),
    CONSTRAINT uq_billets_paiement UNIQUE (paiement_id),
    CONSTRAINT uq_billets_depart_place UNIQUE (depart_id, numero_place),   -- une place ne se vend qu'une fois par départ
    INDEX ix_billets_date_emission (date_emission),
    INDEX ix_billets_client (client_id),
    CONSTRAINT fk_billets_paiement FOREIGN KEY (paiement_id) REFERENCES paiements_mobiles(id),
    CONSTRAINT fk_billets_client FOREIGN KEY (client_id) REFERENCES clients(id)
) ENGINE=InnoDB;
