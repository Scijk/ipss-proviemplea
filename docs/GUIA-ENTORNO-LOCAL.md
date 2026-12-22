# Guía de preparación del entorno local

Guía para el equipo que trabajará en la migración de ProviEmplea a .NET 10, ASP.NET Core Razor y Oracle 19c. El sistema legado React/Node.js/MySQL está en otro repositorio y no se necesita para ejecutar el proyecto destino.

> **Estado actual:** incluye autenticación, perfil laboral de talento, revisión municipal, vitrina CV ciego y solicitudes de intermediación con seguimiento. Administrador y Asesor revisan casos y gestionan solicitudes; solo Administrador administra funcionarios y accede al resumen. Las empresas solo acceden a Vitrina/Solicitudes tras quedar `Validada`. Las áreas protegidas y operaciones con datos requieren Oracle/Devart y el esquema aplicado. El instalador local aplica también `021-talent-profile-parity.sql` y `022-recruitment-request-history.sql`. Los scripts SQL siguen siendo bootstrap/incrementales, no migraciones EF Core versionadas.

## 1. Instalar .NET 10 SDK

1. Descarga el **SDK de .NET 10 para Windows** desde [Descargas de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0). Elige el instalador adecuado a tu equipo (normalmente x64). Instala la versión estable más reciente de la rama 10.0.
2. Cierra y vuelve a abrir PowerShell o Windows Terminal para que se actualice el `PATH`.
3. Comprueba que el SDK quedó disponible:

   ```powershell
   dotnet --list-sdks
   dotnet --info
   ```

   Debe aparecer una versión `10.0.xxx`. Si `dotnet` no se reconoce, reinicia la terminal y verifica la instalación del SDK antes de continuar.

No es necesario instalar el runtime de ASP.NET Core por separado para desarrollar: el SDK incluye lo necesario para compilar y ejecutar localmente.

## 2. Instalar un editor (opcional, recomendado)

- **Visual Studio:** instala una versión compatible con .NET 10 y selecciona la carga de trabajo **ASP.NET y desarrollo web**.
- También puedes usar otro editor con soporte para C# y Razor.

El editor no reemplaza el SDK; comprueba igualmente `dotnet --list-sdks`.

## 3. Previsualizar las vistas

Una vez instalado el SDK, puedes levantar la interfaz sin tener Oracle configurado:

```powershell
dotnet run --project src\ProviEmplea.Web
```

Abre la dirección mostrada por el proceso (por defecto `http://localhost:5000`) y revisa inicio, `/login` y `/registro/talento`; esas páginas pueden cargarse sin Oracle. `/registro/empresa` consulta el catálogo `COMUNAS`, por lo que requiere Oracle aunque la lista aún no se haya cargado. Para crear cuentas, iniciar sesión y abrir las áreas protegidas se requiere Oracle configurado, Devart activado y los scripts de esquema aplicados. El envío del registro empresarial requiere además datos en `COMUNAS`.

Tras iniciar sesión, las páginas disponibles dependen del rol. Administrador accede a `/admin`, `/admin/funcionarios` y `/admin/bandeja`; Asesor accede a `/admin/bandeja`, `/admin/talentos`, `/admin/empresas` y `/admin/solicitudes`, sin permisos para el resumen, el directorio ni la API de administración de usuarios. Ambos roles pueden abrir `/admin/talentos/{userId}`, `/admin/empresas/{companyId}` y `/admin/solicitudes` para revisar casos y gestionar solicitudes. Las cuentas locales se detallan en la sección **Cuentas de prueba locales**. Talento y empresa conservan las áreas indicadas en sus perfiles; las rutas protegidas requieren usuarios y datos persistidos. Para empresas, solo se permite iniciar sesión con estado municipal `Validada`; Vitrina y Solicitudes están protegidas en servidor. No se envían correos automáticos de estado o corrección.

En `Development`, si falta una clave JWT se genera una nueva en memoria para permitir el arranque local. Cambia en cada ejecución y no es una configuración de producción.

