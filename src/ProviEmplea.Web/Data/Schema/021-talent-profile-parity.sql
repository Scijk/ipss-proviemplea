-- Perfil de talento: indicador interno y catálogos base del prototipo.
-- Reejecutable; no modifica registros ya existentes en los catálogos.

DECLARE
    column_count NUMBER;
    constraint_count NUMBER;
BEGIN
    SELECT COUNT(*)
      INTO column_count
      FROM ALL_TAB_COLUMNS
     WHERE OWNER = SYS_CONTEXT('USERENV', 'CURRENT_SCHEMA')
       AND TABLE_NAME = 'TALENTOS'
       AND COLUMN_NAME = 'DISCAPACIDAD_LEY21015';

    IF column_count = 0 THEN
        EXECUTE IMMEDIATE
            'ALTER TABLE TALENTOS ADD (DISCAPACIDAD_LEY21015 NUMBER(1) DEFAULT 0 NOT NULL)';
    END IF;

    SELECT COUNT(*)
      INTO constraint_count
      FROM ALL_CONSTRAINTS
     WHERE OWNER = SYS_CONTEXT('USERENV', 'CURRENT_SCHEMA')
       AND TABLE_NAME = 'TALENTOS'
       AND CONSTRAINT_NAME = 'CK_TALENTOS_LEY21015';

    IF constraint_count = 0 THEN
        EXECUTE IMMEDIATE
            'ALTER TABLE TALENTOS ADD CONSTRAINT CK_TALENTOS_LEY21015 CHECK (DISCAPACIDAD_LEY21015 IN (0, 1))';
    END IF;
END;
/

INSERT INTO COMPETENCIAS_TECNICAS (ID_COMPETENCIA, NOMBRE)
WITH source_values (NOMBRE) AS (
    SELECT 'Microsoft Office' FROM DUAL UNION ALL
    SELECT 'Excel Avanzado' FROM DUAL UNION ALL
    SELECT 'Python' FROM DUAL UNION ALL
    SELECT 'JavaScript' FROM DUAL UNION ALL
    SELECT 'SQL' FROM DUAL UNION ALL
    SELECT 'Photoshop' FROM DUAL UNION ALL
    SELECT 'Contabilidad' FROM DUAL UNION ALL
    SELECT TO_CHAR(UNISTR('Atenci\00F3n al cliente')) FROM DUAL UNION ALL
    SELECT TO_CHAR(UNISTR('Gesti\00F3n de proyectos')) FROM DUAL UNION ALL
    SELECT 'Redes sociales' FROM DUAL
),
missing_values AS (
    SELECT source_values.NOMBRE
      FROM source_values
     WHERE NOT EXISTS (
         SELECT 1
           FROM COMPETENCIAS_TECNICAS existing
          WHERE UPPER(existing.NOMBRE) = UPPER(source_values.NOMBRE)
     )
)
SELECT max_id + ROW_NUMBER() OVER (ORDER BY missing_values.NOMBRE),
       missing_values.NOMBRE
  FROM missing_values
 CROSS JOIN (SELECT NVL(MAX(ID_COMPETENCIA), 0) AS max_id FROM COMPETENCIAS_TECNICAS);

INSERT INTO IDIOMAS (ID_IDIOMA, NOMBRE)
WITH source_values (NOMBRE) AS (
    SELECT TO_CHAR(UNISTR('Espa\00F1ol')) FROM DUAL UNION ALL
    SELECT TO_CHAR(UNISTR('Ingl\00E9s')) FROM DUAL UNION ALL
    SELECT TO_CHAR(UNISTR('Portugu\00E9s')) FROM DUAL UNION ALL
    SELECT TO_CHAR(UNISTR('Franc\00E9s')) FROM DUAL UNION ALL
    SELECT TO_CHAR(UNISTR('Alem\00E1n')) FROM DUAL UNION ALL
    SELECT 'Italiano' FROM DUAL
),
missing_values AS (
    SELECT source_values.NOMBRE
      FROM source_values
     WHERE NOT EXISTS (
         SELECT 1
           FROM IDIOMAS existing
          WHERE UPPER(existing.NOMBRE) = UPPER(source_values.NOMBRE)
     )
)
SELECT max_id + ROW_NUMBER() OVER (ORDER BY missing_values.NOMBRE),
       missing_values.NOMBRE
  FROM missing_values
 CROSS JOIN (SELECT NVL(MAX(ID_IDIOMA), 0) AS max_id FROM IDIOMAS);

COMMIT;
