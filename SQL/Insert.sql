DELETE FROM administrateur;
DELETE FROM seance;
DELETE FROM activite;
DELETE FROM categorie;

DELETE FROM inscription;


INSERT INTO administrateur (nom_utilisateur, mot_de_passe) VALUES
('admin', SHA2('Admin123!', 256)),
('gestionnaire', SHA2('Gestion123!', 256));

INSERT INTO adherent (nom, prenom, adresse, date_naissance) VALUES
('Tremblay', 'Jean', '125 rue des Érables, Trois-Rivières', '1995-04-12'),
('Gagnon', 'Marie', '48 rue Notre-Dame, Trois-Rivières', '1988-09-23'),
('Roy', 'Alexandre', '215 boulevard des Forges, Trois-Rivières', '2001-02-15'),
('Cote', 'Sophie', '32 rue Laviolette, Trois-Rivières', '1992-07-08'),
('Bouchard', 'Thomas', '89 rue Sainte-Cécile, Trois-Rivières', '1985-11-30'),
('Gauthier', 'Camille', '156 rue Royale, Trois-Rivières', '1999-05-19'),
('Morin', 'Gabriel', '72 rue Saint-Paul, Trois-Rivières', '1990-12-03'),
('Lavoie', 'Emma', '310 boulevard Thibeau, Trois-Rivières', '2003-08-21'),
('Fortin', 'Samuel', '14 rue des Pins, Trois-Rivières', '1997-01-17'),
('Levesque', 'Chloe', '201 rue Barkoff, Trois-Rivières', '1983-06-25');

INSERT INTO categorie (nom_categorie) VALUES
('Sports'),
('Arts et culture'),
('Plein air'),
('Musique'),
('Danse'),
('Conditionnement physique'),
('Loisirs créatifs'),
('Activités aquatiques');

INSERT INTO activite
(nom_activite, cout_organisation, prix_vente, id_categorie, url_img_activite)
VALUES
('Yoga', 150.00, 15.00, 6, 'https://images.unsplash.com/photo-1544367567-0f2fcb009e0b'),
('Natation', 300.00, 20.00, 8, 'https://images.unsplash.com/photo-1530549387789-4c1017266635'),
('Soccer', 250.00, 12.00, 1, 'https://images.unsplash.com/photo-1574629810360-7efbbe195018'),
('Peinture', 100.00, 18.00, 2, 'https://images.unsplash.com/photo-1513364776144-60967b0f800f'),
('Randonnée pédestre', 175.00, 10.00, 3, 'https://images.unsplash.com/photo-1551632811-561732d1e306'),
('Danse latine', 200.00, 15.00, 5, 'https://images.unsplash.com/photo-1504609813442-a8924e83f76e'),
('Guitare', 225.00, 25.00, 4, 'https://images.unsplash.com/photo-1510915361894-db8b60106cb1'),
('Basketball', 275.00, 12.00, 1, 'https://images.unsplash.com/photo-1546519638-68e109498ffc'),
('Photographie', 125.00, 20.00, 7, 'https://images.unsplash.com/photo-1452587925148-ce544e77e70d'),
('Aquaforme', 250.00, 18.00, 8, 'https://images.unsplash.com/photo-1530549387789-4c1017266635');

INSERT INTO seance
(date_seance, heure_debut, heure_fin, places_max, places_occupees, id_activite)
VALUES
('2026-12-01', '09:00:00', '10:00:00', 15, 0, 1),
('2026-12-02', '13:00:00', '14:30:00', 20, 0, 2),
('2026-12-03', '18:00:00', '19:30:00', 12, 0, 3),
('2026-12-04', '10:00:00', '12:00:00', 10, 0, 4),
('2026-12-05', '08:00:00', '11:00:00', 15, 0, 5),
('2026-12-06', '17:00:00', '18:00:00', 20, 0, 6),
('2026-12-07', '14:00:00', '15:30:00', 8, 0, 7),
('2026-12-08', '19:00:00', '20:30:00', 12, 0, 8),
('2026-12-09', '09:00:00', '11:00:00', 10, 0, 9),
('2026-12-10', '16:00:00', '17:00:00', 15, 0, 10);




INSERT INTO inscription (numero_adherent, id_seance, note_appreciation)
VALUES
-- Alexandre : 5 séances
('AR-2001-492', 1, 5),
('AR-2001-492', 2, 4),
('AR-2001-492', 3, 5),
('AR-2001-492', 4, 4),
('AR-2001-492', 5, 5),

-- Camille : 3 séances
('CG-1999-360', 1, 4),
('CG-1999-360', 6, 5),
('CG-1999-360', 7, 4),

-- Chloé : 2 séances
('CL-1983-703', 2, 5),
('CL-1983-703', 8, 4),

-- Emma : 4 séances
('EL-2003-418', 3, 5),
('EL-2003-418', 5, 4),
('EL-2003-418', 6, 5),
('EL-2003-418', 9, 4),

-- Gabriel : 2 séances
('GM-1990-500', 4, 4),
('GM-1990-500', 10, 5),

-- Jean : 3 séances
('JT-1995-027', 1, 5),
('JT-1995-027', 7, 4),
('JT-1995-027', 9, 5),

-- Marie : 1 séance
('MG-1988-914', 8, 5),

-- Sophie : 2 séances
('SC-1992-715', 2, 4),
('SC-1992-715', 10, 5),

-- Samuel : 1 séance
('SF-1997-591', 5, 4),

-- Thomas : 1 séance
('TB-1985-101', 6, 5);
