# Changelog

Los cambios relevantes del proyecto se registran aquí. Las fechas corresponden al registro de avance, no a una versión liberada.

## [Unreleased] - 2026-12-21

### Añadido

- Bloqueo de inicio de sesión por cuenta: tras 5 intentos fallidos la cuenta se bloquea 15 minutos con desbloqueo automático, sin bloqueo por IP (el límite de 10 por minuto por IP se mantiene). Mensaje genérico durante el bloqueo. Migración idempotente `025-login-lockout.sql` (`INTENTOS_FALLIDOS`, `BLOQUEADO_HASTA` en `USUARIOS`), aplicada por `setup-local.ps1`, pruebas unitarias de la política y pruebas del flujo de `AuthService.LoginAsync` sobre SQLite en memoria.
- Pantalla de error con diseño del prototipo (404/500), cabecera y pie públicos actuales, identificador de referencia y recuperación hacia la cuenta según rol; errores de API conservan Problem Details.
- Solicitudes empresariales con contadores reales, filtro por estado, tabla responsiva de perfiles ciegos e historial desplegable; se fijaron los anchos de columna para alinear estados, fechas e historial. La gestión de usuarios de empresa del prototipo es un placeholder.
- Centro de ayuda `/talento/ayuda` con preguntas sobre perfil, documentos, privacidad y solicitudes; se omitieron cifras, plazos y datos de contacto no verificados del prototipo.
- Nueva página de inicio (landing) con presentación, cómo funciona, valor del CV ciego, beneficios, preguntas frecuentes y llamado final, con layout propio `_LandingLayout`, `wwwroot/css/landing.css` e imagen de portada. Se omitieron métricas y alianzas de empresas del prototipo por no ser datos reales.
- Perfil de talento: competencias e idiomas adicionales mediante texto (con nivel para el idioma), reutilizando entradas existentes sin distinguir mayúsculas y con máximo 10 por envío; el indicador Ley 21.015 es ahora una casilla; el certificado de residencia guardado se muestra con vista previa y descarga (`?handler=Certificado`).
- `wwwroot/js/rut-format.js`: formateo del RUT en tiempo real en los formularios; el RUT se muestra con formato en el perfil y las pantallas de Admin (bandeja, solicitudes, funcionarios, talentos, empresas); la búsqueda de la bandeja ignora puntos y guion.
- `023-repair-catalog-unicode.sql` (reejecutable) para reparar valores con carácter de reemplazo U+FFFD en rubros, tipos, competencias, idiomas y resúmenes de talento.
- Página privada `/talento/cv-ciego`, que presenta formación, experiencia, competencias, idiomas y preferencias sin identidad ni textos libres; puede imprimirse/guardarse como PDF desde el navegador.
- Carga del CV propio en PDF (máximo 5 MB) desde el perfil, con validación de firma de archivo, almacenamiento privado y enlaces para ver/descargar. Endpoints autenticados `POST/GET /api/v1/talento/curriculum`.
- Directorio de talentos para Admin y acción para marcar/desmarcar contratado; endpoint `PATCH /api/v1/admin/usuarios/{id}/contratado` restringido a Admin.
- Proyecto `tests/ProviEmplea.UnitTests` con pruebas unitarias y HTTP de validaciones de RUT/perfil, tipo de CV, landing y acceso anónimo a API protegida.
- Verificación de integridad de fixtures en `setup-local.ps1` (membresías de empresa con rol `empresa`; funcionarios sin rol empresa/talento).
- `docs/ESTADO-PROYECTO.md` (antes `ESTADO-MIGRACION.md`).
- Documentación del licenciamiento Devart (trial con vigencia limitada, licencia final municipal, reemplazo de `Devart:LicenseKey`) en `docs/GUIA-ENTORNO-LOCAL.md` y `MIGRATION-SPEC.md`; sección "Próximo release" en `docs/ESTADO-PROYECTO.md` con correo transaccional, recuperación de contraseña, invitaciones y demás funciones pendientes.

