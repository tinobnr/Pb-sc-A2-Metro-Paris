CREATE DATABASE IF NOT EXISTS LIVINPARIS;
USE LIVINPARIS;
CREATE TABLE IF NOT EXISTS Client(
   idClient INT,
   Portefeuille FLOAT,
   mdp VARCHAR(50),
   téléphone VARCHAR(50),
   email VARCHAR(50),
   nom VARCHAR(50),
   prénom VARCHAR(50),
   MontantAchatsCumulés DECIMAL(15,2),
   latitude DOUBLE,
   longitude DOUBLE,
   PRIMARY KEY(idClient)
);

CREATE TABLE IF NOT EXISTS Cuisinier(
   idCuisinier INT,
   mdp VARCHAR(50),
   MenuProposé VARCHAR(50),
   téléphone VARCHAR(50),
   email VARCHAR(50),
   nom VARCHAR(50),
   prénom VARCHAR(50),
   latitude DOUBLE,
   longitude DOUBLE,
   PRIMARY KEY(idCuisinier)
);


CREATE TABLE IF NOT EXISTS Statistiques(
   idClientEtudié INT,
   NombreTotalAchat VARCHAR(50),
   DateRequise DATETIME,
   MoyennePrix DECIMAL(15,2),
   NbLivraisonParCuisinier TEXT,
   CommandesSelonTemps INT,
   MoyenneComptesClients VARCHAR(50),
   ListeCommandesClient TEXT,
   PRIMARY KEY(idClientEtudié)
);

CREATE TABLE IF NOT EXISTS Plat(
   idPlat INT,
   nom VARCHAR(50),
   prix FLOAT,
   halal BOOL,
   vegan BOOL,
   NombrePersonne INT,
   Ingrédients TEXT,
   BénéficeRéalisé FLOAT,
   Gluten BOOL,
   TypePlat VARCHAR(50),
   idCuisinier INT,
   PRIMARY KEY(idPlat),
   FOREIGN KEY(idCuisinier) REFERENCES Cuisinier(idCuisinier)
);

CREATE TABLE IF NOT EXISTS Livreur(
   idLivreur INT,
   téléphone INT,
   mdp VARCHAR(50),
   email VARCHAR(50),
   nom VARCHAR(50) NOT NULL,
   prénom VARCHAR(50),
   latitude DOUBLE,
   longitude DOUBLE,
   PRIMARY KEY(idLivreur)
);

CREATE TABLE IF NOT EXISTS Programme_Fidélité(
   idProg INT,
   StatutClient VARCHAR(50),
   idClient INT,
   idCuisinier INT,
   idClient_1 INT NOT NULL,
   PRIMARY KEY(idProg),
   UNIQUE(idClient_1),
   FOREIGN KEY(idClient_1) REFERENCES Client(idClient)
);

CREATE TABLE IF NOT EXISTS Commande(
   idCommande INT,
   dateCommande DATETIME,
   statut VARCHAR(50),
   Prix FLOAT,
   idCuisinier INT NOT NULL,
   idLivreur INT NOT NULL,
   idClient INT NOT NULL,
   idPlat INT NOT NULL,
   PRIMARY KEY(idCommande),
   FOREIGN KEY(idCuisinier) REFERENCES Cuisinier(idCuisinier),
   FOREIGN KEY(idLivreur) REFERENCES Livreur(idLivreur),
   FOREIGN KEY(idClient) REFERENCES Client(idClient),
   FOREIGN KEY(idPlat) REFERENCES Plat(idPlat)
);



CREATE TABLE IF NOT EXISTS Propose(
   idCuisinier INT,
   idProg INT,
   réduction__en___ DECIMAL(15,2),
   PRIMARY KEY(idCuisinier, idProg),
   FOREIGN KEY(idCuisinier) REFERENCES Cuisinier(idCuisinier),
   FOREIGN KEY(idProg) REFERENCES Programme_Fidélité(idProg)
);
CREATE TABLE IF NOT EXISTS station_metro (
    id SERIAL PRIMARY KEY,
    nom VARCHAR(100) NOT NULL,
    latitude DECIMAL(9,6) NOT NULL,
    longitude DECIMAL(9,6) NOT NULL
);
SELECT * FROM Plat;
-- drop database livinparis