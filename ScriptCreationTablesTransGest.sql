-- WampServer / MySQL 127.0.0.1:3306 - utilisateur root (sans mot de passe)
-- Hors arborescence demandée : indispensable pour que les dépôts fonctionnent.
-- ATTENTION : si vous aviez déjà exécuté une ancienne version de ce script, supprimez d'abord la base :
--   DROP DATABASE transgest;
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

-- TODO : si votre projet possède déjà une table de départs/agences, remplacez celle-ci
--        et adaptez DepotDeparts.cs.
CREATE TABLE IF NOT EXISTS departs (
    id                 INT AUTO_INCREMENT PRIMARY KEY,
    ville_depart       VARCHAR(80)   NOT NULL,
    ville_arrivee      VARCHAR(80)   NOT NULL,
    date_heure_depart  DATETIME      NOT NULL,
    prix               DECIMAL(12,0) NOT NULL,
    nombre_places      INT           NOT NULL,
    INDEX ix_departs_date (date_heure_depart)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS paiements_mobiles (
    id                     INT AUTO_INCREMENT PRIMARY KEY,
    client_id              INT           NOT NULL,
    operateur              VARCHAR(20)   NOT NULL,            -- ORANGE_MONEY | MTN_MOMO
    numero_telephone       VARCHAR(15)   NOT NULL,
    montant                DECIMAL(12,0) NOT NULL,
    reference_transaction  VARCHAR(60)   NOT NULL,            -- référence générée par TransGest
    reference_operateur    VARCHAR(60)   NULL,                -- référence retournée par l'opérateur
    statut                 VARCHAR(15)   NOT NULL DEFAULT 'EN_ATTENTE',
    date_paiement          DATETIME      NOT NULL,
    CONSTRAINT uq_paiements_reference UNIQUE (reference_transaction),
    CONSTRAINT fk_paiements_client FOREIGN KEY (client_id) REFERENCES clients(id)
) ENGINE=InnoDB;

-- place_active = 1 tant que la place est occupée (ACTIVE ou CONFIRMEE), NULL sinon.
-- Les NULL ne comptent pas pour l'unicité : une place libérée peut être réservée à nouveau.
CREATE TABLE IF NOT EXISTS reservations_places (
    id               INT AUTO_INCREMENT PRIMARY KEY,
    depart_id        INT         NOT NULL,
    numero_place     INT         NOT NULL,
    client_id        INT         NOT NULL,
    statut           VARCHAR(12) NOT NULL DEFAULT 'ACTIVE',   -- ACTIVE | CONFIRMEE | EXPIREE | LIBEREE
    place_active     TINYINT     NULL DEFAULT 1,
    date_creation    DATETIME    NOT NULL,
    date_expiration  DATETIME    NOT NULL,
    CONSTRAINT uq_reservations_place_active UNIQUE (depart_id, numero_place, place_active),
    CONSTRAINT fk_reservations_depart FOREIGN KEY (depart_id) REFERENCES departs(id),
    CONSTRAINT fk_reservations_client FOREIGN KEY (client_id) REFERENCES clients(id)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS billets (
    id                INT AUTO_INCREMENT PRIMARY KEY,
    numero_unique     VARCHAR(20)   NOT NULL,
    paiement_id       INT           NOT NULL,
    reservation_id    INT           NOT NULL,
    client_id         INT           NOT NULL,
    depart_id         INT           NOT NULL,
    numero_place      INT           NOT NULL,
    montant           DECIMAL(12,0) NOT NULL,
    statut            VARCHAR(10)   NOT NULL DEFAULT 'VALIDE',  -- VALIDE | ANNULE
    place_active      TINYINT       NULL DEFAULT 1,             -- NULL après annulation
    date_emission     DATETIME      NOT NULL,
    date_annulation   DATETIME      NULL,
    motif_annulation  VARCHAR(200)  NULL,
    CONSTRAINT uq_billets_numero_unique UNIQUE (numero_unique),
    CONSTRAINT uq_billets_paiement UNIQUE (paiement_id),
    CONSTRAINT uq_billets_reservation UNIQUE (reservation_id),
    CONSTRAINT uq_billets_depart_place UNIQUE (depart_id, numero_place, place_active),
    INDEX ix_billets_date_emission (date_emission),
    INDEX ix_billets_client (client_id),
    CONSTRAINT fk_billets_paiement FOREIGN KEY (paiement_id) REFERENCES paiements_mobiles(id),
    CONSTRAINT fk_billets_reservation FOREIGN KEY (reservation_id) REFERENCES reservations_places(id),
    CONSTRAINT fk_billets_client FOREIGN KEY (client_id) REFERENCES clients(id),
    CONSTRAINT fk_billets_depart FOREIGN KEY (depart_id) REFERENCES departs(id)
) ENGINE=InnoDB;

-- billet_id est NULL pour un remboursement automatique (paiement reçu mais billet non émis).
CREATE TABLE IF NOT EXISTS remboursements_mobiles (
    id                   INT AUTO_INCREMENT PRIMARY KEY,
    paiement_id          INT           NOT NULL,
    billet_id            INT           NULL,
    montant              DECIMAL(12,0) NOT NULL,
    motif                VARCHAR(200)  NOT NULL,
    reference_operateur  VARCHAR(60)   NULL,
    statut               VARCHAR(10)   NOT NULL DEFAULT 'EN_ATTENTE',   -- EN_ATTENTE | REUSSI | ECHEC
    date_creation        DATETIME      NOT NULL,
    CONSTRAINT uq_remboursements_billet UNIQUE (billet_id),
    CONSTRAINT fk_remboursements_paiement FOREIGN KEY (paiement_id) REFERENCES paiements_mobiles(id),
    CONSTRAINT fk_remboursements_billet FOREIGN KEY (billet_id) REFERENCES billets(id)
) ENGINE=InnoDB;
