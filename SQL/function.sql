DROP FUNCTION IF EXISTS moyenne_note_activiter;

DELIMITER //

CREATE FUNCTION moyenne_note_activiter(id_activi int ) RETURNS DOUBLE
BEGIN
    DECLARE moyenne DOUBLE;

    SELECT IFNULL(ROUND(AVG(i.note_appreciation), 2), 0) INTO moyenne
    FROM activite a
    INNER JOIN seance s on a.id_activite = s.id_activite
    INNER JOIN inscription i on s.id_seance = i.id_seance
    WHERE a.id_activite = id_activi ;
    RETURN moyenne;
end //
DELIMITER ;



DROP FUNCTION IF EXISTS moyenne_note_seance;

DELIMITER //
CREATE FUNCTION moyenne_note_seance(idseance int) RETURNS DOUBLE
BEGIN
    DECLARE moyenne DOUBLE;

SELECT IFNULL(ROUND(AVG(i.note_appreciation), 2), 0) INTO moyenne
FROM seance s
INNER JOIN inscription i on s.id_seance = i.id_seance
WHERE s.id_seance = idseance;

RETURN moyenne;
END//
DELIMITER ;


