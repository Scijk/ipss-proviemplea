# Changelog

Los cambios relevantes del proyecto se registran aquí. Las fechas corresponden al registro de avance, no a una versión liberada.

## [Unreleased] - 2026-12-12

### Añadido

- Primera vertical funcional para perfil mínimo de talento, certificado de residencia, perfil de empresa, vitrina CV ciego y solicitudes con seguimiento Admin/OMIL.
- Script Oracle bootstrap `002-talent-selection.sql`.
- Flujo de registro de empresa en tres pasos y validación municipal con estados `Pendiente`, `Rechazada`, `Requiere contacto` y `Validada`; historial de decisiones, reenvío único tras el primer rechazo y bloqueo de vitrina/solicitudes hasta validar.
- Datos de dirección, comuna, contacto, teléfono, sitio web y aceptación versionada de términos en el registro/perfil empresarial.
- Catálogo nacional de 346 comunas en 16 regiones y carga idempotente en `014-seed-communes.sql`.
- Revisión Admin de empresas y páginas placeholder legales identificadas como borradores.
- Endpoints para consultar los catálogos de registro de empresa y scripts locales de grants DML y sinónimos Oracle.
- [Estado de la migración](docs/ESTADO-MIGRACION.md), con funcionalidades implementadas, brechas, decisiones provisionales y validaciones realizadas.

### Cambiado

- Las empresas nuevas quedan pendientes de validación municipal; las existentes se preservan como validadas. Este estado se mantiene separado del estado de acceso de `USUARIOS`.
- CV ciego excluye campos de texto libre para reducir el riesgo de exposición accidental de PII.
- `013-company-validation-flow.sql` amplía `EMPRESAS` y `USUARIOS_EMPRESA`, y crea `COMUNAS` e `HISTORIAL_VALIDACION_EMPRESA`.
- README, CHANGELOG, spec Oracle, guía local, estado de migración y contrato API actualizados con esquema, flujo, ejecución y operación de grants/sinónimos.

### Seguridad y permisos

- `PROVIEMPLEA_DDL` conserva propiedad de tablas, índices y restricciones; `PROVIEMPLEA` runtime recibe únicamente `SELECT`, `INSERT`, `UPDATE` y `DELETE`.
- Los sinónimos privados del esquema runtime apuntan a los objetos de `PROVIEMPLEA_DDL`; los scripts `005` y `009` deben volver a ejecutarse tras añadir tablas.

### Validación

- Aplicados `013` y `014` en Oracle 19c local; restricciones habilitadas; 346 comunas/16 regiones sin duplicados.
- Aplicados grants y sinónimos de `COMUNAS` e `HISTORIAL_VALIDACION_EMPRESA`; `/health/ready` y consulta del catálogo desde la aplicación correctos.
- Build .NET 10 y `git diff --check` correctos.
- Pendientes: pruebas automatizadas del flujo de punta a punta, migraciones EF versionadas, validación legal/institucional del catálogo y paridad completa con el prototipo.
