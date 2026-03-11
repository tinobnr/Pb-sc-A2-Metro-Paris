REPLACE INTO Client (idClient, Portefeuille, téléphone, email, nom, prénom, mdp, MontantAchatsCumulés, latitude, longitude) VALUES
(101, 50.00, 601020304, 'jean.dupont@gmail.com', 'Dupont', 'Jean', 'Jean', 30, 48.8566, 2.3522),
(102, 35.00, 611223344, 'sophie.martin@yahoo.fr', 'Martin', 'Sophie', 'Sophie', 37.5, 48.8570, 2.3540),
(103, 80.00, 622334455, 'paul.bernard@gmail.com', 'Bernard', 'Paul', 'Paul', 45, 48.8550, 2.3500),
(104, 60.00, 633445566, 'alice.moreau@hotmail.com', 'Moreau', 'Alice', 'Alice', 29.4, 48.8580, 2.2950),
(105, 40.00, 644556677, 'thomas.dubois@outlook.com', 'Dubois', 'Thomas', 'Thomas', 33.6, 48.8590, 2.3000);


REPLACE INTO Cuisinier (idCuisinier, MenuProposé, téléphone, email, nom, prénom, mdp, latitude, longitude) VALUES
(201, 'Steak-Frites', '0645522358', 'michel.sarran@gmail.com', 'Sarran', 'Michel', 'Michel', 48.8566, 2.3522),
(202, 'Poulet rôti', '0678392745', 'philippe.etchebest@gmail.com', 'Etchebest', 'Philippe', 'Philippe', 48.8619, 2.3344),
(203, 'Sushi', '0632154789', 'jiro.ono@gmail.com', 'Ono', 'Jiro', 'Jiro', 48.8450, 2.2932),
(204, 'Pizza Margherita', '0612345678', 'gino.sorbetto@gmail.com', 'Sorbetto', 'Gino', 'Gino', 48.8738, 2.2950),
(205, 'Burger maison', '0654321987', 'raymond.oliver@gmail.com', 'Oliver', 'Raymond', 'Raymond', 48.8867, 2.3431);


REPLACE INTO Livreur (idLivreur, nom, prénom, mdp, latitude, longitude) VALUES
(1, 'Dupont', 'Jean', 'Jean', 48.8566, 2.3522),
(2, 'Martin', 'Sophie', 'Sophie', 48.8619, 2.3344),
(3, 'Bernard', 'Paul', 'Paul', 48.8450, 2.2932),
(4, 'Moreau', 'Alice', 'Alice', 48.8738, 2.2950),
(5, 'Dubois', 'Thomas', 'Thomas', 48.8867, 2.3431);

-- Peuplement de la table Statistiques
REPLACE INTO Statistiques (idClientEtudié, NombreTotalAchat, DateRequise, MoyennePrix, NbLivraisonParCuisinier, CommandesSelonTemps, MoyenneComptesClients, ListeCommandesClient) VALUES
(101, '15', '2024-02-28 10:00:00', 12.50, '5', 3, '50.00', '2001,2003,2005'),
(102, '10', '2024-02-27 14:30:00', 18.75, '3', 2, '35.00', '2002,2004'),
(103, '8', '2024-02-26 09:15:00', 20.00, '4', 4, '80.00', '2006,2008'),
(104, '12', '2024-02-25 18:45:00', 9.80, '6', 5, '60.00', '2009,2010'),
(105, '5', '2024-02-24 22:10:00', 22.30, '2', 1, '40.00', '2011,2012');

