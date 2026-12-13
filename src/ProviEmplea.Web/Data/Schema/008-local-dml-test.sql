-- Transactional smoke test: all changes are rolled back.
INSERT INTO PROVIEMPLEA_DDL.ROLES (ID_ROL, NOMBRE)
VALUES (99, 'prueba_runtime');

UPDATE PROVIEMPLEA_DDL.ROLES
SET NOMBRE = 'prueba_runtime_actualizada'
WHERE ID_ROL = 99;

DELETE FROM PROVIEMPLEA_DDL.ROLES
WHERE ID_ROL = 99;

ROLLBACK;
