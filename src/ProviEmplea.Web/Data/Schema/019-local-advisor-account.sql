-- Cuenta ficticia de asesoría para pruebas locales. Nunca ejecutar en producción.
-- Requiere 018-employee-advisor-role.sql. Reejecutable.
--
-- El asesor usa su propio identificador (a5a5a5a5-...). Antes compartía
-- dddddddd-... con el usuario de la empresa validada (017), lo que dejaba a esa
-- empresa sin usuario elegible. Este script también repara bases ya inicializadas:
--   1. devuelve dddddddd-... a su identidad de empresa si quedó con los datos del asesor;
--   2. crea el asesor con el identificador nuevo;
--   3. traslada sus referencias y elimina el registro FUNCIONARIOS residual de dddddddd-...

-- 1. Restaura la identidad de la empresa validada (mismos valores que 017).
UPDATE PROVIEMPLEA_DDL.USUARIOS
SET ID_ROL = 3,
    CORREO = 'prueba.empresa@example.cl',
    PASSWORD_HASH = '$2a$10$EVMnKopPpMjoVMvcYW5oCu4KQ2S16VzHM1ptUWtKaXYRgrUTEZKLu',
    FECHA_ACTUALIZACION = SYSTIMESTAMP
WHERE ID_USUARIO = 'dddddddd-dddd-dddd-dddd-dddddddddddd'
  AND CORREO = 'prueba.asesor@example.cl';

-- 2. Usuario asesor con identificador exclusivo.
MERGE INTO PROVIEMPLEA_DDL.USUARIOS target
USING (
    SELECT
        'a5a5a5a5-a5a5-a5a5-a5a5-a5a5a5a5a5a5' ID_USUARIO,
        4 ID_ROL,
        'prueba.asesor@example.cl' CORREO,
        '$2a$10$OoCVpR5norvARAspcWOOdu2rMHgqumz3.J5keMW2jsGC7fSIgXEeG' PASSWORD_HASH,
        'Aprobado' ESTADO_VALIDACION
    FROM DUAL
) source
ON (target.ID_USUARIO = source.ID_USUARIO)
WHEN MATCHED THEN UPDATE SET
    ID_ROL = source.ID_ROL,
    CORREO = source.CORREO,
    PASSWORD_HASH = source.PASSWORD_HASH,
    ESTADO_VALIDACION = source.ESTADO_VALIDACION,
    FECHA_ACTUALIZACION = SYSTIMESTAMP,
    FECHA_ELIMINACION = NULL
WHEN NOT MATCHED THEN INSERT (
    ID_USUARIO, ID_ROL, CORREO, PASSWORD_HASH, ESTADO_VALIDACION,
    FECHA_CREACION, FECHA_ACTUALIZACION
) VALUES (
    source.ID_USUARIO, source.ID_ROL, source.CORREO, source.PASSWORD_HASH,
    source.ESTADO_VALIDACION, SYSTIMESTAMP, SYSTIMESTAMP
);

-- 3. Traslada el registro FUNCIONARIOS residual del identificador de la empresa.
DECLARE
    v_legacy CONSTANT VARCHAR2(36) := 'dddddddd-dddd-dddd-dddd-dddddddddddd';
    v_advisor CONSTANT VARCHAR2(36) := 'a5a5a5a5-a5a5-a5a5-a5a5-a5a5a5a5a5a5';
    v_exists NUMBER;
BEGIN
    SELECT COUNT(*) INTO v_exists FROM PROVIEMPLEA_DDL.FUNCIONARIOS WHERE ID_USUARIO = v_legacy;
    IF v_exists > 0 THEN
        SELECT COUNT(*) INTO v_exists FROM PROVIEMPLEA_DDL.FUNCIONARIOS WHERE ID_USUARIO = v_advisor;
        IF v_exists = 0 THEN
            -- RUT provisional distinto; el MERGE siguiente fija el definitivo.
            INSERT INTO PROVIEMPLEA_DDL.FUNCIONARIOS (ID_USUARIO, RUT, NOMBRES, APELLIDOS, ACTIVO)
            VALUES (v_advisor, 'MIGRACION01', 'Rodrigo', 'Fuentes', 1);
        END IF;
        UPDATE PROVIEMPLEA_DDL.TALENTO_PROGRAMA SET ID_FUNCIONARIO = v_advisor WHERE ID_FUNCIONARIO = v_legacy;
        UPDATE PROVIEMPLEA_DDL.VACANTES SET ID_FUNCIONARIO_VALIDA = v_advisor WHERE ID_FUNCIONARIO_VALIDA = v_legacy;
        UPDATE PROVIEMPLEA_DDL.PROCESOS_SELECCION SET ID_FUNCIONARIO = v_advisor WHERE ID_FUNCIONARIO = v_legacy;
        DELETE FROM PROVIEMPLEA_DDL.FUNCIONARIOS WHERE ID_USUARIO = v_legacy;
    END IF;
END;
/

MERGE INTO PROVIEMPLEA_DDL.FUNCIONARIOS target
USING (
    SELECT
        'a5a5a5a5-a5a5-a5a5-a5a5-a5a5a5a5a5a5' ID_USUARIO,
        '200000005' RUT,
        'Rodrigo' NOMBRES,
        'Fuentes' APELLIDOS,
        1 ACTIVO
    FROM DUAL
) source
ON (target.ID_USUARIO = source.ID_USUARIO)
WHEN MATCHED THEN UPDATE SET
    RUT = source.RUT,
    NOMBRES = source.NOMBRES,
    APELLIDOS = source.APELLIDOS,
    ACTIVO = source.ACTIVO
WHEN NOT MATCHED THEN INSERT (ID_USUARIO, RUT, NOMBRES, APELLIDOS, ACTIVO)
VALUES (source.ID_USUARIO, source.RUT, source.NOMBRES, source.APELLIDOS, source.ACTIVO);

COMMIT;
