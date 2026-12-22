# Contrato inicial: autenticación y validación municipal

Primer corte implementado en ASP.NET Core. El API queda bajo `/api/v1`, consume y responde JSON, y conserva los nombres de campos principales del API legado. La referencia de origen y sus diferencias pendientes están en [MIGRATION-INVENTORY.md](MIGRATION-INVENTORY.md).

La interfaz Razor incluye `/login`, registro, perfil laboral de talento, `/empresa/inicio`, `/empresa/perfil`, vitrina y seguimiento de solicitudes, además de las áreas de revisión Admin/Asesor. Las funciones de empresa requieren rol Empresa y, para selección, estado municipal `Validada`. Vitrina permite explorar perfiles ciegos y solicitar intermediación; empresa y talento consultan el historial de estados de sus solicitudes. Admin/Asesor actualiza estados y notas internas.

## Endpoints

| Método y ruta | Acceso | Respuesta satisfactoria |
|---|---|---|
| `POST /api/v1/auth/login` | Público; 10 intentos por minuto/IP y bloqueo por cuenta tras 5 intentos fallidos durante 15 minutos (desbloqueo automático, sin bloqueo por IP) | `200` con JWT y usuario para una cuenta habilitada; `401` con mensaje genérico para credenciales inválidas, también durante el bloqueo; `403` para credenciales correctas de una empresa aún no validada, con el estado municipal en `data` y sin emitir JWT. |
| `POST /api/v1/auth/register/talento` | Público | `201`; queda en estado `Pendiente`. Correo duplicado: `409`. |
| `GET /api/v1/auth/register/empresa/catalogos` | Público | `200` con rubros, tipos de empresa y catálogo de comunas. |
| `POST /api/v1/auth/register/empresa` | Público | `201`; crea usuario, empresa, asociación e historial inicial en una transacción. Correo/RUT duplicado: `409`; referencias inválidas: `400`. Requiere datos de contacto y empresa, comuna válida y aceptación de términos. La cuenta queda pendiente y no puede iniciar sesión hasta ser validada. |
| `GET /api/v1/admin/usuarios` | JWT, rol `admin` | `200`, respuesta paginada; filtros `rol` y `estado_validacion`, parámetros `page` (1+) y `limit` (1-100). |
| `PATCH /api/v1/admin/usuarios/{id}/validar` | JWT, rol `admin` | `200`; permite `Pendiente`, `Aprobado` o `Rechazado`; usuario inexistente: `404`. |
| `/api/v1/talento/perfil`, `/experiencia`, `/certificado-residencia`, `/curriculum` | JWT, rol `talento` | Consulta y actualización del perfil y experiencia; certificado y currículum solo son descargables por su propietario o Admin. El currículum acepta únicamente PDF de hasta 5 MB con firma válida. |
| `/api/v1/empresa/perfil` | JWT, rol `empresa`, empresa `Validada` | Consulta/actualización del perfil de empresa; la edición no cambia el estado municipal. |
| `/api/v1/empresa/vitrina[/{id}]`, `/api/v1/empresa/solicitudes` | JWT, rol `empresa`, empresa `Validada` | CV ciego de talentos aprobados y gestión de solicitudes por empresa. Si una empresa deja de estar validada, su token vigente recibe `401`. |
| `/api/v1/talento/solicitudes` | JWT, rol `talento` | Consulta de solicitudes propias. |
| `/api/v1/admin/talentos/pendientes`, `/api/v1/admin/solicitudes` | JWT, roles `admin` o `asesor` según la operación | Revisión de certificados y seguimiento de solicitudes OMIL. |
| `PATCH /api/v1/admin/usuarios/{id}/contratado` | JWT, rol `admin` | Marca o desmarca el indicador interno de contratación de un talento; usuario inexistente o sin perfil: `404`. |

Ejemplo de registro de empresa, usando JSON:

```json
{
  "correo": "contacto@empresa.cl",
  "password": "Password123",
  "rut_empresa": "76543210-K",
  "nombre_empresa": "Empresa de ejemplo",
  "id_rubro": 1,
  "id_tipo_empresa": 1,
  "nombres_contacto": "María José",
  "apellidos_contacto": "Rojas",
  "cargo_contacto": "Jefa de Personas",
  "telefono_contacto": "+56 9 1234 5678",
  "direccion": "Av. Providencia 1234, oficina 501",
  "id_comuna": 1,
  "telefono_empresa": "+56 2 2345 6789",
  "sitio_web": "https://www.empresa.cl",
  "descripcion": "Descripción de la empresa",
  "acepta_terminos": true
}
```

El rubro, tipo, comuna y contacto son obligatorios; no se asignan catálogos por defecto. Obtén los IDs de `/api/v1/auth/register/empresa/catalogos`; los IDs de comuna son claves internas generadas en Oracle, no códigos CUT. Antes de migrar datos, revisar unicidad de correo/RUT y normalizar correos a minúsculas; no convertir a minúsculas los hashes bcrypt ni contraseñas.

## Talento, vitrina y selección

