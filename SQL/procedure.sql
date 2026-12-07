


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







