-- ============================================
-- FULBANK - Script de création de la base de données
-- Base : MariaDB / MySQL
-- Date : 02/03/2026
-- ============================================

-- Créer la base de données
CREATE DATABASE IF NOT EXISTS fulbank CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE fulbank;

-- ============================================
-- Supprimer les tables existantes (ordre inverse des dépendances)
-- ============================================
DROP TABLE IF EXISTS Transactions;
DROP TABLE IF EXISTS PortefeuillesCrypto;
DROP TABLE IF EXISTS CompteBancaires;
DROP TABLE IF EXISTS Cours;
DROP TABLE IF EXISTS Bornes;
DROP TABLE IF EXISTS Utilisateurs;

-- ============================================
-- TABLE : Utilisateurs
-- ============================================
CREATE TABLE Utilisateurs (
    Id                  INT             PRIMARY KEY AUTO_INCREMENT,
    Nom                 VARCHAR(100)    NOT NULL,
    Prenom              VARCHAR(100)    NOT NULL,
    Email               VARCHAR(255)    NOT NULL UNIQUE,
    MotDePasse          VARCHAR(255)    NOT NULL,
    Telephone           VARCHAR(20)     NOT NULL DEFAULT '',
    DateCreation        DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,
    DerniereConnexion   DATETIME        NULL,
    EstActif            TINYINT(1)      NOT NULL DEFAULT 1
);

-- ============================================
-- TABLE : CompteBancaires
-- ============================================
CREATE TABLE CompteBancaires (
    Id              INT             PRIMARY KEY AUTO_INCREMENT,
    IBAN            VARCHAR(34)     NOT NULL UNIQUE,
    Type            INT             NOT NULL DEFAULT 0,
    Solde           DECIMAL(18,2)   NOT NULL DEFAULT 0.00,
    Devise          VARCHAR(3)      NOT NULL DEFAULT 'EUR',
    DateOuverture   DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,
    EstActif        TINYINT(1)      NOT NULL DEFAULT 1,
    UtilisateurId   INT             NOT NULL,

    CONSTRAINT FK_CompteBancaires_Utilisateurs 
        FOREIGN KEY (UtilisateurId) REFERENCES Utilisateurs(Id)
        ON DELETE CASCADE
);

-- ============================================
-- TABLE : PortefeuillesCrypto
-- ============================================
CREATE TABLE PortefeuillesCrypto (
    Id                  INT             PRIMARY KEY AUTO_INCREMENT,
    SoldeBTC            DECIMAL(18,8)   NOT NULL DEFAULT 0.00000000,
    SoldeETH            DECIMAL(18,8)   NOT NULL DEFAULT 0.00000000,
    SoldeUSDT           DECIMAL(18,8)   NOT NULL DEFAULT 0.00000000,
    SoldeBNB            DECIMAL(18,8)   NOT NULL DEFAULT 0.00000000,
    DateCreation        DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,
    DerniereMiseAJour   DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UtilisateurId       INT             NOT NULL UNIQUE,

    CONSTRAINT FK_PortefeuillesCrypto_Utilisateurs 
        FOREIGN KEY (UtilisateurId) REFERENCES Utilisateurs(Id)
        ON DELETE CASCADE
);

-- ============================================
-- TABLE : Bornes
-- ============================================
CREATE TABLE Bornes (
    Id                  INT             PRIMARY KEY AUTO_INCREMENT,
    Code                VARCHAR(20)     NOT NULL UNIQUE,
    Localisation        VARCHAR(200)    NOT NULL,
    Adresse             VARCHAR(300)    NOT NULL,
    EstActive           TINYINT(1)      NOT NULL DEFAULT 1,
    DateInstallation    DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,
    DerniereMaintenance DATETIME        NULL
);

-- ============================================
-- TABLE : Transactions
-- ============================================
CREATE TABLE Transactions (
    Id                          INT             PRIMARY KEY AUTO_INCREMENT,
    Type                        INT             NOT NULL,
    Montant                     DECIMAL(18,2)   NOT NULL,
    Devise                      VARCHAR(10)     NOT NULL DEFAULT 'EUR',
    DateTransaction             DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,
    Statut                      INT             NOT NULL DEFAULT 0,
    Description                 VARCHAR(500)    NULL,
    CompteSource                VARCHAR(34)     NULL,
    CompteDestination           VARCHAR(34)     NULL,
    CryptomonnaieSource         VARCHAR(10)     NULL,
    CryptomonnaieDestination    VARCHAR(10)     NULL,
    TauxChange                  DECIMAL(18,8)   NULL,
    UtilisateurId               INT             NOT NULL,
    BorneId                     INT             NULL,

    CONSTRAINT FK_Transactions_Utilisateurs 
        FOREIGN KEY (UtilisateurId) REFERENCES Utilisateurs(Id)
        ON DELETE CASCADE,

    CONSTRAINT FK_Transactions_Bornes 
        FOREIGN KEY (BorneId) REFERENCES Bornes(Id)
        ON DELETE SET NULL
);

