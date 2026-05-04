# FULBANK - Application Bancaire et Crypto

Application Windows Forms en C# (.NET 8.0) pour la gestion de comptes bancaires et de portefeuille crypto.

## 🚀 Fonctionnalités

### Authentification
- **Connexion** avec email et mot de passe
- **Inscription** de nouveaux utilisateurs avec validation des données
- Session sécurisée avec hashage SHA256 des mots de passe

### Opérations Bancaires Traditionnelles
- **Consultation de comptes** : Comptes courant, épargne, entreprise
- **Virements** entre comptes ou vers des comptes externes (IBAN)
- **Dépôts** d'argent sur un compte
- **Retraits** d'argent depuis un compte
- **Historique des transactions** avec statuts (validée, en attente, rejetée)

### Opérations Crypto
- **Portefeuille multi-crypto** : BTC, ETH, USDT, BNB
- **Achat de crypto** avec EUR depuis un compte bancaire
- **Vente de crypto** vers EUR sur un compte bancaire
- **Échange entre cryptos** (ex: BTC → ETH)
- **Consultation des cours** en temps réel avec variations 24h

### Interface Utilisateur
- **Dashboard principal** avec vue d'ensemble :
  - Liste des comptes bancaires avec soldes
  - Portefeuille crypto avec valeurs en EUR
  - Historique des 10 dernières transactions
  - Horloge en temps réel