- Una cuenta de talento pendiente puede completar nombre, RUT, teléfono y experiencia, y cargar un certificado de residencia PDF/Word/JPG/PNG de hasta 5 MB. Se almacena fuera de `wwwroot`; la aprobación se rechaza mientras falten el perfil o el certificado.
- La empresa nueva queda `Pendiente`; el acceso de la cuenta se guarda de forma independiente. Admin puede validar, rechazar o solicitar contacto. El primer rechazo permite una corrección y un reenvío; el rechazo posterior conduce a `Requiere contacto`. Las decisiones quedan en `HISTORIAL_VALIDACION_EMPRESA`.
- Para autenticación de empresa, primero se validan correo y contraseña. Si son incorrectos, el mensaje no revela si existe una empresa. Si son correctos pero el estado municipal no es `Validada`, Razor informa `Pendiente`, `Rechazada` o `Requiere contacto` y no crea cookie de sesión; el API responde `403` con estado, empresa y último motivo/comentario disponibles, sin token. Cuando la empresa está `Validada`, el primer ingreso puede mostrar la fecha de validación registrada en el historial.
- La pantalla de rechazo deriva a contacto municipal. El reenvío disponible actualmente requiere el flujo autenticado; no se ha integrado correo transaccional ni enlace seguro por email, por lo que las pantallas no afirman que se haya enviado una notificación.
- Tras autenticarse, la navegación empresa muestra Inicio, Perfil de la empresa, Vitrina de talentos, Solicitudes y Mi cuenta. Vitrina y Solicitudes están implementadas y requieren empresa validada además del rol. Mi cuenta continúa pendiente; el perfil permite editar la información empresarial.
- El RUT se persiste normalizado y se formatea como `12.345.678-5` solo para presentación en Perfil e Inicio. La vista obtiene los nombres de Rubro y Tipo desde los IDs canónicos del catálogo de aplicación, evitando que etiquetas dañadas de Oracle se presenten en esas dos pantallas; la base de datos puede repararse con `016-repair-company-catalog-unicode.sql`.
- El CV ciego expone un ID opaco y experiencias estructuradas (lugar de trabajo, cargo y fechas). No expone identidad ni campos de texto libre como resumen o descripción, porque podrían incluir datos identificatorios.
- Las solicitudes usan los estados `Solicitado`, `Contactado`, `Entrevista`, `Seleccionado`, `No seleccionado` y `Cerrado`. Solo Admin/Asesor modifica estado y notas internas. El grafo permitido es `Solicitado → Contactado/Cerrado`; `Contactado → Entrevista/No seleccionado/Cerrado`; `Entrevista → Seleccionado/No seleccionado/Cerrado`; los estados finales permiten únicamente `Cerrado`. Empresa y talento consultan el historial de estados de sus solicitudes, nunca las notas ni el actor interno.
- La solicitud registra eventos de creación, cambio de estado y edición de nota interna en `HISTORIAL_SOLICITUD_TALENTO`; las notas se entregan solo al endpoint/página de seguimiento OMIL.
- El esquema adicional de validación está en [013-company-validation-flow.sql](../src/ProviEmplea.Web/Data/Schema/013-company-validation-flow.sql) y el catálogo de comunas en [014-seed-communes.sql](../src/ProviEmplea.Web/Data/Schema/014-seed-communes.sql). `015-repair-commune-unicode.sql` repara datos de comunas existentes y `016-repair-company-catalog-unicode.sql` restablece rubros/tipos por ID; aplicar estos scripts de reparación solo si los datos de la instalación están dañados. Son scripts incrementales/bootstrap, no migraciones EF versionadas.

## Autenticación

- Los tokens nuevos usan HMAC-SHA256, issuer y audience requeridos, vencimiento configurable y claims de usuario/rol; los tokens emitidos a empresas validadas incluyen también el estado municipal. Las empresas no validadas no reciben token.
- Cada solicitud autenticada vuelve a validar que el usuario exista, conserve el rol emitido y, para empresas, siga asociada a una empresa `Validada`; un cambio invalida inmediatamente la sesión con `401`.
- Si una navegación a una página web protegida no tiene sesión válida (incluido un token de navegador expirado o inválido), la respuesta `401` redirige a `/`. Los endpoints `/api` conservan `401` y `403` sin reejecutar la página HTML de error.
- En desarrollo el contrato OpenAPI JSON se publica en `/openapi/v1.json`; no se configuran formatters XML.
- Los IDs de rol se conservan: Admin `1`, Talento `2`, Empresa `3`. Los nombres de rol (`admin`, `talento`, `empresa`) se emiten como claims para autorización.
- El token legado no necesariamente contiene issuer/audience; no se acepta automáticamente. Consumidores y despliegue deben coordinar un cambio de token.
- El endpoint de API devuelve el bearer token en JSON para clientes REST autorizados. No almacenar tokens de navegador en `localStorage`/`sessionStorage`; Razor guarda el token en cookie `HttpOnly`, `Secure` fuera de Development, `SameSite=Strict`, y protege formularios con antifalsificación.
- Refresh/revocación y coexistencia durante la transición no están implementados; definirlos antes de aprobar el contrato externo para producción.
- Las contraseñas nuevas usan bcrypt con costo 10, compatible en formato con bcryptjs; debe comprobarse con hashes ficticios generados por el legado antes de habilitar migración de cuentas.

## Persistencia y despliegue

El modelo y los scripts bootstrap Oracle ([001-authentication.sql](../src/ProviEmplea.Web/Data/Schema/001-authentication.sql) y [002-talent-selection.sql](../src/ProviEmplea.Web/Data/Schema/002-talent-selection.sql)) cubren autenticación, perfiles y selección. Ambos son de ejecución única en un esquema vacío; todavía no reemplazan las migraciones EF Core versionadas exigidas por el spec. La identidad runtime no debe recibir permisos DDL. Las operaciones con datos requieren Oracle y parámetros JWT válidos al arrancar. dotConnect debe activarse por NuGet/Visual Studio o cargando `Devart:LicenseKey` desde configuración secreta.