## 4. Preparar Oracle local y el esquema

Abre una **terminal de PowerShell** (Windows PowerShell o PowerShell 7; no el Símbolo del sistema/CMD) y sitúate en la carpeta raíz del repositorio. Desde allí, ejecuta:

```powershell
.\setup-local.ps1
```

El instalador verifica Docker y la salud de Oracle, inicia el contenedor `ipss-oracle19c` si hace falta y genera `.env` con una contraseña aleatoria si el contenedor aún no existe. Detecta el esquema vacío o completo; crea los usuarios `PROVIEMPLEA_DDL` (propietario) y `PROVIEMPLEA` (runtime) cuando faltan, aplica los scripts en orden, actualiza grants/sinónimos y carga las cuentas ficticias. Las contraseñas aleatorias de los usuarios Oracle y la cadena de conexión se guardan en User Secrets del proyecto Web, no se muestran. La cuenta runtime recibe permisos DML, no permisos DDL.

Opciones disponibles:

```powershell
.\setup-local.ps1 -SkipTestAccounts
.\setup-local.ps1 -RepairCommunes
.\setup-local.ps1 -RepairCompanyCatalog
```

`-SkipTestAccounts` omite el seed local de cuentas ficticias. Las opciones de reparación son explícitas porque corrigen etiquetas persistidas; no se ejecutan automáticamente. Si el esquema está incompleto, el instalador se detiene sin volver a ejecutar scripts de creación: revisa el estado de Oracle antes de continuar. Los scripts SQL siguen disponibles para instalaciones manuales y auditoría.

Detalles del instalador:

- **Servicio Oracle:** solo admite `ORCLCDB`, el del contenedor incluido (`-OracleServiceName` con otro valor falla con un mensaje claro). SQL*Plus y la cadena de conexión de la aplicación usan este mismo servicio. Un secreto preexistente debe contener una única definición de `Server`, `Port`, `User Id`/`UID`, `Service Name` y `Direct`; solo se conserva si apunta a `localhost` o `127.0.0.1`, puerto `1521`, usuario `PROVIEMPLEA`, servicio `ORCLCDB` y `Direct=True`.
- **Inicialización:** el healthcheck puede indicar `healthy` antes de que DBCA termine. El instalador espera además el marcador final `DATABASE IS READY TO USE!` antes de inventariar o modificar el esquema; el marcador permanece disponible tras reiniciar el contenedor.
- **Creación del contenedor:** si no existe, Compose puede crear únicamente el nombre predeterminado `ipss-oracle19c`. Para un nombre personalizado, crea primero el contenedor; el instalador no iniciará un contenedor diferente al solicitado.
- **Contraseñas:** se generan de 24 caracteres alfanuméricos (empiezan con letra e incluyen mayúscula, minúscula y dígito). Oracle 19c rechaza con `ORA-00972` valores de más de 30 caracteres en `IDENTIFIED BY`. Nunca se imprimen.
- **PowerShell:** funciona en Windows PowerShell 5.1 y en PowerShell 7; el SQL se envía como bytes UTF-8 y se fuerza `NLS_LANG=AMERICAN_AMERICA.AL32UTF8` para conservar tildes y ñ.
- **Verificación de fixtures:** tras cargar las cuentas ficticias se comprueba que toda membresía de empresa pertenezca a un usuario con rol `empresa` y que ningún funcionario tenga rol `empresa` o `talento`; si no, el instalador falla.
- **Base ya inicializada antes de estas correcciones:** volver a ejecutar `.\setup-local.ps1` repara la colisión de identificadores entre la empresa validada y el asesor (`019`) y los textos con caracteres dañados (`023`).

La imagen `doctorkirk/oracle-19c` y el contenedor local son únicamente para desarrollo y pruebas, no una distribución institucional de Oracle. Confirma los derechos de uso antes de utilizarla; para producción sigue el proceso aprobado y los medios oficiales de Oracle.

### Instalación manual (alternativa)

