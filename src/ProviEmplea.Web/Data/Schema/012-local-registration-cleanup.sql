-- Limpieza local de cuentas ficticias. Nunca ejecutar en producción.
-- Los archivos físicos cargados por las cuentas deben eliminarse aparte de App_Data/Uploads.

DELETE FROM PROVIEMPLEA_DDL.TALENTO_IDENTIDAD
WHERE ID_TALENTO IN (
    SELECT t.ID_TALENTO
    FROM PROVIEMPLEA_DDL.TALENTOS t
    JOIN PROVIEMPLEA_DDL.USUARIOS u ON u.ID_USUARIO = t.ID_USUARIO
    WHERE u.CORREO IN (
        'prueba.talento@example.cl',
        'prueba.talento.pendiente@example.cl'
    )
);

DELETE FROM PROVIEMPLEA_DDL.TALENTOS
WHERE ID_USUARIO IN (
    SELECT ID_USUARIO
    FROM PROVIEMPLEA_DDL.USUARIOS
    WHERE CORREO IN (
        'prueba.talento@example.cl',
        'prueba.talento.pendiente@example.cl'
    )
);

DELETE FROM PROVIEMPLEA_DDL.USUARIOS_EMPRESA
WHERE ID_USUARIO IN (
    SELECT ID_USUARIO
    FROM PROVIEMPLEA_DDL.USUARIOS
    WHERE CORREO IN (
        'prueba.empresa@example.cl',
        'prueba.empresa.pendiente@example.cl'
    )
);

DELETE FROM PROVIEMPLEA_DDL.EMPRESAS
WHERE ID_EMPRESA IN (
    'eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee',
    '99999999-9999-9999-9999-999999999999'
);

DELETE FROM PROVIEMPLEA_DDL.USUARIOS
WHERE CORREO IN (
    'prueba.admin@example.cl',
    'prueba.admin2@example.cl',
    'prueba.asesor@example.cl',
    'prueba.talento@example.cl',
    'prueba.talento.pendiente@example.cl',
    'prueba.empresa@example.cl',
    'prueba.empresa.pendiente@example.cl'
);

COMMIT;

SELECT COUNT(*) AS TEST_REGISTRATION_COUNT
FROM PROVIEMPLEA_DDL.USUARIOS
WHERE CORREO LIKE 'prueba.%@example.cl';
