# Spec local de base de datos Oracle

## Estado

- Motor validado en Docker: Oracle Database 19c, imagen `doctorkirk/oracle-19c:latest`, Release 19.9.1.0.0.
- El contenedor inició con SID `ORCLCDB`, puerto `1521` y estado `OPEN`.
- Esta imagen es una distribución de terceros. Sirve para pruebas locales, pero no está aprobada como distribución institucional ni reemplaza una imagen oficial construida con binarios licenciados.
- Objetivo institucional: Oracle Database 19c con imagen oficial construida desde medios autorizados.
- Validación base anterior a las migraciones `021`/`022`: 34 tablas visibles en el propietario, 4 roles (admin, talento, empresa y asesor), 6 estados de seguimiento y 13 tablas principales del modelo completo.
- Validación realizada: la cuenta runtime puede leer e insertar/actualizar/eliminar con rollback; una creación de tabla DDL fue rechazada con `ORA-01031`.

## Distribución Docker

Usar `setup-local.ps1` desde PowerShell para iniciar o detectar el contenedor y aplicar el esquema local en orden:

```powershell
.\setup-local.ps1
```

El instalador genera `.env` con una contraseña aleatoria solo si necesita crear el contenedor; el archivo está excluido de Git. Para inspección manual del contenedor:

```powershell
docker logs -f ipss-oracle19c
docker exec ipss-oracle19c bash -lc 'export ORACLE_SID=ORCLCDB; export ORACLE_HOME=/opt/oracle/product/19c/dbhome_1; export PATH=$ORACLE_HOME/bin:$PATH; sqlplus / as sysdba'
```

No versionar `.env`, contraseñas, volúmenes ni binarios Oracle.

## Seguridad de instalación

La configuración local propuesta separa:

- `PROVIEMPLEA_DDL`: propietario del esquema; crea tablas, índices y restricciones.
- `PROVIEMPLEA`: cuenta runtime; recibe únicamente `SELECT`, `INSERT`, `UPDATE` y `DELETE`.

La aplicación no se conecta como `SYS`, `SYSTEM`, `SYSDBA` ni usa la cuenta propietaria en runtime.

### Grants DML y sinónimos

Los siguientes scripts se ejecutan como `SYS`/`SYSTEM` en el contenedor local (o por una cuenta con privilegios equivalentes); no se ejecutan desde la aplicación:

- `005-local-runtime-grants.sql` recorre las tablas del propietario `PROVIEMPLEA_DDL` y concede al usuario `PROVIEMPLEA` únicamente `SELECT`, `INSERT`, `UPDATE` y `DELETE`. No concede privilegios DDL ni privilegios de sistema.
- `009-local-runtime-synonyms.sql` crea en el esquema runtime un sinónimo privado por cada tabla de `PROVIEMPLEA_DDL`. Así EF/Devart puede usar nombres de tabla sin prefijo y los objetos continúan siendo propiedad del usuario DDL. El script reemplaza los sinónimos existentes de las tablas que recorre.

Al añadir objetos en una migración, se deben volver a ejecutar ambos scripts para incluir las tablas nuevas en grants y sinónimos. Los scripts locales se pueden volver a ejecutar: grants repetidos se actualizan y los sinónimos son reemplazados. Para una instalación institucional, trasladar estos permisos a scripts de despliegue revisados y usar los usuarios/roles aprobados; no copiar contraseñas locales.

Validación local del 12 de diciembre de 2026, anterior a `021`/`022`: se observaron 34 tablas en `PROVIEMPLEA_DDL`, 136 grants de tabla runtime (cuatro privilegios DML por tabla) y 34 sinónimos privados en `PROVIEMPLEA`, cada uno apuntando a la tabla homónima del propietario. Las nuevas tablas `COMUNAS` y `HISTORIAL_VALIDACION_EMPRESA` tienen cuatro grants DML cada una y su sinónimo correspondiente. La aplicación pudo leer el catálogo con las credenciales runtime. `021` y `022` aún requieren aplicarse y validarse en Oracle local antes de considerar actualizados los grants/sinónimos y el inventario.

Desde PowerShell, con Docker levantado:

