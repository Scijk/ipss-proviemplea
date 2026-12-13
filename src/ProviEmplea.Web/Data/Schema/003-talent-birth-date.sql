-- 003: fecha de nacimiento del talento (registro en dos pasos).
-- Ejecutar una sola vez, después de 001 y 002.
-- Es NULL para no romper perfiles creados antes de este cambio; el registro nuevo la exige.
ALTER TABLE TALENTOS ADD (FECHA_NACIMIENTO DATE NULL);
