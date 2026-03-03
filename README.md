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