Oracle y los paquetes/licencia Devart son necesarios para probar persistencia y operaciones de datos; no se requieren para previsualizar las páginas públicas en `Development`.

1. Inicia Oracle 19c según la sección siguiente. Obtén el service name informado por la base; no asumas que será igual en todas las instalaciones.
2. Ejecuta los scripts `001-authentication.sql`, `002-talent-selection.sql`, `003-talent-birth-date.sql`, `004-full-model.sql`, `013-company-validation-flow.sql` y `020-review-case-assignment.sql` en ese orden, cada uno una sola vez y con el usuario propietario autorizado. No vuelvas a ejecutar estos scripts de creación sobre un esquema con datos.
3. Ejecuta `src\ProviEmplea.Web\Data\Schema\014-seed-communes.sql`, generado desde `src\ProviEmplea.Web\Properties\RegionComunas.json` (346 comunas); sin este catálogo, el alta de empresa no se puede enviar. Usa `UNISTR` para preservar nombres acentuados independientemente de la codificación del cliente SQL.
4. Si el catálogo fue cargado previamente con caracteres dañados, ejecuta una vez `src\ProviEmplea.Web\Data\Schema\015-repair-commune-unicode.sql` como administrador Oracle. Corrige nombres existentes manteniendo sus IDs y relaciones.
5. Si los catálogos de rubro/tipo se guardaron con caracteres dañados por la codificación del cliente SQL, ejecuta una vez `src\ProviEmplea.Web\Data\Schema\016-repair-company-catalog-unicode.sql` como `PROVIEMPLEA_DDL`. Restablece los nombres canónicos por ID sin cambiar relaciones.
6. Aplica los scripts `005-local-runtime-grants.sql` y `009-local-runtime-synonyms.sql` como administrador Oracle; los comandos PowerShell están en [ORACLE-DATABASE-SPEC.md](ORACLE-DATABASE-SPEC.md#grants-dml-y-sinónimos). Si posteriormente agregas tablas, vuelve a ejecutar ambos scripts para que tengan grants y sinónimos. La identidad de ejecución no debe tener permisos DDL; separar el propietario de esquema de la cuenta runtime.
7. Ejecuta `018-employee-advisor-role.sql` como `PROVIEMPLEA_DDL` para registrar el rol `asesor`. Es reejecutable y usa el ID 4 reservado para ese rol.
8. Solo para la base local, ejecuta `017-local-test-accounts.sql` y luego `019-local-advisor-account.sql` como `PROVIEMPLEA_DDL`. En SQL Developer, abre cada archivo y usa **Run Script (F5)** conectado al propietario del esquema. Ambos son reejecutables y crean los perfiles y la solicitud ficticios para validar las pantallas. No ejecutarlos en producción.

Para instalaciones existentes que ya tienen `001`–`019`, ejecuta una sola vez `020-review-case-assignment.sql` como `PROVIEMPLEA_DDL` y vuelve a aplicar los grants y sinónimos `005` y `009`. Las migraciones `021`–`025` también son necesarias en esquemas existentes; el instalador `setup-local.ps1` detecta el estado y las aplica automáticamente.

El script `025-login-lockout.sql` agrega a `USUARIOS` las columnas `INTENTOS_FALLIDOS` y `BLOQUEADO_HASTA` para el bloqueo de inicio de sesión por cuenta: tras 5 intentos fallidos la cuenta se bloquea 15 minutos y el bloqueo vence automáticamente. No hay bloqueo por IP. Es reejecutable y el instalador lo aplica siempre.

El RUT se guarda normalizado y las vistas de empresa lo presentan con separadores chilenos; el formato visual no actualiza la base. La pantalla de Perfil e Inicio también usa nombres canónicos de rubro/tipo vinculados a los IDs del catálogo mientras que `016` repara los datos persistidos.

Los certificados se almacenan por defecto en la carpeta `App_Data\Uploads` bajo el content root de la aplicación, fuera de `wwwroot` y excluida de Git. Para usar otra ubicación, configura `FileStorage:RootPath` en User Secrets; la identidad del proceso necesita permisos de lectura/escritura en esa carpeta. Los archivos admitidos actualmente son PDF, Word, JPG y PNG, hasta 5 MB.

Estos scripts son bootstrap provisionales y de ejecución única; no sustituyen las migraciones EF Core revisadas que se generarán y probarán más adelante.

## 5. Guardar configuración local fuera de Git

Desde PowerShell, en la raíz del repo, inicializa User Secrets y carga la cadena de conexión. Reemplaza usuario, contraseña, host, puerto y service name por los valores de tu Oracle local. Si la licencia Devart requiere una clave de conexión, consúltala con el administrador de licencias e inclúyela solo en User Secrets:

```powershell
dotnet user-secrets init --project src\ProviEmplea.Web
$oraclePassword = Read-Host "Contraseña del usuario Oracle local" -AsSecureString
$plainOraclePassword = [System.Net.NetworkCredential]::new("", $oraclePassword).Password
$oracleConnection = "Server=localhost;Port=1521;User Id=USUARIO_LOCAL;Password=$plainOraclePassword;Service Name=SERVICE_NAME;Direct=True"
dotnet user-secrets set "ConnectionStrings:Oracle" $oracleConnection --project src\ProviEmplea.Web
Remove-Variable oraclePassword, plainOraclePassword, oracleConnection
dotnet user-secrets set "Jwt:Issuer" "ProviEmplea.Local" --project src\ProviEmplea.Web
dotnet user-secrets set "Jwt:Audience" "ProviEmplea.Local.Api" --project src\ProviEmplea.Web
dotnet user-secrets set "Jwt:ExpiresMinutes" "60" --project src\ProviEmplea.Web
```

Activa dotConnect for Oracle usando el mecanismo autorizado del equipo (por ejemplo, **Tools > Oracle > Activate or Get License Information** en Visual Studio), o carga la clave en User Secrets para activación de runtime. Para no dejar la clave escrita en el historial:

```powershell
$license = Read-Host "Clave de activación Devart"
dotnet user-secrets set "Devart:LicenseKey" $license --project src\ProviEmplea.Web
Remove-Variable license
```

La herramienta de bootstrap lee los User Secrets del proyecto Web y usa la misma activación. No incluyas la clave de licencia en el connection string versionado ni la compartas por chat.

### Licenciamiento Devart (dotConnect for Oracle)

- La aplicación usa Devart `dotConnect for Oracle` con Entity Framework Core. Sin licencia válida, las operaciones contra Oracle fallan y `/health/ready` responde `503` con "Oracle provider license is not activated.".
- Una licencia **trial** (evaluación) tiene vigencia limitada, normalmente de 30 días desde su activación. Al vencer, la aplicación dejará de conectarse a Oracle hasta cargar una licencia vigente. Validar la fecha de vencimiento antes de cada sesión de pruebas o entrega.
- La licencia final para la entrega y producción debe ser provista por el municipio o por el área de compras que adquirió el producto. No se incluye en el repositorio.
- Para reemplazar la licencia, actualiza el secreto `Devart:LicenseKey` con el comando de la sección anterior y reinicia la aplicación. Verifica con `GET /health/ready` que responde `ready`.
- Registrar en el acta de entrega el tipo de licencia, el número de cliente/licencia (sin la clave), la versión del paquete dotConnect y la fecha de vencimiento.

Genera una clave local aleatoria de al menos 32 bytes y guárdala en User Secrets:

```powershell
$bytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$rng.Dispose()
$key = [Convert]::ToBase64String($bytes)
dotnet user-secrets set "Jwt:SigningKey" $key --project src\ProviEmplea.Web
Remove-Variable key, bytes, rng
```

No uses valores de ejemplo en producción ni compartas la salida de `dotnet user-secrets list`; puede contener credenciales. Para otros integrantes, cada desarrollador configura sus propios secretos locales.

## 6. Cuentas de prueba locales

Los seeds `017-local-test-accounts.sql` y `019-local-advisor-account.sql` crean estas cuentas ficticias usando la misma contraseña local:

| Uso | Correo | Estado |
|---|---|---|
| Funcionario Administrador | `prueba.admin@example.cl` | Activo; puede administrar funcionarios y revisar casos |
| Funcionario Asesor | `prueba.asesor@example.cl` | Activo; puede revisar casos, sin acceso a administración de funcionarios |
| Talento para vitrina y solicitudes | `prueba.talento@example.cl` | Aprobado |
| Talento para revisar/aprobar | `prueba.talento.pendiente@example.cl` | Pendiente; carga un comprobante real desde la cuenta antes de aprobar |
| Empresa para ingreso y solicitudes | `prueba.empresa@example.cl` | Validada |
| Empresa para revisión municipal | `prueba.empresa.pendiente@example.cl` | Pendiente; no puede iniciar sesión hasta validarla |

Contraseña común: `PruebaLocal2026!`. Es una credencial pública de prueba, exclusiva para desarrollo local; no usarla en producción ni en otros ambientes. Los scripts pueden ejecutarse nuevamente para restaurar los datos base de estas cuentas. Para eliminar solo los fixtures, revisa `012-local-registration-cleanup.sql` antes de ejecutarlo; las cargas de archivos de prueba deben borrarse aparte de `App_Data\Uploads`.
Se carga además una solicitud inicial `Solicitado` entre la empresa validada y el talento aprobado para revisar ambas vistas. El talento pendiente no incluye certificado; debe iniciar sesión, cargar un comprobante local válido y luego aprobarse desde Admin.

Para una cuenta Admin distinta, usa la herramienta local de bootstrap desde una terminal interactiva:

```powershell
dotnet run --project tools\ProviEmplea.AdminBootstrap --configuration Release
```

La herramienta lee la conexión desde User Secrets, oculta y confirma la contraseña (12-128 caracteres, mayúscula, minúscula, número y símbolo), y solo crea la primera cuenta Admin activa. No pases secretos como argumentos ni los compartas por chat.

## 7. Restaurar, compilar y ejecutar el proyecto

Abre PowerShell en la carpeta raíz del repositorio destino:

```powershell
Set-Location 'D:\Desarrollo\Repos\ipss-proviemplea'
dotnet restore ProviEmplea.slnx
dotnet build ProviEmplea.slnx
dotnet test ProviEmplea.slnx
dotnet run --project src\ProviEmplea.Web
```

Las pruebas están en `tests/ProviEmplea.UnitTests`. Cubren validación/formato de RUT, reglas de validación del perfil, rechazo de CV que no sea PDF, renderizado público de la landing y autenticación requerida en endpoints protegidos; no requieren Oracle. No reemplazan pruebas de integración de persistencia/roles con una base Oracle controlada.

La restauración requiere acceso al paquete NuGet Devart y a la activación/licencia de dotConnect acordada por el equipo. Si el proveedor pide una clave, usa el mecanismo seguro aprobado; no agregues claves al proyecto ni a Git.

En la salida de `dotnet run`, busca la dirección indicada por ASP.NET Core, por ejemplo `http://localhost:5000` o `https://localhost:7xxx`, y ábrela en el navegador. La página debe mostrar el inicio de ProviEmplea.

Si una página encuentra un error inesperado del servidor o no puede conectarse a un servicio como Oracle, se muestra una pantalla genérica con un código de referencia; el detalle técnico queda solo en los logs del servidor. Las rutas API conservan respuestas JSON `Problem Details`.

En otra ventana de PowerShell, consulta el endpoint de salud usando la dirección HTTP que mostró la aplicación:

```powershell
Invoke-RestMethod 'http://localhost:5000/health/live'
```

Si la aplicación mostró un puerto HTTP distinto, reemplaza `5000`. La respuesta esperada es un objeto JSON con `status` igual a `ok`. Para detener el servidor, vuelve a su terminal y presiona `Ctrl+C`.

El endpoint `GET /health/live` verifica que el proceso responde. `GET /health/ready` intenta conectar con Oracle y solo devuelve `200` si la base y la activación Devart están disponibles; devuelve `503` si no puede conectar o falta la activación. Para las operaciones de datos, el esquema debe tener aplicados `001-authentication.sql` y `002-talent-selection.sql`.

Si se usa la dirección HTTPS y el navegador advierte sobre el certificado de desarrollo, se puede confiar el certificado local con:

```powershell
dotnet dev-certs https --trust
```

Confirma la solicitud de Windows y reinicia la aplicación. Este certificado es solo para desarrollo local.

## 8. Instalar Docker Desktop y habilitar Linux containers

Docker se usa para ejecutar Oracle local. La guía emplea la imagen de terceros `doctorkirk/oracle-19c` únicamente para desarrollo; no se debe tratar como distribución institucional ni usar en producción.

1. Revisa los [requisitos de Docker Desktop para Windows](https://docs.docker.com/desktop/setup/install/windows-install/).
2. Instala Docker Desktop usando el backend **WSL 2** recomendado y selecciona contenedores Linux.
3. Si WSL 2 no está instalado, abre PowerShell como administrador y ejecuta:

   ```powershell
   wsl --install
   ```

   Reinicia Windows si se solicita. Luego revisa el estado:

   ```powershell
   wsl --status
   wsl --version
   ```

4. Abre Docker Desktop, espera a que indique que el motor está iniciado y verifica desde una nueva terminal:

   ```powershell
   docker version
   docker compose version
   docker run --rm hello-world
   ```

   El último comando debe terminar mostrando el mensaje de bienvenida de Docker. Si hay un error de permisos o el motor no está disponible, confirma que Docker Desktop esté iniciado y consulta la guía de instalación de Docker enlazada arriba.

### Publicación local en IIS con Web Deploy

El perfil `src\ProviEmplea.Web\Properties\PublishProfiles\IIS-LocalPackage.pubxml` crea un paquete Web Deploy para `Default Web Site/ProviEmplea`. Los paquetes se generan en `artifacts\webdeploy` y están excluidos de Git.

Esta estación todavía debe tener IIS, el Hosting Bundle de ASP.NET Core 10 y Web Deploy instalados. En una terminal elevada, habilita los componentes de IIS:

```powershell
Enable-WindowsOptionalFeature -Online -FeatureName IIS-WebServerRole,IIS-WebServer,IIS-ManagementConsole,IIS-ManagementService -All
```

Instala el [Hosting Bundle de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) y Web Deploy 4.0 con la opción **Complete**. Reinicia IIS o Windows si el instalador lo solicita. Confirma la instalación:

```powershell
Get-Service W3SVC,WAS,WMSVC
Test-Path "C:\Program Files\IIS\Microsoft Web Deploy V3\msdeploy.exe"
```

En IIS Manager, crea el Application Pool `ProviEmplea` con **.NET CLR Version: No Managed Code** y crea la aplicación `ProviEmplea` bajo `Default Web Site`. Luego, desde la raíz del repositorio, genera el paquete:

```powershell
dotnet publish src\ProviEmplea.Web\ProviEmplea.Web.csproj -c Release -p:PublishProfile=IIS-LocalPackage
```

En IIS Manager, selecciona la aplicación y usa **Deploy > Import Application** para importar `artifacts\webdeploy\ProviEmplea.Web.zip`. No guardes credenciales ni configuración productiva dentro del perfil o paquete. Configura `ConnectionStrings__Oracle`, `Jwt__Issuer`, `Jwt__Audience`, `Jwt__SigningKey` y `Jwt__ExpiresMinutes` en la configuración protegida del entorno IIS antes de iniciar la app. Para Oracle local, permite que la identidad del Application Pool conecte al servicio publicado en `localhost:1521`.

La importación local no requiere exponer Web Management Service al exterior. No habilites acceso remoto ni abras el puerto 8172 para esta prueba local.

## 9. Oracle 19c y restricciones de uso

**No descargues ni compartas binarios de Oracle hasta confirmar con el responsable del equipo la edición y los derechos de uso aplicables.**

Cuando el equipo haya aprobado edición, licencia y Release Update (RU):

1. Obtén los binarios de instalación de Oracle 19c desde los canales autorizados de Oracle y verifica que correspondan a la edición/RU acordada.
2. Sigue las instrucciones vigentes del repositorio oficial [Oracle Database Docker images](https://github.com/oracle/docker-images/tree/main/OracleDatabase/SingleInstance) para preparar los archivos y construir una imagen aprobada de Oracle 19c.
3. Usa contenedores Linux en Docker Desktop. Considera que la inicialización de la base puede tardar varios minutos y requerir recursos relevantes de memoria y disco.
4. Mantén los ZIP de instalación, imágenes, volúmenes de datos, respaldos y contraseñas fuera de Git y de carpetas compartidas no autorizadas.
5. Crea para la aplicación un usuario/esquema dedicado con permisos mínimos. No configures la aplicación para conectarse como `SYS` o `SYSTEM`.

El archivo `docker-compose.oracle.yml` define el servicio local, volumen persistente y healthcheck. El instalador lo usa solo cuando el contenedor no existe; no elimina ni recrea un contenedor o volumen existentes.

## 10. Devart y paquetes NuGet

El proyecto fija `Devart.Data.Oracle.EFCore` 11.2.237.10, cuyo paquete NuGet declara dependencia de EF Core 10.0.x. Antes de usarlo, el equipo debe confirmar licenciamiento/activación y compatibilidad con el RU de Oracle institucional. Consulta [dotConnect for Oracle](https://www.devart.com/dotconnect/oracle/), su [historial de versiones](https://www.devart.com/dotconnect/oracle/revision_history.html) y las instrucciones oficiales de [activación](https://docs.devart.com/dotconnect/oracle/Activation.html).

No incluyas claves Devart, contraseñas ni cadenas de conexión reales en Git. Mantén la configuración local en User Secrets.

## 11. Herramientas que no hace falta instalar globalmente

- **Node.js, npm, React y MySQL:** pertenecen al sistema legado. No son requisitos para compilar ni ejecutar el destino .NET.
- **Bootstrap 5.2 y jQuery 3.6:** se incorporarán como dependencias de la aplicación cuando se construyan las páginas; no se instalan globalmente en Windows.
- **IIS y Web Deploy:** no se requieren para ejecutar con `dotnet run`; sí para probar el perfil `IIS-LocalPackage` o preparar la publicación institucional.
- **Oracle Client:** dotConnect ofrece modo de conexión directa; la necesidad concreta se decidirá al configurar el proveedor y la conexión.

## 12. Problemas frecuentes

| Síntoma | Qué revisar |
|---|---|
| `dotnet` no se reconoce | Instalar el SDK (no solo el runtime), abrir una terminal nueva y ejecutar `dotnet --info`. |
| Runtime .NET 10 inferior a 10.0.16 | Ejecutar `dotnet --list-runtimes` y actualizar .NET 10 Runtime y ASP.NET Core Runtime a 10.0.16 o superior. `dotnet list package --vulnerable` comprueba paquetes NuGet, no los runtimes del equipo/servidor. Reiniciar los procesos tras la actualización; las publicaciones self-contained deben reconstruirse y republicarse. |
| Error al restaurar o compilar | Confirmar que se está en la raíz correcta del repo, que el SDK 10 aparece en `dotnet --list-sdks` y guardar el mensaje completo para el equipo. |
| `MSB3026`/`MSB3027`: `ProviEmplea.Web.exe` bloqueado | La aplicación sigue en ejecución. Detenerla con `Stop-Process -Name ProviEmplea.Web -Force` y compilar de nuevo. |
| Tildes o ñ se ven como `�` | Datos cargados con una codificación incorrecta. Ejecutar `.\setup-local.ps1` (aplica `023-repair-catalog-unicode.sql`); el instalador ya fuerza UTF-8. |
| `ORA-00972: identifier is too long` al crear usuarios | La contraseña supera los 30 caracteres que acepta Oracle 19c; el instalador actual genera 24. |
| La empresa validada no puede iniciar sesión (usuario con rol `asesor`) | Base creada antes de la corrección de `019`; volver a ejecutar `.\setup-local.ps1`. |
| El puerto está ocupado | Usar la dirección/puerto que indique `dotnet run`; detener otro proceso de desarrollo si corresponde. |
| Docker no conecta con el engine | Abrir Docker Desktop, esperar que termine de iniciar y revisar `wsl --status` y `docker version`. |
| Docker intenta usar Windows containers | Cambiar Docker Desktop a Linux containers; Oracle 19c en esta guía se ejecuta en contenedor Linux. |
| No se encuentra una imagen Oracle 19c oficial | La imagen de terceros usada para la prueba local no es una distribución institucional. Para entornos institucionales, construir la imagen con las instrucciones oficiales y binarios Oracle autorizados. |
| Falta `ConnectionStrings:Oracle` | En Development la interfaz aún puede verse, pero `GET /health/ready` y las operaciones con datos no funcionarán. Configura User Secrets para probarlas. En otros ambientes la conexión es obligatoria. |
| Falta configuración JWT | En Development se genera una clave efímera para arrancar la app, pero las sesiones no persisten entre reinicios. Configura una clave local persistente para probar login; en otros ambientes issuer, audience y clave son obligatorios. |
| `GET /health/ready` devuelve `503` | Revisar que Oracle esté iniciado y que el service name/usuario/contraseña sean correctos; comprobar que Devart esté activado. Para operaciones de datos, verificar que se aplicaron los scripts de esquema requeridos y que runtime tiene grants DML y sinónimos actualizados; consulta [ORACLE-DATABASE-SPEC.md](ORACLE-DATABASE-SPEC.md). |
| Inicio de sesión rechazado tras varios intentos (mensaje genérico) | La cuenta quedó bloqueada 15 minutos tras 5 intentos fallidos. Espera el vencimiento (desbloqueo automático) o revisa `USUARIOS.BLOQUEADO_HASTA`. El bloqueo no es por IP. Si la base no tiene `025`, ejecuta `.\setup-local.ps1`. |

### Desbloquear una cuenta por bloqueo de inicio de sesión

El bloqueo por cuenta (5 intentos fallidos, 15 minutos) vence solo. Si hace falta desbloquear antes, no hay pantalla de administración todavía; se hace en Oracle con una cuenta del esquema (`PROVIEMPLEA_DDL` o `PROVIEMPLEA`, ambas tienen DML sobre `USUARIOS`). Ejecuta primero la consulta de estado y confirma el correo, que se guarda en minúsculas:

```sql
SELECT CORREO, INTENTOS_FALLIDOS, BLOQUEADO_HASTA
FROM USUARIOS
WHERE CORREO = 'correo@example.cl';

UPDATE USUARIOS
SET INTENTOS_FALLIDOS = 0,
    BLOQUEADO_HASTA = NULL
WHERE CORREO = 'correo@example.cl';

COMMIT;
```

Si `BLOQUEADO_HASTA` es posterior a la hora actual, la cuenta está bloqueada; si es una fecha pasada o `NULL`, ya está desbloqueada. Confirma el `COMMIT` en SQL Developer si el modo autocommit está desactivado. Desbloquear no cambia la clave ni el estado de validación de la cuenta.

## Enlaces oficiales

- [.NET 10: SDK y descargas](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Instalación de Docker Desktop en Windows](https://docs.docker.com/desktop/setup/install/windows-install/)
- [Imágenes de Oracle Database para Docker](https://github.com/oracle/docker-images/tree/main/OracleDatabase/SingleInstance)
- [dotConnect for Oracle](https://www.devart.com/dotconnect/oracle/)
- [Spec de migración (referencia histórica)](../MIGRATION-SPEC.md)
- [Inventario del prototipo original](MIGRATION-INVENTORY.md)