- Modales de decisión para la revisión de empresas según los flujos B5/B6 del mockup: aprobación con resumen de verificaciones y nota interna; no aprobación por motivo corregible o de fondo, con sus consecuencias explicadas. La solicitud de respaldo permanece señalada como pendiente.
- El modal “No aprobar” ahora presenta motivos predefinidos agrupados por tipo, seleccionables con radio buttons; el comentario es el único campo de texto editable y el motivo se resuelve en servidor desde una lista permitida.
- Página genérica de error para fallos del servidor/servicios y códigos HTTP sin cuerpo; no expone detalles internos, registra la referencia en logs y mantiene respuestas Problem Details para API.
- Panel de Administración con resumen y bandeja visual conjunta para talentos y empresas, directorio de cuentas administradoras y navegación lateral; conecta las revisiones existentes y distingue explícitamente las funciones del mockup aún no implementadas.
- Asignación exclusiva de casos de talento y empresa para Administradores y Asesores, con pestaña “Mis casos tomados”, liberación por quien lo tomó o por un Administrador y bitácora de toma/liberación/cierre.
- Migración Oracle `020-review-case-assignment.sql` para guardar el funcionario asignado, fecha de toma e historial de asignaciones; el instalador local detecta y aplica esta migración a esquemas existentes.
- Migración idempotente `018-employee-advisor-role.sql` y fixture local `019-local-advisor-account.sql` para diferenciar los roles Administrador y Asesor y probar ambos con cuentas ficticias.
- Primera vertical funcional para perfil mínimo de talento, certificado de residencia, perfil de empresa, vitrina CV ciego y solicitudes con seguimiento Admin/OMIL.
- Perfil laboral de talento con educación, perfeccionamiento, competencias, idiomas, preferencias y visibilidad restringida del indicador Ley 21.015.
- Vitrina empresarial funcional con filtros, detalle CV ciego e intermediación; vistas de historial de solicitudes para empresa, talento y Admin/Asesor.
- Migraciones Oracle `021-talent-profile-parity.sql` y `022-recruitment-request-history.sql`; el historial distingue eventos de estado y notas internas que solo puede consultar OMIL.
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
- [Estado del proyecto](docs/ESTADO-PROYECTO.md), con funcionalidades implementadas, brechas, decisiones provisionales y validaciones realizadas.

### Cambiado

- Cabeceras de páginas públicas, confirmación de empresa y espacios autenticados alineadas con la marca y paleta actuales; términos y privacidad usan el layout público y conservan sus avisos de borrador.
- El espacio del talento usa el mismo encabezado y panel lateral fijo ("Mi perfil", "Solicitudes") que empresa y Admin; el selector de archivo del perfil se alinea con el resto de los campos.
- `setup-local.ps1`: contraseñas de 24 caracteres (Oracle 19c rechaza más de 30 con `ORA-00972`), servicio Oracle único `ORCLCDB` (otro valor falla con mensaje claro), SQL enviado como bytes UTF-8 (compatible con Windows PowerShell 5.1 y 7) y `NLS_LANG=AMERICAN_AMERICA.AL32UTF8`.
- `setup-local.ps1` espera el marcador final de DBCA además del healthcheck, elimina un posible BOM UTF-8 antes de SQL*Plus y rechaza secretos preexistentes que no apunten a `localhost:1521/ORCLCDB`.
- `019-local-advisor-account.sql`: el Asesor usa el identificador propio `a5a5a5a5-…`; el script repara bases que compartían `dddddddd-…` con la empresa validada (restaura su usuario, traslada referencias y elimina el `FUNCIONARIOS` residual).
- Los literales con acento de `017` y `021` usan `UNISTR` (en `021`, envuelto con `TO_CHAR` dentro de `UNION ALL`).
- README reescrito para describir el proyecto (qué hace, stack, estructura, inicio rápido, roles, seguridad y enlaces de documentación); la información de migración queda como referencia histórica.
- Los documentos de `docs/` (estado, guía local y spec Oracle) se actualizaron con lo anterior.
- Se confirmó que gestión de usuarios asociados a empresa era un placeholder en el prototipo (`PerfilEmpresa.jsx`: "disponible próximamente"); se registra como posible evolución, no como omisión de paridad.
- El primer paso del registro de empresa ahora incluye el enlace “Volver al login”, homologado con el registro de talento.
- El login de Administrador ahora abre la misma bandeja que Asesor; solo Administrador ve el acceso a la administración de funcionarios. La ruta anterior `/admin` redirige a la bandeja.
- La administración de funcionarios ahora comparte el panel y la navegación de la bandeja; las antiguas rutas de validación separada redirigen a sus pestañas centralizadas y se eliminó el menú administrativo duplicado.
- El RUT de la empresa en su detalle se presenta y copia en formato chileno con puntos y guion.
- Ambos roles ingresan a la bandeja común y pueden revisar y actualizar casos; solo Admin puede administrar funcionarios. Las páginas y endpoints aplican los mismos permisos.
- El detalle de empresas presenta las acciones “No aprobar” y “Aprobar” en una barra inferior; ambas abren modales. Aprobar resume las cinco verificaciones, requiere que estén marcadas y permite una nota interna que se agrega al historial. No aprobar diferencia motivos corregibles y de fondo; la solicitud de respaldo aún no está conectada.
- El modal de no aprobación muestra las opciones del mockup (tres motivos corregibles, dos de fondo y dos que requieren respaldo). La elección del motivo y el comentario se guardan juntos en el historial para acciones implementadas; solicitar respaldo no modifica el caso hasta implementar ese flujo.
- La bandeja y los detalles de revisión se ajustaron a la estructura de los mockups: pestañas Talentos/Empresas, filas de casos, datos de identidad, vista previa del certificado, datos empresariales e historial disponible. El SLA hábil no se calcula; el checklist del SII se confirma al aprobar, pero sus respuestas, fecha y captura aún no se persisten.
- El alta de cuenta administradora vuelve al directorio. El directorio muestra ambos roles; invitaciones, edición y desactivación siguen pendientes.
- Las empresas nuevas quedan pendientes de validación municipal; las existentes se preservan como validadas. Este estado se mantiene separado del estado de acceso de `USUARIOS`.
- El formulario de empresa valida el RUT y lo formatea al escribir, agrupa comunas por región, y normaliza sitios web sin protocolo a HTTPS.
- El registro de empresa incorpora un panel lateral institucional con los tres pasos y su estado dinámico, homologado con el registro de talento y adaptable a móviles.
- La confirmación de registro muestra la empresa y correo asociados, el estado pendiente y los siguientes pasos; no promete plazos ni correos automáticos aún no implementados.
- El login presenta el estado municipal de empresas (`Pendiente`, `Rechazada` o `Requiere contacto`) solo tras validar las credenciales y bloquea la emisión de sesión/token hasta `Validada`. Las credenciales incorrectas conservan una respuesta genérica.
- Las respuestas HTTP 401 de páginas web redirigen al inicio; las respuestas 401 de `/api` mantienen su contrato HTTP para clientes REST.
- El espacio autenticado de empresa ofrece Inicio, Perfil, Vitrina, Solicitudes y Mi cuenta. Perfil, Vitrina y Solicitudes están disponibles; Mi cuenta continúa pendiente. Vitrina y solicitudes requieren autorización server-side y empresa validada.
- Vitrina, detalle de talento y seguimiento de solicitudes dejaron de ser placeholders. Las partes ven únicamente eventos de estado; las notas internas se muestran a Admin/Asesor. Se implementó el grafo confirmado de estados y la interfaz ofrece solo las transiciones permitidas.
- El login muestra un aviso de aprobación en el primer ingreso cuando la empresa ya fue validada. La confirmación de registro y el login no prometen correo automático, pues el servicio de correo aún no está integrado.
- El perfil de empresa y el inicio muestran el RUT con formato chileno sin cambiar el valor almacenado, y usan nombres canónicos para rubros/tipos; `016-repair-company-catalog-unicode.sql` repara etiquetas existentes afectadas por codificación del cliente SQL.
- CV ciego excluye campos de texto libre para reducir el riesgo de exposición accidental de PII.
- `013-company-validation-flow.sql` amplía `EMPRESAS` y `USUARIOS_EMPRESA`, y crea `COMUNAS` e `HISTORIAL_VALIDACION_EMPRESA`.
- README, CHANGELOG, spec Oracle, guía local, estado de migración y contrato API actualizados con esquema, flujo, ejecución y operación de grants/sinónimos.
- La guía local ahora documenta el instalador, sus opciones, credenciales gestionadas, esquema parcial y limitaciones de uso de la imagen Oracle de terceros.

