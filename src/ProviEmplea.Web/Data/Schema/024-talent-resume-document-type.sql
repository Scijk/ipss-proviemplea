-- Permite registrar el currículum (CV) en ARCHIVOS_TALENTO además del certificado de residencia.
-- Reejecutable para instalaciones nuevas y existentes.
-- Antes solo se aceptaba 'comprobante_residencia', por lo que la carga del CV fallaba con ORA-02290.

DECLARE
    constraint_count NUMBER;
BEGIN
    SELECT COUNT(*)
      INTO constraint_count
      FROM ALL_CONSTRAINTS
     WHERE OWNER = SYS_CONTEXT('USERENV', 'CURRENT_SCHEMA')
       AND CONSTRAINT_NAME = 'CK_ARCHIVOS_TIPO';

    IF constraint_count > 0 THEN
        EXECUTE IMMEDIATE 'ALTER TABLE ARCHIVOS_TALENTO DROP CONSTRAINT CK_ARCHIVOS_TIPO';
    END IF;

    EXECUTE IMMEDIATE q'[
        ALTER TABLE ARCHIVOS_TALENTO ADD CONSTRAINT CK_ARCHIVOS_TIPO
            CHECK (TIPO_DOCUMENTO IN ('comprobante_residencia', 'cv'))
    ]';
END;
/

COMMIT;


