-- Execute once as SYS/SYSTEM in the local Oracle container.
-- Grants DML only to the application runtime user.

BEGIN
    FOR table_row IN (
        SELECT table_name
        FROM all_tables
        WHERE owner = 'PROVIEMPLEA_DDL'
        ORDER BY table_name
    ) LOOP
        EXECUTE IMMEDIATE 'GRANT SELECT, INSERT, UPDATE, DELETE ON PROVIEMPLEA_DDL.'
            || table_row.table_name || ' TO PROVIEMPLEA';
    END LOOP;
END;
/
