-- Repairs commune and region names previously stored with Unicode replacement characters.
-- Safe to run once: each update matches the exact damaged label pair and leaves IDs/FKs untouched.
WHENEVER SQLERROR EXIT SQL.SQLCODE ROLLBACK
SET DEFINE OFF
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Alto Hospicio'), REGION = UNISTR('Tarapac\00E1')
    WHERE NOMBRE = UNISTR('Alto Hospicio') AND REGION = UNISTR('Tarapac\FFFD\FFFD');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Cami\00F1a'), REGION = UNISTR('Tarapac\00E1')
    WHERE NOMBRE = UNISTR('Cami\FFFD\FFFDa') AND REGION = UNISTR('Tarapac\FFFD\FFFD');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Colchane'), REGION = UNISTR('Tarapac\00E1')
    WHERE NOMBRE = UNISTR('Colchane') AND REGION = UNISTR('Tarapac\FFFD\FFFD');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Huara'), REGION = UNISTR('Tarapac\00E1')
    WHERE NOMBRE = UNISTR('Huara') AND REGION = UNISTR('Tarapac\FFFD\FFFD');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Iquique'), REGION = UNISTR('Tarapac\00E1')
    WHERE NOMBRE = UNISTR('Iquique') AND REGION = UNISTR('Tarapac\FFFD\FFFD');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Pica'), REGION = UNISTR('Tarapac\00E1')
    WHERE NOMBRE = UNISTR('Pica') AND REGION = UNISTR('Tarapac\FFFD\FFFD');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Pozo Almonte'), REGION = UNISTR('Tarapac\00E1')
    WHERE NOMBRE = UNISTR('Pozo Almonte') AND REGION = UNISTR('Tarapac\FFFD\FFFD');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Mar\00EDa Elena'), REGION = UNISTR('Antofagasta')
    WHERE NOMBRE = UNISTR('Mar\FFFD\FFFDa Elena') AND REGION = UNISTR('Antofagasta');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Ollag\00FCe'), REGION = UNISTR('Antofagasta')
    WHERE NOMBRE = UNISTR('Ollag\FFFD\FFFDe') AND REGION = UNISTR('Antofagasta');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Cha\00F1aral'), REGION = UNISTR('Atacama')
    WHERE NOMBRE = UNISTR('Cha\FFFD\FFFDaral') AND REGION = UNISTR('Atacama');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Copiap\00F3'), REGION = UNISTR('Atacama')
    WHERE NOMBRE = UNISTR('Copiap\FFFD\FFFD') AND REGION = UNISTR('Atacama');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Combarbal\00E1'), REGION = UNISTR('Coquimbo')
    WHERE NOMBRE = UNISTR('Combarbal\FFFD\FFFD') AND REGION = UNISTR('Coquimbo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('R\00EDo Hurtado'), REGION = UNISTR('Coquimbo')
    WHERE NOMBRE = UNISTR('R\FFFD\FFFDo Hurtado') AND REGION = UNISTR('Coquimbo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Vicu\00F1a'), REGION = UNISTR('Coquimbo')
    WHERE NOMBRE = UNISTR('Vicu\FFFD\FFFDa') AND REGION = UNISTR('Coquimbo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Algarrobo'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Algarrobo') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Cabildo'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Cabildo') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Calera'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Calera') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Calle Larga'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Calle Larga') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Cartagena'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Cartagena') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Casablanca'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Casablanca') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Catemu'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Catemu') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Conc\00F3n'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Conc\FFFD\FFFDn') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('El Quisco'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('El Quisco') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('El Tabo'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('El Tabo') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Hijuelas'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Hijuelas') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Isla de Pascua'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Isla de Pascua') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Juan Fern\00E1ndez'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Juan Fern\FFFD\FFFDndez') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('La Cruz'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('La Cruz') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('La Ligua'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('La Ligua') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Limache'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Limache') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Llaillay'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Llaillay') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Los Andes'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Los Andes') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Nogales'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Nogales') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Olmu\00E9'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Olmu\FFFD\FFFD') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Panquehue'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Panquehue') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Papudo'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Papudo') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Petorca'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Petorca') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Puchuncav\00ED'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Puchuncav\FFFD\FFFD') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Putaendo'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Putaendo') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Quillota'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Quillota') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Quilpu\00E9'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Quilpu\FFFD\FFFD') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Quintero'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Quintero') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Rinconada'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Rinconada') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('San Antonio'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('San Antonio') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('San Esteban'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('San Esteban') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('San Felipe'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('San Felipe') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Santa Mar\00EDa'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Santa Mar\FFFD\FFFDa') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Santo Domingo'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Santo Domingo') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Valpara\00EDso'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Valpara\FFFD\FFFDso') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Villa Alemana'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Villa Alemana') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Vi\00F1a del Mar'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Vi\FFFD\FFFDa del Mar') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Zapallar'), REGION = UNISTR('Valpara\00EDso')
    WHERE NOMBRE = UNISTR('Zapallar') AND REGION = UNISTR('Valpara\FFFD\FFFDso');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Alhu\00E9'), REGION = UNISTR('Metropolitana de Santiago')
    WHERE NOMBRE = UNISTR('Alhu\FFFD\FFFD') AND REGION = UNISTR('Metropolitana de Santiago');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Conchal\00ED'), REGION = UNISTR('Metropolitana de Santiago')
    WHERE NOMBRE = UNISTR('Conchal\FFFD\FFFD') AND REGION = UNISTR('Metropolitana de Santiago');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Curacav\00ED'), REGION = UNISTR('Metropolitana de Santiago')
    WHERE NOMBRE = UNISTR('Curacav\FFFD\FFFD') AND REGION = UNISTR('Metropolitana de Santiago');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Estaci\00F3n Central'), REGION = UNISTR('Metropolitana de Santiago')
    WHERE NOMBRE = UNISTR('Estaci\FFFD\FFFDn Central') AND REGION = UNISTR('Metropolitana de Santiago');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Maip\00FA'), REGION = UNISTR('Metropolitana de Santiago')
    WHERE NOMBRE = UNISTR('Maip\FFFD\FFFD') AND REGION = UNISTR('Metropolitana de Santiago');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Mar\00EDa Pinto'), REGION = UNISTR('Metropolitana de Santiago')
    WHERE NOMBRE = UNISTR('Mar\FFFD\FFFDa Pinto') AND REGION = UNISTR('Metropolitana de Santiago');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('\00D1u\00F1oa'), REGION = UNISTR('Metropolitana de Santiago')
    WHERE NOMBRE = UNISTR('\FFFD\FFFDu\FFFD\FFFDoa') AND REGION = UNISTR('Metropolitana de Santiago');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Pe\00F1aflor'), REGION = UNISTR('Metropolitana de Santiago')
    WHERE NOMBRE = UNISTR('Pe\FFFD\FFFDaflor') AND REGION = UNISTR('Metropolitana de Santiago');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Pe\00F1alol\00E9n'), REGION = UNISTR('Metropolitana de Santiago')
    WHERE NOMBRE = UNISTR('Pe\FFFD\FFFDalol\FFFD\FFFDn') AND REGION = UNISTR('Metropolitana de Santiago');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('San Joaqu\00EDn'), REGION = UNISTR('Metropolitana de Santiago')
    WHERE NOMBRE = UNISTR('San Joaqu\FFFD\FFFDn') AND REGION = UNISTR('Metropolitana de Santiago');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('San Jos\00E9 de Maipo'), REGION = UNISTR('Metropolitana de Santiago')
    WHERE NOMBRE = UNISTR('San Jos\FFFD\FFFD de Maipo') AND REGION = UNISTR('Metropolitana de Santiago');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('San Ram\00F3n'), REGION = UNISTR('Metropolitana de Santiago')
    WHERE NOMBRE = UNISTR('San Ram\FFFD\FFFDn') AND REGION = UNISTR('Metropolitana de Santiago');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Ch\00E9pica'), REGION = UNISTR('Libertador Gral. Bernardo O''Higgins')
    WHERE NOMBRE = UNISTR('Ch\FFFD\FFFDpica') AND REGION = UNISTR('Libertador Gral. Bernardo O''Higgins');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Do\00F1ihue'), REGION = UNISTR('Libertador Gral. Bernardo O''Higgins')
    WHERE NOMBRE = UNISTR('Do\FFFD\FFFDihue') AND REGION = UNISTR('Libertador Gral. Bernardo O''Higgins');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Machal\00ED'), REGION = UNISTR('Libertador Gral. Bernardo O''Higgins')
    WHERE NOMBRE = UNISTR('Machal\FFFD\FFFD') AND REGION = UNISTR('Libertador Gral. Bernardo O''Higgins');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Requ\00EDnoa'), REGION = UNISTR('Libertador Gral. Bernardo O''Higgins')
    WHERE NOMBRE = UNISTR('Requ\FFFD\FFFDnoa') AND REGION = UNISTR('Libertador Gral. Bernardo O''Higgins');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Colb\00FAn'), REGION = UNISTR('Maule')
    WHERE NOMBRE = UNISTR('Colb\FFFD\FFFDn') AND REGION = UNISTR('Maule');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Constituci\00F3n'), REGION = UNISTR('Maule')
    WHERE NOMBRE = UNISTR('Constituci\FFFD\FFFDn') AND REGION = UNISTR('Maule');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Curic\00F3'), REGION = UNISTR('Maule')
    WHERE NOMBRE = UNISTR('Curic\FFFD\FFFD') AND REGION = UNISTR('Maule');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Huala\00F1\00E9'), REGION = UNISTR('Maule')
    WHERE NOMBRE = UNISTR('Huala\FFFD\FFFD\FFFD\FFFD') AND REGION = UNISTR('Maule');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Licant\00E9n'), REGION = UNISTR('Maule')
    WHERE NOMBRE = UNISTR('Licant\FFFD\FFFDn') AND REGION = UNISTR('Maule');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Longav\00ED'), REGION = UNISTR('Maule')
    WHERE NOMBRE = UNISTR('Longav\FFFD\FFFD') AND REGION = UNISTR('Maule');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('R\00EDo Claro'), REGION = UNISTR('Maule')
    WHERE NOMBRE = UNISTR('R\FFFD\FFFDo Claro') AND REGION = UNISTR('Maule');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Vichuqu\00E9n'), REGION = UNISTR('Maule')
    WHERE NOMBRE = UNISTR('Vichuqu\FFFD\FFFDn') AND REGION = UNISTR('Maule');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Bulnes'), REGION = UNISTR('\00D1uble')
    WHERE NOMBRE = UNISTR('Bulnes') AND REGION = UNISTR('\FFFD\FFFDuble');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Chill\00E1n Viejo'), REGION = UNISTR('\00D1uble')
    WHERE NOMBRE = UNISTR('Chill\FFFD\FFFDn Viejo') AND REGION = UNISTR('\FFFD\FFFDuble');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Chill\00E1n'), REGION = UNISTR('\00D1uble')
    WHERE NOMBRE = UNISTR('Chill\FFFD\FFFDn') AND REGION = UNISTR('\FFFD\FFFDuble');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Cobquecura'), REGION = UNISTR('\00D1uble')
    WHERE NOMBRE = UNISTR('Cobquecura') AND REGION = UNISTR('\FFFD\FFFDuble');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Coelemu'), REGION = UNISTR('\00D1uble')
    WHERE NOMBRE = UNISTR('Coelemu') AND REGION = UNISTR('\FFFD\FFFDuble');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Coihueco'), REGION = UNISTR('\00D1uble')
    WHERE NOMBRE = UNISTR('Coihueco') AND REGION = UNISTR('\FFFD\FFFDuble');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('El Carmen'), REGION = UNISTR('\00D1uble')
    WHERE NOMBRE = UNISTR('El Carmen') AND REGION = UNISTR('\FFFD\FFFDuble');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Ninhue'), REGION = UNISTR('\00D1uble')
    WHERE NOMBRE = UNISTR('Ninhue') AND REGION = UNISTR('\FFFD\FFFDuble');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('\00D1iqu\00E9n'), REGION = UNISTR('\00D1uble')
    WHERE NOMBRE = UNISTR('\FFFD\FFFDiqu\FFFD\FFFDn') AND REGION = UNISTR('\FFFD\FFFDuble');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Pemuco'), REGION = UNISTR('\00D1uble')
    WHERE NOMBRE = UNISTR('Pemuco') AND REGION = UNISTR('\FFFD\FFFDuble');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Pinto'), REGION = UNISTR('\00D1uble')
    WHERE NOMBRE = UNISTR('Pinto') AND REGION = UNISTR('\FFFD\FFFDuble');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Portezuelo'), REGION = UNISTR('\00D1uble')
    WHERE NOMBRE = UNISTR('Portezuelo') AND REGION = UNISTR('\FFFD\FFFDuble');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Quill\00F3n'), REGION = UNISTR('\00D1uble')
    WHERE NOMBRE = UNISTR('Quill\FFFD\FFFDn') AND REGION = UNISTR('\FFFD\FFFDuble');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Quirihue'), REGION = UNISTR('\00D1uble')
    WHERE NOMBRE = UNISTR('Quirihue') AND REGION = UNISTR('\FFFD\FFFDuble');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('R\00E1nquil'), REGION = UNISTR('\00D1uble')
    WHERE NOMBRE = UNISTR('R\FFFD\FFFDnquil') AND REGION = UNISTR('\FFFD\FFFDuble');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('San Carlos'), REGION = UNISTR('\00D1uble')
    WHERE NOMBRE = UNISTR('San Carlos') AND REGION = UNISTR('\FFFD\FFFDuble');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('San Fabi\00E1n'), REGION = UNISTR('\00D1uble')
    WHERE NOMBRE = UNISTR('San Fabi\FFFD\FFFDn') AND REGION = UNISTR('\FFFD\FFFDuble');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('San Ignacio'), REGION = UNISTR('\00D1uble')
    WHERE NOMBRE = UNISTR('San Ignacio') AND REGION = UNISTR('\FFFD\FFFDuble');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('San Nicol\00E1s'), REGION = UNISTR('\00D1uble')
    WHERE NOMBRE = UNISTR('San Nicol\FFFD\FFFDs') AND REGION = UNISTR('\FFFD\FFFDuble');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Treguaco'), REGION = UNISTR('\00D1uble')
    WHERE NOMBRE = UNISTR('Treguaco') AND REGION = UNISTR('\FFFD\FFFDuble');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Yungay'), REGION = UNISTR('\00D1uble')
    WHERE NOMBRE = UNISTR('Yungay') AND REGION = UNISTR('\FFFD\FFFDuble');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Alto Biob\00EDo'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Alto Biob\FFFD\FFFDo') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Antuco'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Antuco') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Arauco'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Arauco') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Cabrero'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Cabrero') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Ca\00F1ete'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Ca\FFFD\FFFDete') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Chiguayante'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Chiguayante') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Concepci\00F3n'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Concepci\FFFD\FFFDn') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Contulmo'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Contulmo') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Coronel'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Coronel') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Curanilahue'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Curanilahue') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Florida'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Florida') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Hualp\00E9n'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Hualp\FFFD\FFFDn') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Hualqui'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Hualqui') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Laja'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Laja') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Lebu'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Lebu') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Los \00C1lamos'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Los \FFFD\FFFDlamos') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Los \00C1ngeles'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Los \FFFD\FFFDngeles') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Lota'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Lota') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Mulch\00E9n'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Mulch\FFFD\FFFDn') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Nacimiento'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Nacimiento') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Negrete'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Negrete') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Penco'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Penco') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Quilaco'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Quilaco') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Quilleco'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Quilleco') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('San Pedro de la Paz'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('San Pedro de la Paz') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('San Rosendo'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('San Rosendo') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Santa B\00E1rbara'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Santa B\FFFD\FFFDrbara') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Santa Juana'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Santa Juana') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Talcahuano'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Talcahuano') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Tir\00FAa'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Tir\FFFD\FFFDa') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Tom\00E9'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Tom\FFFD\FFFD') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Tucapel'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Tucapel') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Yumbel'), REGION = UNISTR('Biob\00EDo')
    WHERE NOMBRE = UNISTR('Yumbel') AND REGION = UNISTR('Biob\FFFD\FFFDo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Angol'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Angol') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Carahue'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Carahue') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Cholchol'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Cholchol') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Collipulli'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Collipulli') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Cunco'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Cunco') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Curacaut\00EDn'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Curacaut\FFFD\FFFDn') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Curarrehue'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Curarrehue') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Ercilla'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Ercilla') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Freire'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Freire') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Galvarino'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Galvarino') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Gorbea'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Gorbea') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Lautaro'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Lautaro') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Loncoche'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Loncoche') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Lonquimay'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Lonquimay') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Los Sauces'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Los Sauces') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Lumaco'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Lumaco') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Melipeuco'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Melipeuco') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Nueva Imperial'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Nueva Imperial') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Padre las Casas'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Padre las Casas') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Perquenco'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Perquenco') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Pitrufqu\00E9n'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Pitrufqu\FFFD\FFFDn') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Puc\00F3n'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Puc\FFFD\FFFDn') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Pur\00E9n'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Pur\FFFD\FFFDn') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Renaico'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Renaico') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Saavedra'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Saavedra') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Temuco'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Temuco') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Teodoro Schmidt'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Teodoro Schmidt') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Tolt\00E9n'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Tolt\FFFD\FFFDn') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Traigu\00E9n'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Traigu\FFFD\FFFDn') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Victoria'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Victoria') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Vilc\00FAn'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Vilc\FFFD\FFFDn') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Villarrica'), REGION = UNISTR('Araucan\00EDa')
    WHERE NOMBRE = UNISTR('Villarrica') AND REGION = UNISTR('Araucan\FFFD\FFFDa');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Corral'), REGION = UNISTR('Los R\00EDos')
    WHERE NOMBRE = UNISTR('Corral') AND REGION = UNISTR('Los R\FFFD\FFFDos');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Futrono'), REGION = UNISTR('Los R\00EDos')
    WHERE NOMBRE = UNISTR('Futrono') AND REGION = UNISTR('Los R\FFFD\FFFDos');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('La Uni\00F3n'), REGION = UNISTR('Los R\00EDos')
    WHERE NOMBRE = UNISTR('La Uni\FFFD\FFFDn') AND REGION = UNISTR('Los R\FFFD\FFFDos');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Lago Ranco'), REGION = UNISTR('Los R\00EDos')
    WHERE NOMBRE = UNISTR('Lago Ranco') AND REGION = UNISTR('Los R\FFFD\FFFDos');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Lanco'), REGION = UNISTR('Los R\00EDos')
    WHERE NOMBRE = UNISTR('Lanco') AND REGION = UNISTR('Los R\FFFD\FFFDos');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Los Lagos'), REGION = UNISTR('Los R\00EDos')
    WHERE NOMBRE = UNISTR('Los Lagos') AND REGION = UNISTR('Los R\FFFD\FFFDos');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Mariquina'), REGION = UNISTR('Los R\00EDos')
    WHERE NOMBRE = UNISTR('Mariquina') AND REGION = UNISTR('Los R\FFFD\FFFDos');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('M\00E1fil'), REGION = UNISTR('Los R\00EDos')
    WHERE NOMBRE = UNISTR('M\FFFD\FFFDfil') AND REGION = UNISTR('Los R\FFFD\FFFDos');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Paillaco'), REGION = UNISTR('Los R\00EDos')
    WHERE NOMBRE = UNISTR('Paillaco') AND REGION = UNISTR('Los R\FFFD\FFFDos');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Panguipulli'), REGION = UNISTR('Los R\00EDos')
    WHERE NOMBRE = UNISTR('Panguipulli') AND REGION = UNISTR('Los R\FFFD\FFFDos');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('R\00EDo Bueno'), REGION = UNISTR('Los R\00EDos')
    WHERE NOMBRE = UNISTR('R\FFFD\FFFDo Bueno') AND REGION = UNISTR('Los R\FFFD\FFFDos');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Valdivia'), REGION = UNISTR('Los R\00EDos')
    WHERE NOMBRE = UNISTR('Valdivia') AND REGION = UNISTR('Los R\FFFD\FFFDos');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Chait\00E9n'), REGION = UNISTR('Los Lagos')
    WHERE NOMBRE = UNISTR('Chait\FFFD\FFFDn') AND REGION = UNISTR('Los Lagos');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Cocham\00F3'), REGION = UNISTR('Los Lagos')
    WHERE NOMBRE = UNISTR('Cocham\FFFD\FFFD') AND REGION = UNISTR('Los Lagos');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Curaco de V\00E9lez'), REGION = UNISTR('Los Lagos')
    WHERE NOMBRE = UNISTR('Curaco de V\FFFD\FFFDlez') AND REGION = UNISTR('Los Lagos');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Futaleuf\00FA'), REGION = UNISTR('Los Lagos')
    WHERE NOMBRE = UNISTR('Futaleuf\FFFD\FFFD') AND REGION = UNISTR('Los Lagos');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Hualaihu\00E9'), REGION = UNISTR('Los Lagos')
    WHERE NOMBRE = UNISTR('Hualaihu\FFFD\FFFD') AND REGION = UNISTR('Los Lagos');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Maull\00EDn'), REGION = UNISTR('Los Lagos')
    WHERE NOMBRE = UNISTR('Maull\FFFD\FFFDn') AND REGION = UNISTR('Los Lagos');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Puqueld\00F3n'), REGION = UNISTR('Los Lagos')
    WHERE NOMBRE = UNISTR('Puqueld\FFFD\FFFDn') AND REGION = UNISTR('Los Lagos');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Queil\00E9n'), REGION = UNISTR('Los Lagos')
    WHERE NOMBRE = UNISTR('Queil\FFFD\FFFDn') AND REGION = UNISTR('Los Lagos');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Quell\00F3n'), REGION = UNISTR('Los Lagos')
    WHERE NOMBRE = UNISTR('Quell\FFFD\FFFDn') AND REGION = UNISTR('Los Lagos');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('R\00EDo Negro'), REGION = UNISTR('Los Lagos')
    WHERE NOMBRE = UNISTR('R\FFFD\FFFDo Negro') AND REGION = UNISTR('Los Lagos');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Ais\00E9n'), REGION = UNISTR('Ais\00E9n del Gral. Carlos Ib\00E1\00F1ez del Campo')
    WHERE NOMBRE = UNISTR('Ais\FFFD\FFFDn') AND REGION = UNISTR('Ais\FFFD\FFFDn del Gral. Carlos Ib\FFFD\FFFD\FFFD\FFFDez del Campo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Chile Chico'), REGION = UNISTR('Ais\00E9n del Gral. Carlos Ib\00E1\00F1ez del Campo')
    WHERE NOMBRE = UNISTR('Chile Chico') AND REGION = UNISTR('Ais\FFFD\FFFDn del Gral. Carlos Ib\FFFD\FFFD\FFFD\FFFDez del Campo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Cisnes'), REGION = UNISTR('Ais\00E9n del Gral. Carlos Ib\00E1\00F1ez del Campo')
    WHERE NOMBRE = UNISTR('Cisnes') AND REGION = UNISTR('Ais\FFFD\FFFDn del Gral. Carlos Ib\FFFD\FFFD\FFFD\FFFDez del Campo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Cochrane'), REGION = UNISTR('Ais\00E9n del Gral. Carlos Ib\00E1\00F1ez del Campo')
    WHERE NOMBRE = UNISTR('Cochrane') AND REGION = UNISTR('Ais\FFFD\FFFDn del Gral. Carlos Ib\FFFD\FFFD\FFFD\FFFDez del Campo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Coyhaique'), REGION = UNISTR('Ais\00E9n del Gral. Carlos Ib\00E1\00F1ez del Campo')
    WHERE NOMBRE = UNISTR('Coyhaique') AND REGION = UNISTR('Ais\FFFD\FFFDn del Gral. Carlos Ib\FFFD\FFFD\FFFD\FFFDez del Campo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Guaitecas'), REGION = UNISTR('Ais\00E9n del Gral. Carlos Ib\00E1\00F1ez del Campo')
    WHERE NOMBRE = UNISTR('Guaitecas') AND REGION = UNISTR('Ais\FFFD\FFFDn del Gral. Carlos Ib\FFFD\FFFD\FFFD\FFFDez del Campo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Lago Verde'), REGION = UNISTR('Ais\00E9n del Gral. Carlos Ib\00E1\00F1ez del Campo')
    WHERE NOMBRE = UNISTR('Lago Verde') AND REGION = UNISTR('Ais\FFFD\FFFDn del Gral. Carlos Ib\FFFD\FFFD\FFFD\FFFDez del Campo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('O''Higgins'), REGION = UNISTR('Ais\00E9n del Gral. Carlos Ib\00E1\00F1ez del Campo')
    WHERE NOMBRE = UNISTR('O''Higgins') AND REGION = UNISTR('Ais\FFFD\FFFDn del Gral. Carlos Ib\FFFD\FFFD\FFFD\FFFDez del Campo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('R\00EDo Ib\00E1\00F1ez'), REGION = UNISTR('Ais\00E9n del Gral. Carlos Ib\00E1\00F1ez del Campo')
    WHERE NOMBRE = UNISTR('R\FFFD\FFFDo Ib\FFFD\FFFD\FFFD\FFFDez') AND REGION = UNISTR('Ais\FFFD\FFFDn del Gral. Carlos Ib\FFFD\FFFD\FFFD\FFFDez del Campo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Tortel'), REGION = UNISTR('Ais\00E9n del Gral. Carlos Ib\00E1\00F1ez del Campo')
    WHERE NOMBRE = UNISTR('Tortel') AND REGION = UNISTR('Ais\FFFD\FFFDn del Gral. Carlos Ib\FFFD\FFFD\FFFD\FFFDez del Campo');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Ant\00E1rtica'), REGION = UNISTR('Magallanes y de la Ant\00E1rtica Chilena')
    WHERE NOMBRE = UNISTR('Ant\FFFD\FFFDrtica') AND REGION = UNISTR('Magallanes y de la Ant\FFFD\FFFDrtica Chilena');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Cabo de Hornos (Ex Navarino)'), REGION = UNISTR('Magallanes y de la Ant\00E1rtica Chilena')
    WHERE NOMBRE = UNISTR('Cabo de Hornos (Ex Navarino)') AND REGION = UNISTR('Magallanes y de la Ant\FFFD\FFFDrtica Chilena');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Laguna Blanca'), REGION = UNISTR('Magallanes y de la Ant\00E1rtica Chilena')
    WHERE NOMBRE = UNISTR('Laguna Blanca') AND REGION = UNISTR('Magallanes y de la Ant\FFFD\FFFDrtica Chilena');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Natales'), REGION = UNISTR('Magallanes y de la Ant\00E1rtica Chilena')
    WHERE NOMBRE = UNISTR('Natales') AND REGION = UNISTR('Magallanes y de la Ant\FFFD\FFFDrtica Chilena');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Porvenir'), REGION = UNISTR('Magallanes y de la Ant\00E1rtica Chilena')
    WHERE NOMBRE = UNISTR('Porvenir') AND REGION = UNISTR('Magallanes y de la Ant\FFFD\FFFDrtica Chilena');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Primavera'), REGION = UNISTR('Magallanes y de la Ant\00E1rtica Chilena')
    WHERE NOMBRE = UNISTR('Primavera') AND REGION = UNISTR('Magallanes y de la Ant\FFFD\FFFDrtica Chilena');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Punta Arenas'), REGION = UNISTR('Magallanes y de la Ant\00E1rtica Chilena')
    WHERE NOMBRE = UNISTR('Punta Arenas') AND REGION = UNISTR('Magallanes y de la Ant\FFFD\FFFDrtica Chilena');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('R\00EDo Verde'), REGION = UNISTR('Magallanes y de la Ant\00E1rtica Chilena')
    WHERE NOMBRE = UNISTR('R\FFFD\FFFDo Verde') AND REGION = UNISTR('Magallanes y de la Ant\FFFD\FFFDrtica Chilena');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('San Gregorio'), REGION = UNISTR('Magallanes y de la Ant\00E1rtica Chilena')
    WHERE NOMBRE = UNISTR('San Gregorio') AND REGION = UNISTR('Magallanes y de la Ant\FFFD\FFFDrtica Chilena');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Timaukel'), REGION = UNISTR('Magallanes y de la Ant\00E1rtica Chilena')
    WHERE NOMBRE = UNISTR('Timaukel') AND REGION = UNISTR('Magallanes y de la Ant\FFFD\FFFDrtica Chilena');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
BEGIN
    UPDATE PROVIEMPLEA_DDL.COMUNAS SET NOMBRE = UNISTR('Torres del Paine'), REGION = UNISTR('Magallanes y de la Ant\00E1rtica Chilena')
    WHERE NOMBRE = UNISTR('Torres del Paine') AND REGION = UNISTR('Magallanes y de la Ant\FFFD\FFFDrtica Chilena');
    IF SQL%ROWCOUNT <> 1 THEN
        RAISE_APPLICATION_ERROR(-20015, 'Expected one damaged commune row to repair.');
    END IF;
END;
/
COMMIT;
