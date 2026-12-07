


DROP procedure IF EXISTS liste_activites_note_moyenne;
DELIMITER //
CREATE procedure liste_activites_note_moyenne()
BEGIN
SELECT a.id_activite, a.nom_activite, a.cout_organisation, a.prix_vente,
       a.id_categorie, a.url_img_activite, c.nom_categorie,
       ROUND(AVG(i.note_appreciation), 2) AS moyenne_notes
FROM activite a
INNER JOIN categorie c ON a.id_categorie = c.id_categorie
LEFT JOIN seance s ON a.id_activite = s.id_activite
LEFT JOIN inscription i ON s.id_seance = i.id_seance
GROUP BY a.id_activite, c.nom_categorie;
END//
DELIMITER ;

select * from seance;

DROP PROCEDURE IF EXISTS Affiche_seance_adherent;

DELIMITER //

CREATE PROCEDURE Affiche_seance_adherent(IN numero VARCHAR(11))
BEGIN
    SELECT
        a.id_activite,
        a.nom_activite,
        s.date_seance,
        s.heure_debut,
        s.heure_fin,
        s.places_max,
        s.places_occupees,
        a.prix_vente,
        a.url_img_activite,
        c.nom_categorie,
        ROUND(AVG(i.note_appreciation), 2) AS moyenne_notes

    FROM inscription i
        LEFT JOIN seance s
            ON s.id_seance = i.id_seance
        LEFT JOIN activite a
            ON s.id_activite = a.id_activite
        LEFT JOIN categorie c
            ON a.id_categorie = c.id_categorie

    WHERE i.numero_adherent = numero

    GROUP BY
        a.id_activite,
        a.nom_activite,
        s.id_seance,
        s.date_seance,
        s.heure_debut,
        s.heure_fin,
        s.places_max,
        s.places_occupees,
        a.prix_vente,
        a.url_img_activite,
        c.nom_categorie;

END//

DELIMITER ;

CALL Affiche_seance_adherent('AR-2001-492');

-- Cette procédure récupère les adhérents inscrits à une séance ainsi que leurs notes d'appréciation.

DELIMITER //

CREATE PROCEDURE p_participants_seance( IN pIdSeance INT)
BEGIN
    -- Vérifier que la séance existe.
    IF NOT EXISTS (
        SELECT 1
        FROM seance
        WHERE id_seance = pIdSeance
    ) THEN

        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Cette séance est inexistante.';
    END IF;

    -- Récupérer les informations des participants ainsi que leurs notes d'appréciation.

    SELECT a.numero_adherent, a.nom, a.prenom, i.note_appreciation
    FROM adherent a
    INNER JOIN inscription i
        ON a.numero_adherent = i.numero_adherent
    WHERE i.id_seance = pIdSeance
    ORDER BY a.nom, a.prenom;

END//

DELIMITER ;


-- Cette procédure permet de supprimer une séance. La suppression est interdite si des adhérents
-- sont encore inscrits à cette séance.
DELIMITER //

CREATE PROCEDURE p_supprimer_seance(IN pIdSeance INT)
BEGIN
    -- Vérifier que la séance existe.
    IF NOT EXISTS (
        SELECT 1
        FROM seance
        WHERE id_seance = pIdSeance
    ) THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Cette séance est inexistante.';
    END IF;

    -- Vérifier si des adhérents sont inscrits à la séance.
    IF EXISTS (
        SELECT 1
        FROM inscription
        WHERE id_seance = pIdSeance
    ) THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT =
            'Impossible de supprimer une séance contenant des participants.';
    END IF;

    -- Supprimer la séance si elle ne contient aucune inscription.
    DELETE FROM seance
    WHERE id_seance = pIdSeance
    AND NOT EXISTS (
        SELECT 1
        FROM inscription
        WHERE id_seance = pIdSeance
    );

    -- Vérifier que la suppression a bien été effectuée.
    IF ROW_COUNT() = 0 THEN

        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'La suppression de la séance a échoué.';

    END IF;

END//

DELIMITER ;

-- Cette procédure permet d'ajouter un administrateur, de hacher son mot de passe et d'empêcher les doublons de noms d'utilisateur.

DELIMITER //

CREATE PROCEDURE p_ajout_administrateur( IN pNomUtilisateur VARCHAR(255), IN pMotDePasse VARCHAR(255))
BEGIN
    -- Vérifier que le nom d'utilisateur est renseigné.
    IF pNomUtilisateur IS NULL OR TRIM(pNomUtilisateur) = '' THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Le nom d’utilisateur est obligatoire.';
    END IF;

    -- Vérifier que le mot de passe est renseigné.
    IF pMotDePasse IS NULL OR TRIM(pMotDePasse) = '' THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Le mot de passe est obligatoire.';
    END IF;

    -- Vérifier si le nom d'utilisateur existe déjà.
    IF EXISTS (
        SELECT 1
        FROM administrateur
        WHERE nom_utilisateur = TRIM(pNomUtilisateur)
    ) THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Ce nom d’utilisateur existe déjà.';
    END IF;

    -- Ajouter le nouvel administrateur en hachant son mot de passe.
    INSERT INTO administrateur (nom_utilisateur, mot_de_passe)
    VALUES (TRIM(pNomUtilisateur), SHA2(pMotDePasse, 256));

END//

DELIMITER ;




