# 🏦 FULBANK - Gestion Bancaire et Crypto-Monnaies

Bienvenue ! **FulBank** est une application bancaire simple pour gérer votre argent et vos crypto-monnaies sur votre ordinateur Windows.

---

## 📱 Qu'est-ce que FulBank ?

FulBank vous permet de :
- ✅ Créer des comptes bancaires (courant, épargne, entreprise)
- ✅ Faire des virements d'argent entre vos comptes
- ✅ Ajouter ou retirer de l'argent de vos comptes
- ✅ Acheter, vendre ou échanger des crypto-monnaies (Bitcoin, Ethereum, etc.)
- ✅ Voir votre portefeuille complet en un coup d'œil
- ✅ Consulter l'historique de toutes vos opérations
- ✅ Commander une carte bancaire
- ✅ Localiser les distributeurs ATM

**C'est comme votre banque en ligne, mais stockée sur votre ordinateur personnellement.**

---

## ⚡ Installation Rapide (pour les impatients)

Si vous connaissez déjà l'informatique, voici les étapes :

1. **Télécharger** le projet : `git clone https://github.com/i2sbl/FulBank.git`
2. **Installer** .NET 8.0 SDK si absent
3. **Configurer** la base de données MariaDB/MySQL
4. **Lancer** : `dotnet run` dans le dossier `fulbank/fulbank`

---

## 🖥️ Installation DÉTAILLÉE (pour débutants)

### ÉTAPE 1 : Préparer l'ordinateur

Votre ordinateur a besoin de deux logiciels :
- **.NET 8.0** : le "moteur" qui fait tourner FulBank
- **MariaDB** : la base de données où se sauvegarde tout

#### **Étape 1a : Installer .NET 8.0**

