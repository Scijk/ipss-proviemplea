-- Fixture local legacy para probar el rol Admin.
-- Para cuentas completas de talento, empresa y funcionario, usar 017-local-test-accounts.sql.
-- Nunca ejecutar en producción. La contraseña local de prueba es PruebaLocal2026!

WHENEVER SQLERROR EXIT SQL.SQLCODE ROLLBACK;
SET DEFINE OFF;

MERGE INTO PROVIEMPLEA_DDL.USUARIOS target
USING (
    SELECT
        'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa' ID_USUARIO,
        1 ID_ROL,
        'prueba.admin@example.cl' CORREO,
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

COMMIT;
