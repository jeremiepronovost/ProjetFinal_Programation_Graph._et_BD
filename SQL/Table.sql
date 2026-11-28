
 DROP TABLE IF EXISTS inscription;
 DROP TABLE IF EXISTS seance;
 DROP TABLE IF EXISTS activite;
 DROP TABLE IF EXISTS adherent;
 DROP TABLE IF EXISTS categorie;

 DROP TABLE IF EXISTS administrateur;

CREATE TABLE administrateur (
    id_administrateur INT AUTO_INCREMENT PRIMARY KEY,
    nom_utilisateur VARCHAR(50) NOT NULL UNIQUE,
    mot_de_passe VARCHAR(255) NOT NULL
);

CREATE TABLE adherent (
    numero_adherent VARCHAR(20) PRIMARY KEY ,
    nom varchar(50) NOT NULL ,
    prenom varchar(50) NOT NULL ,
    adresse varchar(255),
    date_naissance Date NOT NULL,
    age Int
);

CREATE TABLE categorie (
    id_categorie INT AUTO_INCREMENT PRIMARY KEY ,
    nom_categorie 	VARCHAR(100) NOT NULL
);

CREATE TABLE activite (
    id_activite INT AUTO_INCREMENT PRIMARY KEY,
    nom_activite VARCHAR(100) NOT NULL,
    cout_organisation DOUBLE NOT NULL,
    prix_vente DOUBLE NOT NULL,
    id_categorie INT NOT NULL,
    url_img_activite varchar(1000),
    FOREIGN KEY (id_categorie) REFERENCES categorie(id_categorie)
);

CREATE TABLE seance (
    id_seance INT AUTO_INCREMENT PRIMARY KEY,
    date_seance DATE NOT NULL,
    heure_debut TIME NOT NULL,
    heure_fin TIME NOT NULL,
    places_max INT NOT NULL,
    places_occupees INT NOT NULL,
    id_activite INT NOT NULL,
    FOREIGN KEY (id_activite) REFERENCES activite(id_activite)
);

CREATE TABLE inscription (
    numero_adherent VARCHAR(20),
    id_seance INT,
    note_appreciation INT,
    PRIMARY KEY (numero_adherent, id_seance),
    FOREIGN KEY (numero_adherent) REFERENCES adherent(numero_adherent),
    FOREIGN KEY (id_seance) REFERENCES seance(id_seance)
);