1. **Ouvrez votre navigateur** (Chrome, Edge, Firefox, etc.)
2. **Allez sur** : https://dotnet.microsoft.com/download/dotnet/8.0
3. **Cliquez sur** le gros bouton bleu `Download .NET SDK 8.0` (le plus grand)
4. **Un fichier commence à télécharger** (patience, c'est environ 200 MB)
5. **Une fois téléchargé**, double-cliquez sur le fichier `.exe` pour lancer l'installation
6. **Confirmez** les messages d'installation (cliquer sur "Oui" ou "Next")
7. **Redémarrez votre ordinateur** quand c'est demandé

**Pour vérifier que c'est installé :**
- Appuyez sur les touches `Windows + R`
- Tapez : `cmd`
- Tapez : `dotnet --version`
- Si vous voyez un numéro (comme "8.0.1"), c'est bon ! ✅

#### **Étape 1b : Installer MariaDB**

MariaDB est le "classeur" où vos données se sauvegardent.

1. **Allez sur** : https://mariadb.com/downloads/
2. **Téléchargez** la version MariaDB 10.6 (la version stable)
3. **Double-cliquez** sur le fichier téléchargé
4. **Suivez l'installation** en cliquant "Suivant" partout
5. **À la question "Enable access from remote machines"** : décochez-le
6. **Mot de passe root** : notez bien ce que vous écrivez (par défaut : `root`)
7. **Terminez l'installation**

---

### ÉTAPE 2 : Télécharger FulBank

#### **Option A : Avec les connaissances Git**

Si vous avez Git d'installé :

```
git clone https://github.com/i2sbl/FulBank.git
cd FulBank
```

#### **Option B : Télécharger directement (plus simple)**

1. **Allez sur** : https://github.com/i2sbl/FulBank
2. **Cliquez sur** le bouton vert `Code`
3. **Cliquez sur** `Download ZIP`
4. **Le fichier `FulBank-main.zip` se télécharge**
5. **Trouvez le fichier** sur votre ordinateur (généralement dans "Téléchargements")
6. **Clic droit** → `Extraire tout...` 
7. **Un dossier `FulBank-main` apparaît**

---

### ÉTAPE 3 : Configurer la Base de Données

Maintenant il faut "préparer" la base de données.

1. **Ouvrez le Menu Démarrer** (en bas à gauche)
2. **Tapez** : `Command Prompt` (ou `Invite de commandes`)
3. **Appuyez sur Entrée**
4. **Une fenêtre noire s'ouvre** (terminal)

Tapez ces commandes une par une (en appuyant sur Entrée après chaque) :

```bash
cd chemin\vers\FulBank\database
```

**Remplacez `chemin\vers` par votre vrai dossier** (par exemple : `C:\Users\VotreNom\Downloads\FulBank-main\database`)

Puis tapez :

```bash
mysql -u root -p < fulbank_schema.sql
```

**Il demandera votre mot de passe MariaDB** → tapez ce que vous avez écrit lors de l'installation

```bash
mysql -u root -p < fulbank_mariadb.sql
```

**Voilà ! Votre base de données est prête.** ✅

---

### ÉTAPE 4 : Lancer FulBank

1. **Ouvrez l'Explorateur de fichiers** (fichier qui regarde une dossier)
2. **Naviguez jusqu'au dossier FulBank**
3. **Ouvrez le dossier** `fulbank`
4. **Double-cliquez sur** `fulbank.sln` 

**Visual Studio devrait ouvrir.** C'est le "studio" pour coder.

5. **En haut à gauche**, cherchez un bouton vert avec un triangle ▶ (ou écrit "Démarrer")
6. **Cliquez dessus**

**L'application FulBank s'ouvre !** 🎉

---

### ÉTAPE 4 (Alternative - sans Visual Studio)

Si Visual Studio est trop lourd, vous pouvez utiliser le terminal :

1. **Ouvrez un terminal** comme avant
2. **Naviguez jusqu'au dossier et tapez** :

```bash
cd chemin\vers\FulBank\fulbank\fulbank
dotnet run
```

**L'application démarre après quelques secondes !** ⏳

---

## 🚀 Utilisation Facile

### Créer votre premier compte

1. **Cliquez sur** `S'inscrire`
2. **Remplissez les champs** :
   - Nom
   - Prénom
   - Email (ex: `vous@gmail.com`)
   - Mot de passe (écrivez-le bien !)
   - Téléphone (optionnel)
3. **Cliquez sur** `S'inscrire`
4. **Reconnectez-vous** avec vos identifiants

### Votre Premier Compte Bancaire

1. **Sur le Tableau de Bord**, cliquez sur `Créer un nouveau compte`
2. **Choisissez un type** :
   - Courant = usage quotidien
   - Épargne = mettre de l'argent de côté
   - Entreprise = pour le travail
3. **L'IBAN et BIC sont créés automatiquement** ✅

### Faire un Virement

1. **Cliquez sur `Virement`**
2. **Sélectionnez votre compte source** (celui qui paye)
3. **Entrez le montant** (ex: 100)
4. **Entrez l'IBAN du destinataire** (autre compte ou compte externe)
5. **Cliquez sur `Valider le virement`**

### Acheter de la Crypto

Vous rêvez d'acheter du Bitcoin ? C'est simple !

1. **Cliquez sur `Acheter Crypto`**
2. **Choisissez votre compte bancaire** (celui qui paye)
3. **Sélectionnez la crypto** : BTC, ETH, USDT, ou BNB
4. **Entrez le montant en euros** (ex: 50 EUR)
5. **Le prix se calcule automatiquement** (cours en temps réel)
6. **Cliquez sur `Acheter`**

Votre crypto est dans votre portefeuille ! 💰

### Voir votre Portefeuille

**Sur le Tableau de Bord :**
- Tous vos comptes bancaires avec leurs soldes
- La valeur totale de vos cryptos en euros
- Vos 10 dernières opérations
- L'heure actuelle

---

## 📋 Fonctionnalités Détaillées

### 🏦 Opérations Bancaires
- **Consultation** : Voir tous vos comptes et leurs soldes
- **Virements** : Envoyer de l'argent entre vos comptes
- **Dépôts** : Ajouter de l'argent
- **Retraits** : Retirer de l'argent
- **Historique** : Voir tout ce que vous avez fait
- **Cartes** : Commander une carte bancaire
- **ATM** : Trouver les distributeurs près de chez vous

### 💰 Opérations Crypto (Bitcoin, Ethereum, etc...)
- **Portefeuille** : Voir toutes vos cryptos en un coup d'œil
- **Achat** : Acheter de la crypto avec vos euros
- **Vente** : Revendre votre crypto pour récupérer vos euros
- **Échange** : Transformer du Bitcoin en Ethereum (par exemple)
- **Cours** : Voir le prix de chaque crypto actualisé en temps réel

### 🔒 Sécurité
- Votre mot de passe est **crypté** (personne ne peut le lire)
- Toutes vos opérations sont **sauvegardées**
- Vous êtes **seul** à accéder à vos comptes

---

## 🆘 Problèmes Courants

### "Impossible de se connecter à la base de données"

**Solution :**
1. Vérifiez que **MariaDB est démarré**
2. Allez dans le Menu Démarrer → Services
3. Cherchez "MariaDB" et vérifiez qu'il est "En cours d'exécution"
4. Si ce n'est pas le cas, clic droit → Démarrer

### "L'application ne démarre pas"

**Solution :**
1. Vérifiez que **.NET 8.0 est installé** → `dotnet --version`
2. Fermez et rouvrez l'application
3. Essayez en ligne de commande : `dotnet run`

### "Je n'arrive pas à télécharger le projet"

**Solution :**
Téléchargez le ZIP directement depuis GitHub au lieu d'utiliser Git

### "Mon mot de passe est oublié"

**Solution :**
Créez un nouvel utilisateur avec un nouvel email (il n'y a pas de "Mot de passe oublié")

---

## 📚 Comment Utiliser l'Application - Guide Pas à Pas

### Première Utilisation (Jour 1)

1. **Lancez** FulBank
2. **Cliquez** sur `S'inscrire`
3. **Remplissez vos informations** (nom, prénom, email, mot de passe)
4. **Cliquez** sur `S'inscrire`
5. **Connectez-vous** avec vos identifiants
6. **Crééz un compte bancaire** (Courant)
7. **Explorez le tableau de bord**

### Utilisation Quotidienne

**Pour virer de l'argent :**
1. Accueil → Virement
2. Compte source : votre compte
3. Montant : un chiffre
4. Destinataire : IBAN
5. Valider

**Pour acheter de la crypto :**
1. Accueil → Acheter Crypto
2. Compte à débiter : votre compte
3. Crypto : Bitcoin (ou autre)
4. Montant : 100 EUR
5. Acheter

**Pour voir l'historique :**
Accueil → "Historique des transactions"

---

## 🎓 Concepts Simples Expliqués

**Qu'est-ce qu'un IBAN ?**
C'est l'adresse de votre compte bancaire (ex: FR1234567890ABCDEFGHIJK). De cette façon, les gens savent où vous payer.

**Qu'est-ce qu'une Crypto-Monnaie ?**
C'est de l'argent numérique, comme Bitcoin. Vous ne le tenez pas en main, mais vous pouvez l'échanger contre des euros.

**Qu'est-ce que le Portefeuille ?**
C'est l'endroit où vos cryptos sont stockées. Juste le nom, c'est "portefeuille", rien de physique.

**Qu'est-ce qu'une Transaction ?**
C'est chaque fois que vous faites quelque chose : un virement, un achat, un retrait, etc.

**Qu'est-ce qu'un Statut ?**
C'est l'état de votre transaction :
- ✅ Validée = acceptée, terminée
- ⏳ En attente = en cours de traitement
- ❌ Rejetée = refusée
- 🚫 Annulée = vous avez changé d'avis

---

## 💡 Conseils d'Utilisation

✅ **À FAIRE :**
- Notez votre email et mot de passe quelque part de sûr
- Vérifiez l'IBAN avant de faire un virement
- Consultez l'historique régulièrement
- Gardez votre ordinateur à jour

❌ **À NE PAS FAIRE :**
- Partager votre mot de passe
- Oublier votre mot de passe (il n'y a pas de récupération)
- Faire confiance aux offres douteuses de crypto (escroqueries)
- Laisser quelqu'un d'autre accéder à votre compte

---

## 📞 Besoin d'Aide ?

Si quelque chose ne fonctionne pas :
1. **Fermez l'application** complètement
2. **Redémarrez votre ordinateur**
3. **Réessayez**

Si le problème persiste :
- Visitez : https://github.com/i2sbl/FulBank/issues
- Contactez le créateur de l'application

---

## 🎉 Amusez-vous !

Vous êtes maintenant un banquier virtuel ! Gérez votre argent, achetez du Bitcoin, et explorez le monde des finances. 

**Bienvenue dans l'aventure FulBank !** 🏦💰

---

## 🔧 POUR LES DÉVELOPPEURS

**Cette section est destinée aux développeurs et étudiants en informatique.**

### Diagramme de Cas d'Usage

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

### Points Clés de l'Implémentation

**Architecture en Couches :**
- **Couche Présentation** : Windows Forms avec séparation UI/logique
- **Couche Métier** : Services (Auth, Banking, Crypto)
- **Couche Données** : DataService et DatabaseService

**Sécurité :**
- SHA256 pour hachage des mots de passe
- Validation exhaustive des données entrantes
- Gestion d'exceptions globale
- Contraintes d'intégrité en base de données

**Patterns Utilisés :**
- Service Pattern : Séparation des responsabilités
- Data Access Pattern : Centralisation des requêtes
- Singleton implicite : Gestion de session utilisateur

### Limitations Actuelles
- Stockage des données **en mémoire uniquement** (réinitialisation à chaque lancement)
- Cours des cryptos **récupérés via API CoinGecko** (pas local)
- Pas de connexion à une vraie blockchain
- Interface en **français uniquement**

### Améliorations Futures
- Persistance des données (base de données MariaDB/MySQL)
- Authentification multi-facteurs (2FA)
- Génération de relevés PDF
- Application mobile complémentaire (WPF ou ASP.NET)
- Notifications en temps réel
- Chiffrement des données sensibles
- Mode sombre et clair

### Structure du Code

```
fulbank/
├── Models/                          # Classes métier
│   ├── Utilisateur.cs              # Utilisateur + session
│   ├── CompteBancaire.cs           # Comptes bancaires
│   ├── PortefeuilleCrypto.cs       # Portefeuille crypto
│   ├── Transaction.cs              # Transactions
│   ├── Borne.cs                    # ATM/Bornes
│   ├── CarteBancaire.cs            # Cartes bancaires
│   └── Cours.cs                    # Cours des cryptos
│
├── Services/                        # Logique métier
│   ├── AuthenticationService.cs    # Gestion auth + SHA256
│   ├── BankingService.cs           # Virements, dépôts, retraits
│   ├── CryptoService.cs            # Achat, vente, échange crypto
│   ├── CoinGeckoService.cs         # Récupération cotations
│   ├── DatabaseService.cs          # Requêtes SQL + MariaDB
│   └── DataService.cs              # Gestion session
│
├── Forms/                           # Interfaces utilisateur (Windows Forms)
│   ├── LoginFormModern.cs          # Connexion/Inscription
│   ├── DashboardForm.cs            # Tableau de bord principal
│   ├── VirementForm.cs             # Formulaire virements
│   ├── DepotRetraitForm.cs         # Formulaire dépôts/retraits
│   ├── AchatCryptoForm.cs          # Formulaire achat crypto
│   ├── VenteCryptoForm.cs          # Formulaire vente crypto
│   ├── EchangeCryptoForm.cs        # Formulaire échange crypto
│   ├── CreerCompteForm.cs          # Création compte bancaire
│   ├── CarteForm.cs                # Commande carte bancaire
│   └── CoursForm.cs                # Affichage cotations
│
├── Controls/                        # Composants réutilisables
│   └── ModernControls.cs           # Contrôles stylisés
│
├── Helpers/                         # Utilitaires
│   ├── UITheme.cs                  # Thème graphique (couleurs)
│   ├── CensureHelper.cs            # Validation des données
│   └── ...                         # Autres helpers
│
├── Resources/                       # Ressources (images, icônes)
├── database/                        # Scripts SQL
│   ├── fulbank_schema.sql          # Schéma BD
│   └── fulbank_mariadb.sql         # Données initiales
│
└── Program.cs                       # Point d'entrée
```

---

## 🗄️ Architecture Base de Données

### Relations et Types

**Table Utilisateurs** (1 utilisateur)
- 1 → N CompteBancaires
- 1 ↔ 1 PortefeuilleCrypto
- 1 → N Transactions

**Table CompteBancaires** (1 compte)
- N ← 1 Utilisateurs
- 1 → N Transactions

**Table PortefeuilleCrypto** (1 portefeuille)
- 1 ← 1 Utilisateurs (référence unique)

**Table Transactions** (1 transaction)
- N ← 1 Utilisateurs
- N ← 1 Bornes (nullable)
- Source : CompteSource/CryptoSource
- Destination : CompteDestination/CryptoDestination

---

## ?? Support et Contact

**Avez-vous des questions ?**
- Consultez la documentation dans ce README
- Visitez les Issues GitHub : https://github.com/i2sbl/FulBank/issues
- Regardez le code source bien comment�

**Avez-vous trouv� un bug ?**
- Cr�ez une Issue sur GitHub
- D�crivez le probl�me pr�cis�ment
- Incluez vos �tapes de reproduction

---

## ?? Licence et Utilisation

� 2024 **FULBANK** - Tous droits r�serv�s

Cette application a �t� d�velopp�e � des fins **�ducatives et p�dagogiques** pour la formation BTS SIO (Services Informatiques aux Organisations).

**Conditions d'utilisation :**
- ? � utiliser � titre personnel et p�dagogique
- ? Modifier le code pour vos besoins
- ? Ne pas utiliser commercialement sans permission
- ? Ne pas pr�tendre en �tre l'auteur original

---

## ?? Informations de Version

| �l�ment | D�tail |
|---|---|
| **Version Application** | 1.0.0 |
| **Framework** | .NET 8.0 |
| **C#** | Version 12 |
| **Windows Forms** | Int�gr� � .NET |
| **SGBD** | MariaDB 10.6+ / MySQL 8.0+ |
| **Date de Cr�ation** | Mars 2024 |
| **Plate-forme Cible** | Windows 10/11 (32 & 64 bit) |
| **URL GitHub** | github.com/i2sbl/FulBank |

---

## ?? � propos

FulBank a �t� cr�� comme projet p�dagogique pour d�montrer :
- ? Architecture en couches
- ? Conception orient�e objet
- ? Gestion de base de donn�es
- ? Interface utilisateur desktop
- ? Bonnes pratiques de s�curit�
- ? Patterns de conception logicielle
- ? Int�gration d'API externes

**Objectif :** Fournir une application bancaire r�aliste et compl�te pour l'apprentissage du d�veloppement Windows Forms en C#.

---

**Merci d'utiliser FulBank ! ????**

Pour rester � jour, consultez r�guli�rement le repository GitHub.

*D�velopp� avec ?? pour les �tudiants en informatique*