```powershell
Get-Content src\ProviEmplea.Web\Data\Schema\005-local-runtime-grants.sql -Raw |
  docker exec -i ipss-oracle19c bash -lc 'export ORACLE_SID=ORCLCDB; export ORACLE_HOME=/opt/oracle/product/19c/dbhome_1; export PATH=$ORACLE_HOME/bin:$PATH; sqlplus -s / as sysdba'
Get-Content src\ProviEmplea.Web\Data\Schema\009-local-runtime-synonyms.sql -Raw |
  docker exec -i ipss-oracle19c bash -lc 'export ORACLE_SID=ORCLCDB; export ORACLE_HOME=/opt/oracle/product/19c/dbhome_1; export PATH=$ORACLE_HOME/bin:$PATH; sqlplus -s / as sysdba'
```

La autenticación `/ as sysdba` se usa únicamente dentro del contenedor local para tareas de administración. No usar esa cadena de conexión en la aplicación.

## Creación del esquema

Aplicar una sola vez, por `PROVIEMPLEA_DDL`, en este orden:

1. `001-authentication.sql`
2. `002-talent-selection.sql`
3. `003-talent-birth-date.sql`
4. `004-full-model.sql`
5. `013-company-validation-flow.sql`
6. `014-seed-communes.sql`
7. (solo si `014` se ejecutó anteriormente con una codificación incompatible) `015-repair-commune-unicode.sql`
8. (solo si las etiquetas de rubro/tipo quedaron dañadas por una ejecución previa de `001`) `016-repair-company-catalog-unicode.sql`
9. `018-employee-advisor-role.sql` para agregar el rol `asesor` con ID 4
10. `020-review-case-assignment.sql` para asignación e historial de casos
11. `021-talent-profile-parity.sql` para el perfil laboral y sus catálogos
12. `022-recruitment-request-history.sql` para auditar cambios de estado y notas internas
13. `023-repair-catalog-unicode.sql` (reejecutable) para reemplazar el carácter U+FFFD en catálogos de rubros, tipos, competencias, idiomas y resúmenes de talento
14. `024-talent-resume-document-type.sql` (reejecutable) para permitir `cv` en `ARCHIVOS_TALENTO.TIPO_DOCUMENTO`; sin este cambio la carga del CV falla con ORA-02290
15. otorgar permisos DML y crear sinónimos para `PROVIEMPLEA`

Los scripts de esquema `001`–`004` y la migración `013` son de ejecución única y no deben ejecutarse sobre un esquema ya migrado. El seed de rubros y tipos en `001`, y `014`, usan literales `UNISTR` para preservar la codificación Unicode. `015` repara una sola vez etiquetas de comuna dañadas por una carga previa incompatible; `016` restaura los nombres canónicos de rubros/tipos por ID. Ambos conservan claves e integridad referencial. El script de sinónimos `009` reemplaza sinónimos existentes; no elimina tablas ni datos.
Para una instalación que ya aplicó `001`–`004`, aplicar las migraciones pendientes hasta `024`; `021`, `022`, `023` y `024` son reejecutables. Si ya existían etiquetas dañadas, ejecutar `015-repair-commune-unicode.sql` para comunas y/o `016-repair-company-catalog-unicode.sql` para rubros y tipos. Finalmente volver a ejecutar `005-local-runtime-grants.sql` y `009-local-runtime-synonyms.sql` como administrador Oracle para exponer los objetos nuevos.

### Cuentas ficticias para desarrollo local

Después de aplicar `018-employee-advisor-role.sql`, los scripts locales `017-local-test-accounts.sql` y `019-local-advisor-account.sql` se ejecutan como `PROVIEMPLEA_DDL`. Son idempotentes para sus IDs ficticios y no crean objetos ni modifican otras cuentas. Dejan un Administrador y un Asesor vinculados a `FUNCIONARIOS`, un talento aprobado con experiencia para la vitrina, un talento pendiente sin comprobante, una empresa `Validada`, otra `Pendiente` y una solicitud de estado `Solicitado` entre la empresa y el talento aprobados. La comuna se resuelve por nombre y región, no por ID generado. `019` usa para el Asesor un identificador propio (`a5a5a5a5-a5a5-a5a5-a5a5-a5a5a5a5a5a5`), distinto del de la empresa validada (`dddddddd-…`); si una base antigua los compartía, restaura el usuario de la empresa, traslada las referencias de `FUNCIONARIOS` y elimina el registro residual. `setup-local.ps1` verifica después que toda fila de `USUARIOS_EMPRESA` pertenezca a un usuario con rol `empresa`.

