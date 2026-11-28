
DROP TRIGGER IF EXISTS calculer_age;


DELIMITER //
CREATE TRIGGER calculer_age
BEFORE INSERT ON adherent
FOR EACH ROW
BEGIN
    SET NEW.age = TIMESTAMPDIFF(YEAR, NEW.date_naissance, CURDATE());
    IF NEW.age < 18 THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'L adherent a moins 18 ans.';
    END IF;
END //
DELIMITER ;



DROP TRIGGER IF EXISTS numero_adherent;

DELIMITER //

CREATE TRIGGER numero_adherent
BEFORE INSERT ON adherent
FOR EACH ROW
BEGIN
    SET NEW.numero_adherent = CONCAT(
        UPPER(SUBSTR(NEW.prenom, 1, 1)),
        UPPER(SUBSTR(NEW.nom, 1, 1)),
        '-',
        YEAR(NEW.date_naissance),
        '-',
        LPAD(FLOOR(RAND() * 1000), 3, '0')
    );
END //

DELIMITER ;

DROP TRIGGER IF EXISTS places_disponibles;
DELIMITER //
CREATE TRIGGER places_disponibles
AFTER INSERT ON inscription
FOR EACH ROW
BEGIN
    UPDATE seance
    SET places_occupees = places_occupees + 1
    WHERE id_seance = NEW.id_seance;
END //
DELIMITER ;

DROP TRIGGER IF EXISTS places_maximum;
DELIMITER //
CREATE TRIGGER places_maximum
BEFORE INSERT ON inscription
FOR EACH ROW
BEGIN
    IF (
    SELECT seance.places_occupees
    FROM seance
    WHERE seance.id_seance = NEW.id_seance
    ) >= (
    SELECT seance.places_max
    FROM seance
    WHERE seance.id_seance = NEW.id_seance
        ) THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Il ne reste plus de places disponibles pour cette séance';
    END IF;
END //
DELIMITER ;