### Corregido

- `/talento/perfil` fallaba con `No coercion operator is defined between types 'System.Int32' and 'System.Boolean'`: los booleanos `NUMBER(1)` (`Funcionario.Active`, `TalentProfile.DisabilityProgramOptIn`) usan un `ValueConverter<bool,int>` explícito y la consulta del perfil carga la entidad.
- Tildes y ñ dañadas (U+FFFD) en catálogos y datos de prueba por ejecutar `sqlplus` sin codificación UTF-8.
- QA-002: colisión de identificador entre los fixtures de la empresa validada y el Asesor, que dejaba la empresa sin usuario elegible.
- QA-003: el instalador usa un único servicio `ORCLCDB` y valida el destino efectivo de secretos preexistentes; rechaza claves duplicadas/contradictorias antes de modificar Oracle.
- QA-004: el instalador fallaba en Windows PowerShell 5.1 por `StandardInputEncoding`.
- QA-005: contraseñas generadas de 48 caracteres incompatibles con Oracle 19c.
- `021-talent-profile-parity.sql` fallaba con `ORA-12704` por mezclar `UNISTR` y literales en un `UNION ALL`.
- Carga del CV: `ARCHIVOS_TALENTO` solo aceptaba `comprobante_residencia`, por lo que la carga del CV fallaba con `ORA-02290`. Nuevo script reejecutable `024-talent-resume-document-type.sql` que permite `cv`; el instalador lo aplica tras `023`.
- QA-006: los RUT ficticios de los dos talentos y las dos empresas ahora tienen dígito verificador válido; la limpieza identifica las empresas ficticias por ID, no por la sola coincidencia de RUT.
- Las respuestas `403` de endpoints API con métodos distintos de GET ya no se reejecutan como páginas HTML ni terminan convertidas en `400`; las páginas web mantienen la pantalla pública de error.
- Almacenamiento de archivos: se mantiene en disco (`FileStorage:RootPath` o `App_Data/Uploads`). Queda pendiente confirmar la forma de almacenamiento institucional por ambiente, respaldo y despliegue (ver `docs/ESTADO-PROYECTO.md`).
- QA-009: `auth-write` separa usuarios autenticados por `NameIdentifier` y conserva la partición por IP para solicitudes anónimas.
- QA-010: el directorio de funcionarios muestra la confirmación después del alta de Administrador.
- QA-011: la descarga privada del currículum usa `Cache-Control: no-store` para devolver la versión reemplazada.
- QA-012: se restauró `UseRateLimiter()` después de detectar que QA lo había omitido al reordenar autenticación; una prueba dirigida cubre login, anónimos y dos identidades autenticadas.