### Codificación y tipos

- La base usa `AL32UTF8`. El cliente `sqlplus` debe ejecutarse con `NLS_LANG=AMERICAN_AMERICA.AL32UTF8` (el instalador lo exporta); de lo contrario los acentos se almacenan como U+FFFD. Los seeds usan `UNISTR('...\00F3...')`; dentro de un `UNION ALL` con literales normales se envuelve con `TO_CHAR(UNISTR(...))` para evitar `ORA-12704`.
- Los booleanos son `NUMBER(1)` con `CHECK (0, 1)`. En EF Core se mapean con un `ValueConverter<bool,int>` explícito y `HasColumnType("NUMBER(1)")`; `HasConversion<int>()` por sí solo no materializa correctamente con Devart.
- Las contraseñas de usuarios Oracle deben tener 30 caracteres o menos (`ORA-00972`).
- El servicio soportado por el instalador es `ORCLCDB`.

Las cuentas usan el correo indicado en `docs/GUIA-ENTORNO-LOCAL.md` y la contraseña común `PruebaLocal2026!`. Son datos/credenciales ficticios exclusivamente locales; nunca ejecutar los seeds ni usar esas credenciales en producción. Reejecutarlos restablece los campos de los fixtures. `010-local-registration-validation.sql` permite inspeccionarlos y `012-local-registration-cleanup.sql` los elimina; revisar los deletes antes de ejecutar el cleanup. `011-local-admin-smoke-test.sql` queda como seed local mínimo del mismo Admin.

### Roles de funcionarios

| Rol | Acceso |
|---|---|
| `admin` (ID 1) | Bandeja y decisiones de validación, seguimiento de solicitudes, administración de funcionarios y resumen administrativo. |
| `asesor` (ID 4) | Bandeja, detalles y decisiones de validación, seguimiento de solicitudes. No puede acceder al resumen ni administrar funcionarios. |

El backend aplica los permisos por rol también a las páginas y endpoints; ocultar enlaces no es el control de acceso. `018-employee-advisor-role.sql` es una migración DML reejecutable, no cambia tablas. La creación de funcionarios mediante invitaciones y la edición/desactivación de sus cuentas todavía requieren implementación.

### Cambios del esquema de validación municipal (`013`)

| Tabla | Cambio |
|---|---|
| `EMPRESAS` | Se agregan `ESTADO_VALIDACION_MUNICIPAL` (por defecto `Validada` para preservar empresas previas), `DIRECCION`, `ID_COMUNA`, `TELEFONO_EMPRESA`, `SITIO_WEB` y `CANTIDAD_REENVIO` (por defecto 0). Se agregan checks para estados y máximo de un reenvío, FK a `COMUNAS` e índice por estado/fecha. |
| `USUARIOS_EMPRESA` | Se agregan `NOMBRES`, `APELLIDOS`, `CARGO`, `VERSION_TERMINOS` y `FECHA_ACEPTACION_TERMINOS`. Son nullable para no inventar valores para cuentas existentes; las nuevas altas guardan los campos requeridos. |
| `COMUNAS` | Catálogo de comunas con ID Oracle generado, nombre y región; unicidad por región/nombre. |
| `HISTORIAL_VALIDACION_EMPRESA` | Historial de estado, motivo, comentario, actor Admin opcional y fecha; FKs a `EMPRESAS` y `USUARIOS`, check de estados e índice por empresa/fecha. |

### Asignación de casos (`020`)

`020-review-case-assignment.sql` añade a `USUARIOS` y `EMPRESAS` el funcionario actual asignado y la fecha de toma. La tabla `HISTORIAL_ASIGNACION_REVISION` registra tomas, liberaciones y cierres, distinguiendo talento/empresa, funcionario asignado, actor y fecha. Ambos roles, `admin` y `asesor`, pueden tomar casos; el titular o cualquier Admin puede liberarlos. La actualización del campo de asignación usa control de concurrencia optimista para que dos funcionarios no puedan tomar el mismo caso.

