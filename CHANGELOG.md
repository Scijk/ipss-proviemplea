# Changelog

Los cambios relevantes del proyecto se registran aquí. Las fechas corresponden al registro de avance, no a una versión liberada.

## [Unreleased] - 2026-12-12

### Añadido

- Panel de Administración con resumen y bandeja visual conjunta para talentos y empresas, directorio de cuentas administradoras y navegación lateral; conecta las revisiones existentes y distingue explícitamente las funciones del mockup aún no implementadas.
- Migración idempotente `018-employee-advisor-role.sql` y fixture local `019-local-advisor-account.sql` para diferenciar los roles Administrador y Asesor y probar ambos con cuentas ficticias.
- Primera vertical funcional para perfil mínimo de talento, certificado de residencia, perfil de empresa, vitrina CV ciego y solicitudes con seguimiento Admin/OMIL.
- Script Oracle bootstrap `002-talent-selection.sql`.
- Flujo de registro de empresa en tres pasos y validación municipal con estados `Pendiente`, `Rechazada`, `Requiere contacto` y `Validada`; historial de decisiones, reenvío único tras el primer rechazo y bloqueo de vitrina/solicitudes hasta validar.
- Datos de dirección, comuna, contacto, teléfono, sitio web y aceptación versionada de términos en el registro/perfil empresarial.
- Catálogo nacional de 346 comunas en 16 regiones y carga idempotente en `014-seed-communes.sql`.
- Carga del catálogo de comunas con `UNISTR` y script `015-repair-commune-unicode.sql` para corregir tildes dañadas por una codificación SQL incompatible.
- Revisión Admin de empresas y páginas placeholder legales identificadas como borradores.
- Endpoints para consultar los catálogos de registro de empresa y scripts locales de grants DML y sinónimos Oracle.
- Bootstrap local de una sola ejecución para crear la primera cuenta Admin desde una terminal segura, con confirmación de contraseña y bloqueo transaccional si ya existe un administrador activo.
- Seed Oracle local `017-local-test-accounts.sql` con cuentas ficticias para admin/funcionario, talento aprobado/pendiente y empresa validada/pendiente, más una solicitud de prueba; scripts de validación y limpieza alineados con esos fixtures.
- Instalador PowerShell `setup-local.ps1` para iniciar/verificar Oracle local, detectar esquemas vacíos/completos, crear usuarios locales con contraseñas aleatorias guardadas en User Secrets y aplicar esquema, grants, sinónimos y datos de prueba en orden.
- [Estado de la migración](docs/ESTADO-MIGRACION.md), con funcionalidades implementadas, brechas, decisiones provisionales y validaciones realizadas.

### Cambiado

- El inicio de sesión de Admin abre su panel y el de Asesor abre la bandeja. Ambos roles pueden revisar y actualizar casos; solo Admin puede administrar funcionarios y ver el resumen. Las páginas y endpoints aplican los mismos permisos.
- La bandeja y los detalles de revisión se ajustaron a la estructura de los mockups: pestañas Talentos/Empresas, filas de casos, datos de identidad, vista previa del certificado, datos empresariales e historial disponible. El SLA y la asignación no se simulan; el checklist del SII se confirma al aprobar, pero sus respuestas, fecha y captura aún no se persisten.
- El alta de cuenta administradora vuelve al directorio. El directorio muestra ambos roles; invitaciones, edición y desactivación siguen pendientes.
- Las empresas nuevas quedan pendientes de validación municipal; las existentes se preservan como validadas. Este estado se mantiene separado del estado de acceso de `USUARIOS`.
- El formulario de empresa valida el RUT y lo formatea al escribir, agrupa comunas por región, y normaliza sitios web sin protocolo a HTTPS.
- El registro de empresa incorpora un panel lateral institucional con los tres pasos y su estado dinámico, homologado con el registro de talento y adaptable a móviles.
- La confirmación de registro muestra la empresa y correo asociados, el estado pendiente y los siguientes pasos; no promete plazos ni correos automáticos aún no implementados.
- El login presenta el estado municipal de empresas (`Pendiente`, `Rechazada` o `Requiere contacto`) solo tras validar las credenciales y bloquea la emisión de sesión/token hasta `Validada`. Las credenciales incorrectas conservan una respuesta genérica.
- Las respuestas HTTP 401 de páginas web redirigen al inicio; las respuestas 401 de `/api` mantienen su contrato HTTP para clientes REST.
- El espacio autenticado de empresa ofrece Inicio, Perfil, Vitrina, Solicitudes y Mi cuenta. Perfil está disponible; Vitrina, Solicitudes y Mi cuenta muestran una pantalla “Estamos trabajando”. La restricción de acceso a funciones de selección se mantiene en el servidor.
- El login muestra un aviso de aprobación en el primer ingreso cuando la empresa ya fue validada. La confirmación de registro y el login no prometen correo automático, pues el servicio de correo aún no está integrado.
- El perfil de empresa y el inicio muestran el RUT con formato chileno sin cambiar el valor almacenado, y usan nombres canónicos para rubros/tipos; `016-repair-company-catalog-unicode.sql` repara etiquetas existentes afectadas por codificación del cliente SQL.
- CV ciego excluye campos de texto libre para reducir el riesgo de exposición accidental de PII.
- `013-company-validation-flow.sql` amplía `EMPRESAS` y `USUARIOS_EMPRESA`, y crea `COMUNAS` e `HISTORIAL_VALIDACION_EMPRESA`.
- README, CHANGELOG, spec Oracle, guía local, estado de migración y contrato API actualizados con esquema, flujo, ejecución y operación de grants/sinónimos.
- La guía local ahora documenta el instalador, sus opciones, credenciales gestionadas, esquema parcial y limitaciones de uso de la imagen Oracle de terceros.

### Seguridad y permisos

- `PROVIEMPLEA_DDL` conserva propiedad de tablas, índices y restricciones; `PROVIEMPLEA` runtime recibe únicamente `SELECT`, `INSERT`, `UPDATE` y `DELETE`.
- Los sinónimos privados del esquema runtime apuntan a los objetos de `PROVIEMPLEA_DDL`; los scripts `005` y `009` deben volver a ejecutarse tras añadir tablas.

### Validación

- Aplicados `013` y `014` en Oracle 19c local; restricciones habilitadas; 346 comunas/16 regiones sin duplicados.
- Reparadas 205 etiquetas de comuna/región dañadas en Oracle; las 346 entradas coinciden ahora exactamente con `RegionComunas.json` y conservan sus IDs.
- Aplicados grants y sinónimos de `COMUNAS` e `HISTORIAL_VALIDACION_EMPRESA`; `/health/ready` y consulta del catálogo desde la aplicación correctos.
- Instalador local parseado y ejecutado contra Oracle saludable con esquema completo: omitió scripts de creación, aplicó seeds, grants y sinónimos, cargó los fixtures; .NET reconoció las claves de User Secrets y `git diff --check` pasó.
- Build Release .NET 10 sin advertencias; login y smoke tests contra Oracle local confirmaron los redirects y permisos de Admin/Asesor, el directorio de funcionarios, ambas bandejas y los dos detalles de revisión. Se corrigieron expresiones EF/Oracle con incompatibilidad de charset detectadas durante estas pruebas.
- Sintaxis JavaScript y `git diff --check` correctos.
- Pendientes: pruebas automatizadas del flujo de punta a punta, migraciones EF versionadas, validación legal/institucional del catálogo y paridad completa con el prototipo.
