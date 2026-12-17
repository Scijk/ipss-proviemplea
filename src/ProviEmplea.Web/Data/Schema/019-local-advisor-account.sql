-- Cuenta ficticia de asesoría para pruebas locales. Nunca ejecutar en producción.
-- Requiere 018-employee-advisor-role.sql. Reejecutable.

MERGE INTO PROVIEMPLEA_DDL.USUARIOS target
USING (
    SELECT
        'dddddddd-dddd-dddd-dddd-dddddddddddd' ID_USUARIO,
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

MERGE INTO PROVIEMPLEA_DDL.FUNCIONARIOS target
USING (
    SELECT
        'dddddddd-dddd-dddd-dddd-dddddddddddd' ID_USUARIO,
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