-- ============================================
-- TABLE : Cours (historique des cours crypto)
-- ============================================
CREATE TABLE Cours (
    Id              INT             PRIMARY KEY AUTO_INCREMENT,
    Cryptomonnaie   VARCHAR(10)     NOT NULL,
    DeviseReference VARCHAR(3)      NOT NULL DEFAULT 'EUR',
    Taux            DECIMAL(18,2)   NOT NULL,
    DateHeure       DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,
    Volume24h       DECIMAL(18,2)   NOT NULL DEFAULT 0.00,
    Variation24h    DECIMAL(8,2)    NOT NULL DEFAULT 0.00
);

-- ============================================
-- TABLE : CartesBancaires
-- ============================================
CREATE TABLE CartesBancaires (
    Id              INT             PRIMARY KEY AUTO_INCREMENT,
    Numero          VARCHAR(16)     NOT NULL,
    TitulaireNom    VARCHAR(100)    NOT NULL,
    DateExpiration  DATETIME        NOT NULL,
    CVV             VARCHAR(3)      NOT NULL,
    Type            INT             NOT NULL DEFAULT 0,
    EstActive       TINYINT(1)      NOT NULL DEFAULT 1,
    DateCreation    DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CompteId        INT             NOT NULL,
    UtilisateurId   INT             NOT NULL,

    CONSTRAINT FK_CartesBancaires_Comptes
        FOREIGN KEY (CompteId) REFERENCES CompteBancaires(Id)
        ON DELETE CASCADE,

    CONSTRAINT FK_CartesBancaires_Utilisateurs
        FOREIGN KEY (UtilisateurId) REFERENCES Utilisateurs(Id)
        ON DELETE CASCADE
);

-- ============================================
-- INDEX
-- ============================================
CREATE INDEX IX_CompteBancaires_UtilisateurId ON CompteBancaires(UtilisateurId);
CREATE INDEX IX_Transactions_UtilisateurId ON Transactions(UtilisateurId);
CREATE INDEX IX_Transactions_DateTransaction ON Transactions(DateTransaction DESC);
CREATE INDEX IX_Transactions_Type ON Transactions(Type);
CREATE INDEX IX_Cours_Cryptomonnaie ON Cours(Cryptomonnaie);
CREATE INDEX IX_Cours_DateHeure ON Cours(DateHeure DESC);

-- ============================================
-- DONNÉES DE TEST
-- ============================================

-- Utilisateur test (mot de passe : password123, hashé en SHA256)
INSERT INTO Utilisateurs (Nom, Prenom, Email, MotDePasse, Telephone, DateCreation, EstActif)
VALUES ('Dupont', 'Jean', 'jean.dupont@email.com', 
        'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 
        '0612345678', NOW(), 1);

-- Comptes bancaires (Type: 0=Courant, 1=Epargne, 2=Entreprise)
INSERT INTO CompteBancaires (IBAN, Type, Solde, Devise, DateOuverture, EstActif, UtilisateurId)
VALUES 
    ('FR7630001007941234567890185', 0, 2500.00, 'EUR', NOW(), 1, 1),
    ('FR7630001007949876543210142', 1, 5000.00, 'EUR', NOW(), 1, 1);

-- Portefeuille crypto
INSERT INTO PortefeuillesCrypto (SoldeBTC, SoldeETH, SoldeUSDT, SoldeBNB, DateCreation, DerniereMiseAJour, UtilisateurId)
VALUES (0.05000000, 0.50000000, 100.00000000, 2.00000000, NOW(), NOW(), 1);

-- Borne de test
INSERT INTO Bornes (Code, Localisation, Adresse, EstActive, DateInstallation)
VALUES ('BORNE-001', 'Paris Centre', '1 Rue de Rivoli, 75001 Paris', 1, NOW());

-- Transactions exemples
INSERT INTO Transactions (Type, Montant, Devise, DateTransaction, Statut, Description, CompteSource, CompteDestination, UtilisateurId)
VALUES 
    (1, 500.00, 'EUR', DATE_SUB(NOW(), INTERVAL 5 DAY), 1, 'Dépôt initial', NULL, 'FR7630001007941234567890185', 1),
    (0, 150.00, 'EUR', DATE_SUB(NOW(), INTERVAL 3 DAY), 1, 'Virement épargne', 'FR7630001007941234567890185', 'FR7630001007949876543210142', 1),
    (3, 1000.00, 'EUR', DATE_SUB(NOW(), INTERVAL 1 DAY), 1, 'Achat Bitcoin', 'FR7630001007941234567890185', NULL, 1);

-- Cours crypto initiaux
INSERT INTO Cours (Cryptomonnaie, DeviseReference, Taux, DateHeure, Volume24h, Variation24h)
VALUES 
    ('BTC', 'EUR', 50000.00, NOW(), 30000000000.00, 2.50),
    ('ETH', 'EUR', 2500.00, NOW(), 15000000000.00, 1.80),
    ('USDT', 'EUR', 0.92, NOW(), 50000000000.00, 0.10),
    ('BNB', 'EUR', 350.00, NOW(), 2000000000.00, -1.20);

-- ============================================
-- FIN DU SCRIPT
-- ============================================