### Seguridad y permisos

- Bloqueo temporal de inicio de sesión por cuenta: tras 5 intentos fallidos la cuenta se bloquea 15 minutos con desbloqueo automático (sin bloqueo por IP). Columnas `INTENTOS_FALLIDOS` y `BLOQUEADO_HASTA` en `USUARIOS` mediante `025-login-lockout.sql` (reejecutable). Regla en `Services/LoginLockoutPolicy.cs`, con pruebas en `LoginLockoutPolicyTests.cs`.
- Mitigación de dependencias NuGet para GHSA-jhxf-6qff-p2jg / CVE-2026-128145: `Microsoft.Bcl.Cryptography`, `JwtBearer` y `OpenApi` están en `10.0.16`; `dotnet list package --vulnerable` no reporta paquetes. La estación ejecuta este proyecto con `Microsoft.NETCore.App` y `Microsoft.AspNetCore.App` `10.0.16`, aunque conserva runtimes antiguos instalados que deben administrarse por separado. La auditoría NuGet no evalúa vulnerabilidades del runtime.

- `PROVIEMPLEA_DDL` conserva propiedad de tablas, índices y restricciones; `PROVIEMPLEA` runtime recibe únicamente `SELECT`, `INSERT`, `UPDATE` y `DELETE`.
- Los sinónimos privados del esquema runtime apuntan a los objetos de `PROVIEMPLEA_DDL`; los scripts `005` y `009` deben volver a ejecutarse tras añadir tablas.
- Revocación de sesiones JWT: en cada token válido (`OnTokenValidated`) se consulta la base de datos (`SessionValidator`). Se invalida la sesión si el usuario fue eliminado, cambió de rol o su empresa ya no está validada. Sin cambios de esquema.
- Pruebas de autorización de API (`ApiAuthorizationTests`): sin token, firma ajena, token expirado, audiencia incorrecta y token mal formado responden 401.

### Validación

- Regresión QA final: 78 pruebas aprobadas (48 unitarias, 25 de integración con Oracle y 5 funcionales Playwright), sin fallos ni omisiones; compilación sin advertencias y auditoría NuGet directa/transitiva sin paquetes vulnerables.
- Cierre definitivo: 85 pruebas aprobadas (48 unitarias, 28 de integración/Oracle y 9 funcionales Playwright) en ejecuciones controladas; CP-043 y CP-062 aprobados posteriormente por el ensayo manual informado.

- Aplicados `013` y `014` en Oracle 19c local; restricciones habilitadas; 346 comunas/16 regiones sin duplicados.
- Aplicado `020-review-case-assignment.sql` en Oracle 19c local; grants/sinónimos actualizados; health check y smoke tests autenticados de toma, pestaña de casos propios y liberación por titular/Admin correctos.
- Reparadas 205 etiquetas de comuna/región dañadas en Oracle; las 346 entradas coinciden ahora exactamente con `RegionComunas.json` y conservan sus IDs.
- Aplicados grants y sinónimos de `COMUNAS` e `HISTORIAL_VALIDACION_EMPRESA`; `/health/ready` y consulta del catálogo desde la aplicación correctos.
- Instalador local parseado y ejecutado contra Oracle saludable con esquema completo: omitió scripts de creación, aplicó seeds, grants y sinónimos, cargó los fixtures; .NET reconoció las claves de User Secrets y `git diff --check` pasó.
- Build Release .NET 10 sin advertencias; login y smoke tests contra Oracle local confirmaron los redirects y permisos de Admin/Asesor, el directorio de funcionarios, ambas bandejas y los dos detalles de revisión. Se corrigieron expresiones EF/Oracle con incompatibilidad de charset detectadas durante estas pruebas.
- Sintaxis JavaScript y `git diff --check` correctos.
- Pendientes: migraciones EF versionadas, validación legal/institucional del catálogo, decisiones de contenido confirmadas por OMIL y paridad completa con el prototipo.





