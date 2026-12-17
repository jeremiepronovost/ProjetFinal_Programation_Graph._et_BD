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




DROP FUNCTION IF EXISTS nombre_inscription_Adherent;

DELIMITER //
CREATE FUNCTION moyenne_note_seance(idAdherent VARCHAR(11)) RETURNS INT
BEGIN
    DECLARE nbInscription INT;

SELECT count(id_seance) INTO nbInscription
FROM inscription i
INNER JOIN adherent a on i.numero_adherent = a.numero_adherent
WHERE a.numero_adherent = idAdherent;

RETURN nbInscription;
END//
DELIMITER ;



DROP FUNCTION IF EXISTS nombre_Sceance_Activiter;

DELIMITER //
CREATE FUNCTION nombre_Sceance_Activiter(idActiviter int) RETURNS INT
BEGIN
    DECLARE nbSceance INT;

SELECT count(id_seance) INTO nbSceance
FROM activite a
INNER JOIN seance s on a.id_activite = s.id_activite
WHERE a.id_activite = idActiviter;

RETURN nbSceance;
END//
DELIMITER ;


DROP FUNCTION IF EXISTS Cout_Total_Activiter;

DELIMITER //
CREATE FUNCTION nombre_Sceance_Activiter() RETURNS DOUBLE
BEGIN
    DECLARE Prix DOUBLE;

SELECT sum(cout_organisation) INTO Prix
FROM activite 
;
RETURN Prix;
END//
DELIMITER ;