- **Design cohérent** : Couleurs FULBANK (#224399 bleu foncé, #80c2ec bleu clair)
- **Formulaires intuitifs** pour chaque opération
- **Formulaires intuitifs** pour chaque opération

## Diagramme de Cas d'Usage

```mermaid
graph LR
Client["Client Bancaire"]
Admin["Administrateur"]

UC1["S'inscrire"]
UC2["Se connecter"]
UC3["Consulter solde total"]
UC4["Voir tableau de bord"]
UC5["Faire un virement"]
UC6["Effectuer dépôt/retrait"]
UC7["Voir historique transactions"]
UC8["Consulter cours crypto"]
UC9["Acheter crypto"]
UC10["Vendre crypto"]
UC11["Échanger crypto"]
UC12["Gérer portefeuille crypto"]
UC13["Commander carte bancaire"]
UC14["Consulter bornes ATM"]
UC15["Télécharger relevé"]

UC16["Gérer cours de crypto"]
UC17["Gérer utilisateurs"]
UC18["Consulter rapports"]
UC19["Gérer bornes ATM"]

Client --> UC1
Client --> UC2
Client --> UC3
Client --> UC4
Client --> UC5
Client --> UC6
Client --> UC7
Client --> UC8
Client --> UC9
Client --> UC10
Client --> UC11
Client --> UC12
Client --> UC13
Client --> UC14
Client --> UC15

UC16 --> Admin
UC17 --> Admin
UC18 --> Admin
UC19 --> Admin

UC4 -.-> UC3
UC9 -.-> UC3
UC10 -.-> UC3
UC5 -.-> UC3
UC6 -.-> UC3
UC11 -.-> UC3
```
## 🗄️ Schéma UML de la Base de Données

```mermaid
classDiagram
    class Utilisateurs {
        -int Id [PK]
        -string Nom
        -string Prenom
        -string Email [UNIQUE]
        -string MotDePasse
        -string Telephone
        -datetime DateCreation
        -datetime DerniereConnexion
        -boolean EstActif
    }

    class CompteBancaires {
        -int Id [PK]
        -string IBAN [UNIQUE]
        -string BIC
        -int Type
        -decimal Solde
        -string Devise
        -datetime DateOuverture
        -boolean EstActif
        -int UtilisateurId [FK]
    }

    class PortefeuillesCrypto {
        -int Id [PK]
        -decimal SoldeBTC
        -decimal SoldeETH
        -decimal SoldeUSDT
        -decimal SoldeBNB
        -datetime DateCreation
        -datetime DerniereMiseAJour
        -int UtilisateurId [FK UNIQUE]
    }

    class Transactions {
        -int Id [PK]
        -int Type
        -decimal Montant
        -string Devise
        -datetime DateTransaction
        -int Statut
        -string Description
        -string CompteSource
        -string CompteDestination
        -string CryptomonnaieSource
        -string CryptomonnaieDestination
        -decimal TauxChange
        -int UtilisateurId [FK]
        -int BorneId [FK]
    }

    class Bornes {
        -int Id [PK]
        -string Code [UNIQUE]
        -string Localisation
        -string Adresse
        -boolean EstActive
        -datetime DateInstallation
        -datetime DerniereMaintenance
    }

    class Cours {
        -int Id [PK]
        -string Cryptomonnaie
        -string DeviseReference
        -decimal Taux
        -datetime DateHeure
        -decimal Volume24h
        -decimal Variation24h
    }

    Utilisateurs "1" --> "*" CompteBancaires : "possède"
    Utilisateurs "1" --> "1" PortefeuillesCrypto : "gère"
    Utilisateurs "1" --> "*" Transactions : "effectue"
    Bornes "1" --> "*" Transactions : "traite"
    CompteBancaires "0..1" --> "*" Transactions : "accepte"
    Cours "*" --> "*" Transactions : "définit taux"
    Cours "*" --> "*" PortefeuillesCrypto : "value"
```
## 📋 Prérequis

- **.NET 8.0 SDK** ou supérieur
- **Visual Studio 2022** (recommandé) ou VS Code
- **Windows** (application Windows Forms)

## 🛠️ Installation et Exécution

### Depuis Visual Studio 2022
1. Ouvrir le fichier `fulbank.sln`
2. Appuyer sur F5 ou cliquer sur "Démarrer"

### Depuis la ligne de commande
```bash
cd fulbank\fulbank
dotnet run
```

### Compilation
```bash
cd fulbank\fulbank
dotnet build
```

## 👤 Compte de Test

Pour vous connecter, utilisez les identifiants suivants :

- **Email** : `jean.dupont@email.com`
- **Mot de passe** : `password123`

### Données de test préchargées :
- **Compte Courant** : 2 500,00 € (IBAN: FR7612345678901234567890123)
- **Compte Épargne** : 5 000,00 € (IBAN: FR7698765432109876543210987)
- **Portefeuille Crypto** :
  - 0.05 BTC
  - 0.5 ETH
  - 100 USDT
  - 2 BNB

## 📁 Structure du Projet

```
fulbank/
├── Models/                    # Modèles de données
│   ├── Utilisateur.cs        # Utilisateur et authentification
│   ├── CompteBancaire.cs     # Comptes bancaires
│   ├── PortefeuilleCrypto.cs # Portefeuille crypto
│   ├── Transaction.cs        # Transactions
│   ├── Borne.cs             # Bornes/distributeurs
│   └── Cours.cs             # Cours des cryptos
│
├── Services/                  # Logique métier
│   ├── AuthenticationService.cs  # Gestion auth
│   ├── DataService.cs           # Stockage en mémoire
│   ├── BankingService.cs        # Opérations bancaires
│   └── CryptoService.cs         # Opérations crypto
│
├── Forms/                     # Interface utilisateur
│   ├── LoginForm.cs          # Connexion
│   ├── InscriptionForm.cs    # Inscription
│   ├── DashboardForm.cs      # Tableau de bord
│   ├── VirementForm.cs       # Virements
│   ├── DepotRetraitForm.cs   # Dépôts/Retraits
│   ├── AchatCryptoForm.cs    # Achat crypto
│   ├── VenteCryptoForm.cs    # Vente crypto
│   ├── EchangeCryptoForm.cs  # Échange crypto
│   └── CoursForm.cs          # Cours cryptos
│
└── Program.cs                 # Point d'entrée
```

## 🎨 Charte Graphique

- **Couleur primaire** : #224399 (bleu foncé)
- **Couleur secondaire** : #80c2ec (bleu clair)
- **Police** : Open Sans
- **Style** : Moderne et épuré

## 💡 Guide d'Utilisation

### 1. Connexion
- Lancez l'application
- Entrez vos identifiants
- Cliquez sur "Se connecter"

### 2. Effectuer un Virement
- Depuis le Dashboard, cliquez sur "Virement"
- Sélectionnez le compte source
- Entrez l'IBAN de destination
- Saisissez le montant et une description
- Validez

### 3. Acheter des Cryptos
- Cliquez sur "Acheter Crypto"
- Choisissez le compte bancaire source
- Sélectionnez la cryptomonnaie
- Entrez le montant en EUR
- Validez

### 4. Consulter les Cours
- Cliquez sur "Cours"
- Consultez les cours actuels avec variations
- Cliquez sur "Actualiser" pour rafraîchir

### 5. Actualiser les Données
- Cliquez sur "Actualiser" dans le Dashboard
- Toutes les listes seront mises à jour

## 🔒 Sécurité

- Mots de passe hashés avec **SHA256**
- Validation des formulaires
- Vérification des soldes avant transactions
- Gestion des sessions utilisateur

## 📊 Données Techniques

### Types de Comptes Supportés
- Courant
- Épargne
- Entreprise

### Cryptomonnaies Supportées
- **BTC** (Bitcoin)
- **ETH** (Ethereum)
- **USDT** (Tether)
- **BNB** (Binance Coin)

### Types de Transactions
- Virement
- Dépôt
- Retrait
- Achat Crypto
- Vente Crypto
- Échange Crypto

### Statuts de Transaction
- Validée
- En attente
- Rejetée

## 🔧 Technologies Utilisées

- **Framework** : .NET 8.0
- **UI** : Windows Forms
- **Langage** : C# 12
- **Stockage** : En mémoire (simulation)
- **Cryptographie** : SHA256

## 📝 Notes de Développement

### Limitations Actuelles
- Stockage des données **en mémoire uniquement** (réinitialisation à chaque lancement)
- Cours des cryptos **simulés** (pas d'API externe)
- Pas de connexion à une vraie blockchain
- Interface en **français uniquement**

### Améliorations Futures
- Persistance des données (base de données SQL Server ou SQLite)
- Intégration d'API de cours crypto en temps réel
- Authentification multi-facteurs (2FA)
- Génération de relevés PDF
- Application mobile complémentaire
- Notifications push
- Mode sombre

## 📧 Support

Pour toute question ou problème, veuillez consulter la documentation ou contacter l'équipe de développement.

## 📜 Licence

© 2024 FULBANK - Tous droits réservés

---

**Version** : 1.0.0  
**Date de création** : 2024  
**Développé pour** : Visual Studio 2022, .NET 8.0
