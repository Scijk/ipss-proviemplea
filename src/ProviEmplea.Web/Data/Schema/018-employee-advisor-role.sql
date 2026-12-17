-- Incorpora el rol de asesoría para cuentas de funcionarios.
-- Reejecutable; el ID 4 está reservado para 'asesor'.

DECLARE
    existing_role_id ROLES.ID_ROL%TYPE;
BEGIN
    BEGIN
        SELECT ID_ROL INTO existing_role_id
        FROM ROLES
        WHERE NOMBRE = 'asesor';

        IF existing_role_id <> 4 THEN
            RAISE_APPLICATION_ERROR(-20001, 'El rol asesor debe usar ID_ROL 4.');
        END IF;
    EXCEPTION
        WHEN NO_DATA_FOUND THEN
            INSERT INTO ROLES (ID_ROL, NOMBRE) VALUES (4, 'asesor');
    END;
END;
/

COMMIT;
