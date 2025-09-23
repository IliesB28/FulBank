CREATE TABLE Client(
   id_client VARCHAR(50),
   nom VARCHAR(50),
   prenom VARCHAR(50),
   PRIMARY KEY(id_client)
);

CREATE TABLE Transaction(
   id_transac INT,
   montant INT,
   date_transac DATE,
   compte_src VARCHAR(50),
   compte_dest VARCHAR(50),
   PRIMARY KEY(id_transac)
);

CREATE TABLE Compte(
   n_compte VARCHAR(50),
   p_Word VARCHAR(50),
   Solde CURRENCY NOT NULL,
   date_co DATE,
   id_client VARCHAR(50) NOT NULL,
   PRIMARY KEY(n_compte),
   FOREIGN KEY(id_client) REFERENCES Client(id_client)
);

CREATE TABLE Depot(
   id_transac INT,
   PRIMARY KEY(id_transac),
   FOREIGN KEY(id_transac) REFERENCES Transaction(id_transac)
);

CREATE TABLE Retrait(
   id_transac INT,
   PRIMARY KEY(id_transac),
   FOREIGN KEY(id_transac) REFERENCES Transaction(id_transac)
);

CREATE TABLE Virement(
   id_transac INT,
   PRIMARY KEY(id_transac),
   FOREIGN KEY(id_transac) REFERENCES Transaction(id_transac)
);

CREATE TABLE Cmp_courant(
   n_compte VARCHAR(50),
   plafon INT,
   PRIMARY KEY(n_compte),
   FOREIGN KEY(n_compte) REFERENCES Compte(n_compte)
);

CREATE TABLE Epargne(
   n_compte VARCHAR(50),
   interet INT,
   solde_max INT,
   PRIMARY KEY(n_compte),
   FOREIGN KEY(n_compte) REFERENCES Compte(n_compte)
);

CREATE TABLE Crypto(
   n_compte VARCHAR(50),
   PRIMARY KEY(n_compte),
   FOREIGN KEY(n_compte) REFERENCES Compte(n_compte)
);

CREATE TABLE Compte_ext(
   Rib VARCHAR(50),
   nom_destinataire VARCHAR(50),
   date_envoie VARCHAR(50),
   PRIMARY KEY(Rib)
);

CREATE TABLE Gestion_crypto(
   id_gestion INT,
   nom_crypto VARCHAR(50),
   action_en_cours VARCHAR(50),
   PRIMARY KEY(id_gestion)
);

CREATE TABLE effectue(
   id_transac INT,
   Rib VARCHAR(50),
   PRIMARY KEY(id_transac, Rib),
   FOREIGN KEY(id_transac) REFERENCES Virement(id_transac),
   FOREIGN KEY(Rib) REFERENCES Compte_ext(Rib)
);

CREATE TABLE Asso_4(
   id_transac INT,
   n_compte VARCHAR(50),
   PRIMARY KEY(id_transac, n_compte),
   FOREIGN KEY(id_transac) REFERENCES Transaction(id_transac),
   FOREIGN KEY(n_compte) REFERENCES Compte(n_compte)
);

CREATE TABLE Asso_7(
   n_compte VARCHAR(50),
   id_gestion INT,
   PRIMARY KEY(n_compte, id_gestion),
   FOREIGN KEY(n_compte) REFERENCES Crypto(n_compte),
   FOREIGN KEY(id_gestion) REFERENCES Gestion_crypto(id_gestion)
);