-- Peuplement de la table Plat
REPLACE INTO Plat (idPlat, nom, prix, halal, vegan, NombrePersonne, Ingrédients, BénéficeRéalisé, Gluten, TypePlat, idCuisinier) VALUES
(301, 'Steak-Frites', 10.00, TRUE, FALSE, 1, 'Bœuf, Frites, Sel', 3.00, TRUE, 'Plat principal', 201),
(302, 'Poulet rôti', 12.50, TRUE, FALSE, 1, 'Poulet, Pommes de terre', 4.00, FALSE, 'Plat principal', 202),
(303, 'Sushi saumon', 15.00, FALSE, FALSE, 1, 'Riz, Saumon, Algues', 5.00, FALSE, 'Entrée', 203),
(304, 'Pizza Margherita', 9.80, FALSE, TRUE, 1, 'Tomate, Mozzarella, Basilic', 2.50, TRUE, 'Plat principal', 204),
(305, 'Burger maison', 11.20, FALSE, FALSE, 1, 'Bœuf, Pain, Salade, Tomate', 3.20, TRUE, 'Fast food', 205),
(306, 'Magret de canard', 17.00, FALSE, FALSE, 1, 'Canard, Miel, Épices', 6.00, FALSE, 'Plat principal', 201),
(307, 'Salade César', 8.50, FALSE, FALSE, 1, 'Laitue, Poulet, Parmesan', 2.00, FALSE, 'Entrée', 202),
(308, 'Ramen au porc', 14.00, FALSE, FALSE, 1, 'Nouilles, Porc, Œuf', 4.50, FALSE, 'Plat principal', 203),
(309, 'Lasagnes végétariennes', 10.50, FALSE, TRUE, 1, 'Pâtes, Ricotta, Légumes', 3.00, TRUE, 'Plat principal', 204),
(310, 'Tacos au bœuf', 9.90, TRUE, FALSE, 1, 'Tortilla, Bœuf, Fromage', 2.80, TRUE, 'Fast food', 205),
(311, 'Coq au vin', 16.50, FALSE, FALSE, 1, 'Poulet, Vin rouge, Champignons', 5.50, FALSE, 'Plat principal', 201),
(312, 'Gratin dauphinois', 7.80, FALSE, TRUE, 1, 'Pommes de terre, Crème, Ail', 2.30, TRUE, 'Accompagnement', 202),
(313, 'Sushi thon', 15.00, FALSE, FALSE, 1, 'Riz, Thon, Algues', 5.00, FALSE, 'Entrée', 203),
(314, 'Quiche Lorraine', 9.00, FALSE, FALSE, 1, 'Œufs, Crème, Lardons', 3.00, TRUE, 'Plat principal', 204),
(315, 'Hot Dog', 7.50, FALSE, FALSE, 1, 'Saucisse, Pain, Moutarde', 2.20, TRUE, 'Fast food', 205),
(316, 'Ratatouille', 9.80, FALSE, TRUE, 1, 'Aubergine, Poivrons, Tomates', 2.50, FALSE, 'Accompagnement', 201),
(317, 'Omelette aux champignons', 6.50, FALSE, TRUE, 1, 'Œufs, Champignons, Persil', 1.50, FALSE, 'Petit-déjeuner', 202),
(318, 'Gyoza au porc', 12.00, FALSE, FALSE, 1, 'Pâte, Porc, Ail', 3.80, TRUE, 'Entrée', 203),
(319, 'Tagliatelles au pesto', 11.20, FALSE, TRUE, 1, 'Pâtes, Basilic, Parmesan', 3.00, TRUE, 'Plat principal', 204),
(320, 'Poutine', 9.50, FALSE, FALSE, 1, 'Frites, Fromage, Sauce brune', 2.70, TRUE, 'Fast food', 205),
(321, 'Foie gras poêlé', 18.00, FALSE, FALSE, 1, 'Foie gras, Sel, Poivre', 7.00, FALSE, 'Entrée', 201),
(322, 'Velouté de potimarron', 7.80, FALSE, TRUE, 1, 'Potimarron, Crème, Muscade', 2.50, FALSE, 'Entrée', 202),
(323, 'Tempura crevettes', 14.50, FALSE, FALSE, 1, 'Crevettes, Pâte à frire', 5.20, TRUE, 'Entrée', 203),
(324, 'Pâtes carbonara', 12.00, FALSE, FALSE, 1, 'Pâtes, Lardons, Œufs', 4.00, TRUE, 'Plat principal', 204),
(325, 'Nuggets maison', 8.50, TRUE, FALSE, 1, 'Poulet, Chapelure, Sel', 2.00, TRUE, 'Fast food', 205),
(326, 'Blanquette de veau', 16.00, FALSE, FALSE, 1, 'Veau, Crème, Carottes', 6.50, FALSE, 'Plat principal', 201),
(327, 'Bruschetta tomates', 8.00, FALSE, TRUE, 1, 'Pain, Tomates, Basilic', 2.40, TRUE, 'Entrée', 202),
(328, 'Bœuf bourguignon', 17.50, FALSE, FALSE, 1, 'Bœuf, Vin rouge, Champignons', 6.00, FALSE, 'Plat principal', 203),
(329, 'Soupe miso', 6.50, FALSE, TRUE, 1, 'Miso, Tofu, Algue', 2.00, FALSE, 'Entrée', 204),
(330, 'Chili con carne', 11.00, FALSE, FALSE, 1, 'Bœuf, Haricots rouges, Épices', 3.50, FALSE, 'Plat principal', 205);


-- Peuplement de la table Programme_Fidélité
REPLACE INTO Programme_Fidélité (idProg, StatutClient, idClient, idCuisinier, idClient_1) VALUES
(401, 'Gold', 101, 201, 101),
(402, 'Silver', 102, 202, 102),
(403, 'Bronze', 103, 203, 103),
(404, 'Gold', 104, 204, 104),
(405, 'Silver', 105, 205, 105);



-- Peuplement de la table Commande
REPLACE INTO Commande (idCommande, dateCommande, idClient, idCuisinier, statut, Prix, idLivreur, idPlat) VALUES
(2001, '2024-02-28 12:00:00', 101, 201, 'en cours', 10.00, 1, 301),
(2002, '2024-02-27 13:15:00', 102, 202, 'terminée', 12.50, 2, 307),
(2003, '2024-02-26 17:30:00', 103, 203, 'annulée', 15.00, 3, 308),
(2004, '2024-02-25 10:45:00', 104, 204, 'en cours', 9.80, 4, 309),
(2005, '2024-02-24 19:00:00', 105, 205, 'terminée', 11.20, 5, 310),
(2006, '2024-02-23 18:30:00', 101, 201, 'terminée', 10.00, 1, 311),
(2007, '2024-02-22 14:20:00', 102, 202, 'en cours', 12.50, 2, 312),
(2008, '2024-02-21 20:00:00', 103, 203, 'terminée', 15.00, 3, 313),
(2009, '2024-02-20 11:10:00', 104, 204, 'en cours', 9.80, 4, 314),
(2010, '2024-02-19 17:55:00', 105, 205, 'terminée', 11.20, 5, 315),
(2011, '2024-02-18 13:40:00', 101, 201, 'annulée', 10.00, 1, 316),
(2012, '2024-02-17 16:25:00', 102, 202, 'terminée', 12.50, 2, 317),
(2013, '2024-02-16 15:10:00', 103, 203, 'en cours', 15.00, 3, 318),
(2014, '2024-02-15 12:45:00', 104, 204, 'terminée', 9.80, 4, 319),
(2015, '2024-02-14 19:20:00', 105, 205, 'en cours', 11.20, 5, 320);


REPLACE INTO Propose (idCuisinier, idProg, réduction__en___) VALUES
(201, 401, 10.00),
(202, 402, 5.00),
(203, 403, 3.00),
(204, 404, 12.00),
(205, 405, 7.50);
