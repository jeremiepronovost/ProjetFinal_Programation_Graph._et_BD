DROP VIEW IF EXISTS participant_nombre_seances;
CREATE VIEW participant_nombre_seances
AS
SELECT adherent.numero_adherent
     , prenom
     , nom
     , COUNT(i.id_seance) AS nombre_seances
FROM adherent
         inner join inscription i ON adherent.numero_adherent = i.numero_adherent
GROUP BY adherent.numero_adherent;




DROP VIEW IF EXISTS participant_nombre_seances_max;
CREATE VIEW participant_nombre_seances_max
AS
SELECT *
FROM participant_nombre_seances
WHERE nombre_seances = (SELECT MAX(nombre_seances)
                        FROM participant_nombre_seances);






DROP VIEW IF EXISTS prix_moyen_activite_participant;
CREATE VIEW prix_moyen_activite_participant
AS
SELECT adherent.numero_adherent,
       nom,
       prenom,
       ROUND(AVG(a.prix_vente), 2) AS prix_moyen
FROM adherent
         INNER JOIN inscription i
                    ON adherent.numero_adherent = i.numero_adherent
         INNER JOIN seance s
                    ON i.id_seance = s.id_seance
         INNER JOIN activite a
                    ON s.id_activite = a.id_activite
GROUP BY adherent.numero_adherent;




DROP VIEW IF EXISTS note_activite;
CREATE VIEW note_activite
AS
SELECT a.nom_activite, ROUND(AVG(note_appreciation), 2) AS note_moyenne
FROM activite a
         INNER JOIN seance s ON s.id_activite = a.id_activite
         INNER JOIN inscription i ON i.id_seance = s.id_seance
GROUP BY a.id_activite;






DROP VIEW IF EXISTS note_toutes_activites_moyenne;
CREATE VIEW note_toutes_activites_moyenne
AS
SELECT ROUND(AVG(note_appreciation), 2) AS note_moyenne
FROM activite a
         INNER JOIN seance s ON s.id_activite = a.id_activite
         INNER JOIN inscription i ON i.id_seance = s.id_seance
;






DROP VIEW IF EXISTS nombre_participant_activite;
CREATE VIEW nombre_participant_activite
AS
SELECT a.nom_activite, a.id_activite, count(DISTINCT i.numero_adherent) AS nombre_participants ,s.date_seance
FROM activite a
         INNER JOIN seance s ON s.id_activite = a.id_activite
         INNER JOIN inscription i ON i.id_seance = s.id_seance
GROUP BY a.nom_activite,
    a.id_activite,
    s.id_seance,
    s.date_seance;






DROP VIEW IF EXISTS nombre_participant_moyen_activite_mois;

CREATE VIEW nombre_participant_moyen_activite_mois AS
SELECT
    MONTH(s.date_seance) AS mois,
    AVG(s.nombre_participants) AS moyenne_participants
FROM nombre_participant_activite AS s
GROUP BY
    MONTH(s.date_seance);


-- Cette vue permet de récupérer le nombre total de participants distincts pour chaque activité.

DROP VIEW IF EXISTS nombre_participant_total_activite;

CREATE VIEW nombre_participant_total_activite
AS
SELECT a.id_activite, a.nom_activite, COUNT(DISTINCT i.numero_adherent) AS nombre_participants
FROM activite a
    LEFT JOIN seance s ON a.id_activite = s.id_activite
    LEFT JOIN inscription i ON s.id_seance = i.id_seance
GROUP BY a.id_activite, a.nom_activite;
