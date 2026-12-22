-- Bloqueo temporal de inicio de sesión por cuenta (5 intentos fallidos, 15 minutos).
-- Reejecutable para instalaciones nuevas y existentes. Ejecutar como PROVIEMPEA_DDL.

DECLARE
    column_count NUMBER;
BEGIN
    SELECT COUNT(*)
      INTO column_count
      FROM ALL_TAB_COLUMNS
     WHERE OWNER = SYS_CONTEXT('USERENV', 'CURRENT_SCHEMA')
       AND TABLE_NAME = 'USUARIOS'
       AND COLUMN_NAME = 'INTENTOS_FALLIDOS';

    IF column_count = 0 THEN
        EXECUTE IMMEDIATE q'[
            ALTER TABLE USUARIOS ADD (
                INTENTOS_FALLIDOS NUMBER(3) DEFAULT 0 NOT NULL,
                BLOQUEADO_HASTA TIMESTAMP(6) NULL
            )
        ]';
    END IF;
END;
/

COMMIT;