El instalador aplica `020` al detectar un esquema completo anterior sin la nueva tabla. En instalaciones manuales, aplicar el script una vez como `PROVIEMPLEA_DDL`, y luego volver a ejecutar grants y sinónimos. No se liberan asignaciones automáticamente; la baja de funcionarios aún está pendiente y deberá liberar sus casos activos cuando se implemente.

El orden para instalaciones vacías es `001`, `002`, `003`, `004`, `013`, `014`, grants y sinónimos. `013` es una migración incremental de ejecución única, no idempotente: no ejecutarla más de una vez en el mismo esquema.

### Validación efectuada en Docker

El 12 de diciembre de 2026 se ejecutaron `013` y `014` en Oracle 19c local. La migración creó las tablas y columnas; las restricciones de la migración quedaron habilitadas. El seed cargó 346 comunas en 16 regiones, sin pares duplicados. Se actualizaron grants DML y sinónimos para `COMUNAS` e `HISTORIAL_VALIDACION_EMPRESA`; la cuenta runtime pudo leer el catálogo a través de la aplicación y `/health/ready` respondió `ready`. No había empresas existentes en `EMPRESAS` al momento de la aplicación.

El 19 de diciembre de 2026 se aplicó `020-review-case-assignment.sql` al esquema local existente y se actualizaron grants/sinónimos. La aplicación pudo iniciar y ejecutar consultas autenticadas; se comprobaron toma y liberación de casos de ambos tipos y la liberación administrativa de un caso tomado por otra persona.

## Validación de empresas

`013-company-validation-flow.sql` agrega los datos de contacto y ubicación empresarial, aceptación/versionado de términos, el estado municipal separado del estado de acceso de `USUARIOS`, el catálogo `COMUNAS` y el historial de decisiones. Las empresas que ya existían quedan `Validada`; las nuevas altas quedan `Pendiente`. El estado inicial no se cambia al editar el perfil.

Estados municipales admitidos: `Pendiente`, `Rechazada`, `Requiere contacto` y `Validada`. Una empresa rechazada puede corregir y reenviar una sola vez; si ese segundo envío se rechaza, pasa a `Requiere contacto`. El administrador también puede solicitar contacto directamente. Rechazo y solicitud de contacto exigen motivo y comentario, guardados con actor y fecha. El estado de la cuenta (`USUARIOS.ESTADO_VALIDACION`) se conserva por separado.

El catálogo `COMUNAS` se carga desde `Properties/RegionComunas.json` (16 regiones y 346 comunas, sin duplicados de región/comuna) mediante `014-seed-communes.sql`. Los nombres usan `UNISTR` para conservar tildes independientemente de la codificación del cliente SQL; `015-repair-commune-unicode.sql` repara los datos cargados anteriormente con caracteres de reemplazo. Oracle asigna las claves internas; no son códigos CUT oficiales. El formulario agrupa comunas por región y no permite enviar registros mientras el catálogo no esté cargado. Los textos legales se muestran como borradores y la aplicación guarda la versión `BORRADOR-1.0` junto con la fecha de aceptación; no se envían correos automáticos.

Los catálogos de rubros y tipos de empresa se definen en `001-authentication.sql`. Las etiquetas con caracteres acentuados usan `UNISTR` para que su carga no dependa de la codificación del cliente SQL. `016-repair-company-catalog-unicode.sql` restaura los nombres canónicos por ID para esquemas donde las etiquetas se guardaron dañadas; no cambia IDs ni relaciones. El servicio presenta los nombres canónicos desde esos IDs y el RUT normalizado se formatea únicamente al mostrarlo en las vistas de empresa. No se debe ejecutar `016` repetidamente como rutina de carga si los catálogos están correctos.

## Alcance del diagrama

El script `004-full-model.sql` implementa la extensión visible en el diagrama:

