INSERT INTO PROVIEMPLEA_DDL.USUARIOS (
    ID_USUARIO,
    ID_ROL,
    CORREO,
    PASSWORD_HASH,
    ESTADO_VALIDACION,
    FECHA_CREACION,
    FECHA_ACTUALIZACION
)
VALUES (
    'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa',
    1,
    'prueba.admin@example.cl',
    '$2a$10$8QXJFr278RwlIVpHdJOuyu.iKXHGK/3aZ7B3tIHclNT6iKPLErSjq',
    'Aprobado',
    SYSTIMESTAMP,
    SYSTIMESTAMP
);

COMMIT;
