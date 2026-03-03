-- ============================================
-- FULBANK - Script de création de la base de données
-- Base : SQL Server / MySQL / MariaDB
-- Date : 02/03/2026
-- ============================================

-- Créer la base de données (décommenter si nécessaire)
-- CREATE DATABASE fulbank;
-- USE fulbank;

-- ============================================
-- TABLE : Utilisateurs
-- ============================================
CREATE TABLE Utilisateurs (
    Id              INT             PRIMARY KEY IDENTITY(1,1),
    Nom             NVARCHAR(100)   NOT NULL,
    Prenom          NVARCHAR(100)   NOT NULL,
    Email           NVARCHAR(255)   NOT NULL UNIQUE,
    MotDePasse      NVARCHAR(255)   NOT NULL,  -- Stocké en SHA256
    Telephone       NVARCHAR(20)    NOT NULL DEFAULT '',
    DateCreation    DATETIME2       NOT NULL DEFAULT GETDATE(),
    DerniereConnexion DATETIME2     NULL,
    EstActif        BIT             NOT NULL DEFAULT 1
);

-- ============================================
-- TABLE : CompteBancaires
-- ============================================
CREATE TABLE CompteBancaires (
    Id              INT             PRIMARY KEY IDENTITY(1,1),
    IBAN            NVARCHAR(34)    NOT NULL UNIQUE,
    BIC             NVARCHAR(11)    NOT NULL,
    Type            INT             NOT NULL DEFAULT 0,  -- 0=Courant, 1=Epargne, 2=Entreprise
    Solde           DECIMAL(18,2)   NOT NULL DEFAULT 0.00,
    Devise          NVARCHAR(3)     NOT NULL DEFAULT 'EUR',
    DateOuverture   DATETIME2       NOT NULL DEFAULT GETDATE(),
    EstActif        BIT             NOT NULL DEFAULT 1,
    UtilisateurId   INT             NOT NULL,

    CONSTRAINT FK_CompteBancaires_Utilisateurs 
        FOREIGN KEY (UtilisateurId) REFERENCES Utilisateurs(Id)
        ON DELETE CASCADE
);

-- ============================================
-- TABLE : PortefeuillesCrypto
-- ============================================
CREATE TABLE PortefeuillesCrypto (
    Id                  INT             PRIMARY KEY IDENTITY(1,1),
    SoldeBTC            DECIMAL(18,8)   NOT NULL DEFAULT 0.00000000,
    SoldeETH            DECIMAL(18,8)   NOT NULL DEFAULT 0.00000000,
    SoldeUSDT           DECIMAL(18,8)   NOT NULL DEFAULT 0.00000000,
    SoldeBNB            DECIMAL(18,8)   NOT NULL DEFAULT 0.00000000,
    DateCreation        DATETIME2       NOT NULL DEFAULT GETDATE(),
    DerniereMiseAJour   DATETIME2       NOT NULL DEFAULT GETDATE(),
    UtilisateurId       INT             NOT NULL UNIQUE,

    CONSTRAINT FK_PortefeuillesCrypto_Utilisateurs 
        FOREIGN KEY (UtilisateurId) REFERENCES Utilisateurs(Id)
        ON DELETE CASCADE
);

-- ============================================
-- TABLE : Bornes
-- ============================================
CREATE TABLE Bornes (
    Id                  INT             PRIMARY KEY IDENTITY(1,1),
    Code                NVARCHAR(20)    NOT NULL UNIQUE,
    Localisation        NVARCHAR(200)   NOT NULL,
    Adresse             NVARCHAR(300)   NOT NULL,
    EstActive           BIT             NOT NULL DEFAULT 1,
    DateInstallation    DATETIME2       NOT NULL DEFAULT GETDATE(),
    DerniereMaintenance DATETIME2       NULL
);