| Grupo | Tablas |
|---|---|
| Identidad y catálogo | TALENTO_IDENTIDAD, RANGOS_RENTA, CONOCIMIENTOS, COMPETENCIAS_TECNICAS, IDIOMAS |
| Trayectoria | ANTECEDENTES_EDUCACIONALES, PERFECCIONAMIENTO, ANTECEDENTES_LABORALES |
| Relaciones de talento | TALENTO_COMPETENCIA, TALENTO_CONOCIMIENTO, TALENTO_IDIOMA |
| Programas | PROGRAMAS, TALENTO_PROGRAMA |
| Vacantes | VACANTES, VACANTE_COMPETENCIA |
| Procesos | PROCESOS_SELECCION, ESTADOS_SEGUIMIENTO, COLECCIONES, PROCESO_HISTORICO |
| Comunicación | CONVERSACIONES, MENSAJES |
| Auditoría | BITACORA_AUDITORIA |

Las tablas `ROLES`, `USUARIOS`, `FUNCIONARIOS`, `RUBROS_EMPRESA`, `TIPOS_EMPRESA`, `EMPRESAS`, `USUARIOS_EMPRESA`, `TALENTOS`, `ARCHIVOS_TALENTO`, `SOLICITUDES_TALENTO` y los catálogos existentes ya están cubiertos por los scripts `001` y `002`. `COMUNAS` e `HISTORIAL_VALIDACION_EMPRESA` se agregan en `013`.

## Propuestas explícitas

1. Mantener UUID en formato `VARCHAR2(36 CHAR)` para las entidades que ya usa EF Core.
2. Usar `DATE` para cumpleaños y fechas laborales; `TIMESTAMP(6)` para auditoría.
3. Mantener borrado lógico con `FECHA_ELIMINACION` donde exista.
4. Mantener CLOB únicamente para texto largo real: presentación, beneficios, descripción y observaciones.
5. Usar restricciones `CHECK` y claves foráneas; evitar estados libres escritos por la interfaz.
6. Mantener nombres y columnas en español, porque los scripts y el diagrama ya usan esa convención.
7. Separar catálogo maestro de relaciones talento-catálogo para evitar duplicación.
8. Los datos personales identificatorios no deben incluirse en DTOs de vitrina/CV ciego.
9. Crear índices de combinación para fechas y claves foráneas usadas en listados.
10. Migrar a migraciones EF Core versionadas después de validar Devart; no seguir ampliando solo scripts bootstrap.

## Decisiones provisionales a validar

| Tema | Propuesta actual | Validación pendiente |
|---|---|---|
| Separación de nombres | `NOMBRES` y `APELLIDOS` son separados en identidad; existentes quedan con nombre completo en nombres | Confirmar cómo se completa la separación sin datos falsos |
| Estados de talento | Valores Pendiente/Aprobado/Rechazado/Suspendido conservados | Confirmar si Disponible, Descanso, Contratado y otros estados son catálogos |
| Rango de renta | Catálogo normalizado `RANGOS_RENTA` | Confirmar límites mínimos/máximos y moneda |
| Vacantes | Empresa y cargo reutilizan catálogos existentes; validación municipal separada | Confirmar quién aprueba, quién rechaza y qué estados existen |
| Programas | Inscripción con estado y responsable municipal | Confirmar estados, requisitos y vigencia |
| Educación/perfeccionamiento | Fechas y texto como `DATE`/`VARCHAR2` | Confirmar campos obligatorios y rangos de años |
| Conocimientos/competencias | Dos catálogos separados | Confirmar si cada uno necesita niveles, certificados o vigencias |
| Idiomas | `NIVEL_IDIOMA` libre | Confirmar una escala estándar |
| Auditoría | Evento con entidad, detalle y usuario | Confirmar retención, tipo de detalles y privacidad |
| Conversaciones/mensajes | Relación por usuario y entidad opcional | Confirmar alcance y si mensajería queda fuera del primer alcance |
| Archivos | Metadatos Oracle y contenido fuera de la base | Confirmar almacenamiento institucional y antigüedad máxima |

## Criterios de aceptación local

- Oracle queda abierto y responde en `localhost:1521`.
- Los scripts crean todas las tablas sin huérfanos ni restricciones inválidas.
- `PROVIEMPLEA_DDL` puede crear/alterar objetos.
- `PROVIEMPLEA` puede ejecutar DML sobre las tablas y no puede ejecutar DDL.
- EF/Devart puede conectarse con el service name real y leer/escribir tipos GUID, `DATE`, `TIMESTAMP(6)`, CLOB y claves foráneas.