-- ============================================
-- TABLE : Transactions
-- ============================================
CREATE TABLE Transactions (
    Id                          INT             PRIMARY KEY IDENTITY(1,1),
    Type                        INT             NOT NULL,  -- 0=Virement, 1=Depot, 2=Retrait, 3=AchatCrypto, 4=VenteCrypto, 5=EchangeCrypto
    Montant                     DECIMAL(18,2)   NOT NULL,
    Devise                      NVARCHAR(10)    NOT NULL DEFAULT 'EUR',
    DateTransaction             DATETIME2       NOT NULL DEFAULT GETDATE(),
    Statut                      INT             NOT NULL DEFAULT 0,  -- 0=EnAttente, 1=Validee, 2=Rejetee, 3=Annulee
    Description                 NVARCHAR(500)   NULL,
    CompteSource                NVARCHAR(34)    NULL,
    CompteDestination           NVARCHAR(34)    NULL,
    CryptomonnaieSource         NVARCHAR(10)    NULL,
    CryptomonnaieDestination    NVARCHAR(10)    NULL,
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
    Id              INT             PRIMARY KEY IDENTITY(1,1),
    Cryptomonnaie   NVARCHAR(10)    NOT NULL,
    DeviseReference NVARCHAR(3)     NOT NULL DEFAULT 'EUR',
    Taux            DECIMAL(18,2)   NOT NULL,
    DateHeure       DATETIME2       NOT NULL DEFAULT GETDATE(),
    Volume24h       DECIMAL(18,2)   NOT NULL DEFAULT 0.00,
    Variation24h    DECIMAL(8,2)    NOT NULL DEFAULT 0.00
);

-- ============================================
-- INDEX pour améliorer les performances
-- ============================================
CREATE INDEX IX_CompteBancaires_UtilisateurId ON CompteBancaires(UtilisateurId);
CREATE INDEX IX_Transactions_UtilisateurId ON Transactions(UtilisateurId);
CREATE INDEX IX_Transactions_DateTransaction ON Transactions(DateTransaction DESC);
CREATE INDEX IX_Transactions_Type ON Transactions(Type);
CREATE INDEX IX_Cours_Cryptomonnaie ON Cours(Cryptomonnaie);
CREATE INDEX IX_Cours_DateHeure ON Cours(DateHeure DESC);
CREATE INDEX IX_Utilisateurs_Email ON Utilisateurs(Email);

-- ============================================
-- DONNÉES DE TEST
-- ============================================

-- Utilisateur test (mot de passe : password123, hashé en SHA256)
INSERT INTO Utilisateurs (Nom, Prenom, Email, MotDePasse, Telephone, DateCreation, EstActif)
VALUES ('Dupont', 'Jean', 'jean.dupont@email.com', 
        'EF92B778BAFE771E89245B89ECBC08A44A4E166C06659911881F383D4473E94F', 
        '0612345678', GETDATE(), 1);

-- Comptes bancaires
INSERT INTO CompteBancaires (IBAN, BIC, Type, Solde, Devise, DateOuverture, EstActif, UtilisateurId)
VALUES 
    ('FR7630001007941234567890185', 'BNPAFRPPXXX', 0, 2500.00, 'EUR', GETDATE(), 1, 1),
    ('FR7630001007949876543210142', 'BNPAFRPPXXX', 1, 5000.00, 'EUR', GETDATE(), 1, 1);

-- Portefeuille crypto
INSERT INTO PortefeuillesCrypto (SoldeBTC, SoldeETH, SoldeUSDT, SoldeBNB, DateCreation, DerniereMiseAJour, UtilisateurId)
VALUES (0.05000000, 0.50000000, 100.00000000, 2.00000000, GETDATE(), GETDATE(), 1);

-- Borne de test
INSERT INTO Bornes (Code, Localisation, Adresse, EstActive, DateInstallation)
VALUES ('BORNE-001', 'Paris Centre', '1 Rue de Rivoli, 75001 Paris', 1, GETDATE());

-- Transactions exemples
INSERT INTO Transactions (Type, Montant, Devise, DateTransaction, Statut, Description, CompteSource, CompteDestination, UtilisateurId)
VALUES 
    (1, 500.00, 'EUR', DATEADD(DAY, -5, GETDATE()), 1, 'Dépôt initial', NULL, 'FR7630001007941234567890185', 1),
    (0, 150.00, 'EUR', DATEADD(DAY, -3, GETDATE()), 1, 'Virement épargne', 'FR7630001007941234567890185', 'FR7630001007949876543210142', 1),
    (3, 1000.00, 'EUR', DATEADD(DAY, -1, GETDATE()), 1, 'Achat Bitcoin', 'FR7630001007941234567890185', NULL, 1);

-- Cours crypto initiaux
INSERT INTO Cours (Cryptomonnaie, DeviseReference, Taux, DateHeure, Volume24h, Variation24h)
VALUES 
    ('BTC', 'EUR', 50000.00, GETDATE(), 30000000000.00, 2.50),
    ('ETH', 'EUR', 2500.00, GETDATE(), 15000000000.00, 1.80),
    ('USDT', 'EUR', 0.92, GETDATE(), 50000000000.00, 0.10),
    ('BNB', 'EUR', 350.00, GETDATE(), 2000000000.00, -1.20);

-- ============================================
-- FIN DU SCRIPT
-- ============================================
