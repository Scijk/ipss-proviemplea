# ProviEmplea

Plataforma municipal de empleabilidad de la Municipalidad de Providencia. Conecta a vecinos y vecinas (talentos) con empresas mediante **CV ciego**, con validación y acompañamiento de la OMIL (Oficina Municipal de Intermediación Laboral).

## Qué hace

- **Talento (vecino/a):** se registra con certificado de residencia, completa su perfil laboral (educación, perfeccionamiento, experiencia, competencias, idiomas, preferencias), carga su CV en PDF, revisa su CV ciego e imprime/guarda una copia en PDF, puede indicar de forma privada su inclusión en la Ley 21.015 y sigue sus solicitudes.
- **Empresa:** se registra en tres pasos y queda pendiente de validación municipal; una vez `Validada` accede a la vitrina de perfiles CV ciego, filtra talentos y solicita intermediación.
- **Administrador / Asesor (OMIL):** revisan talentos y empresas desde una bandeja común, toman casos de forma exclusiva, registran decisiones y notas internas, y gestionan el seguimiento de solicitudes. Solo el Administrador gestiona funcionarios.
- **Inicio público:** landing con la descripción del servicio, cómo funciona, el valor del CV ciego, beneficios y preguntas frecuentes.

## Stack

| Capa | Tecnología |
|---|---|
| Aplicación | ASP.NET Core 10, Razor Pages y API JSON (`src/ProviEmplea.Web`) |
| Autenticación | JWT (`Microsoft.AspNetCore.Authentication.JwtBearer`) entregado en cookie `HttpOnly`; contraseñas con BCrypt |
| Datos | Oracle Database 19c, EF Core con proveedor Devart dotConnect for Oracle |
| Frontend | Razor, Bootstrap 5, CSS propio (`wwwroot/css`) y JavaScript sin framework (`wwwroot/js`) |
| Despliegue | IIS con Web Deploy (ver la guía local); Oracle institucional con medios oficiales |
| Herramientas | `setup-local.ps1` (instalador local), `tools/ProviEmplea.AdminBootstrap` (primer Administrador), Docker para Oracle local |

Estructura principal:

```text
src/ProviEmplea.Web/      Aplicación web (Pages, Services, Data, wwwroot)
  Data/Schema/            Scripts SQL de Oracle (esquema, seeds, reparaciones)
tools/ProviEmplea.AdminBootstrap/   Creación del primer Administrador
docs/                     Documentación técnica
setup-local.ps1           Instalador del entorno local
docker-compose.oracle.yml Oracle 19c local
```

## Inicio rápido

Requisitos: .NET 10 SDK, Docker Desktop con contenedores Linux, y acceso a la licencia/paquete Devart. Funciona con Windows PowerShell 5.1 o PowerShell 7.

```powershell
.\setup-local.ps1
dotnet restore ProviEmplea.slnx
dotnet build ProviEmplea.slnx
dotnet run --project src\ProviEmplea.Web
```

`setup-local.ps1` levanta Oracle 19c en Docker (servicio `ORCLCDB`), crea los usuarios `PROVIEMPLEA_DDL` (propietario) y `PROVIEMPLEA` (runtime), aplica el esquema, grants y sinónimos, carga cuentas ficticias de prueba y guarda las credenciales en User Secrets. Es reejecutable. Para solo ver las vistas públicas en `Development` no se requiere Oracle.

La conexión y la licencia Devart se configuran con User Secrets y nunca se guardan en Git. En producción, Oracle y la configuración JWT son obligatorios. La imagen `doctorkirk/oracle-19c` es de terceros y solo para desarrollo local.

Para crear un Administrador con credenciales propias:

```powershell
dotnet run --project tools\ProviEmplea.AdminBootstrap --configuration Release
```

## Roles

| Rol | Acceso |
|---|---|
| `talento` | Perfil laboral, certificado de residencia, CV privado, CV ciego y solicitudes |
| `empresa` | Perfil, vitrina CV ciego y solicitudes (solo con empresa `Validada`) |
| `asesor` | Bandeja de revisión, toma de casos y seguimiento de solicitudes |
| `admin` | Todo lo del asesor, más administración de funcionarios y liberación de casos ajenos |

## Seguridad y datos

- La aplicación nunca se conecta como `SYS`, `SYSTEM` ni como el propietario del esquema; el usuario runtime solo tiene `SELECT`, `INSERT`, `UPDATE` y `DELETE`.
- Los certificados y CV se guardan fuera de `wwwroot`, en `App_Data/Uploads` (excluida de Git) o en `FileStorage:RootPath`. La forma de almacenamiento institucional por ambiente aún debe confirmarse (ver [Estado del proyecto](docs/ESTADO-PROYECTO.md)).
- El CV ciego excluye nombre, datos de contacto y textos libres. El indicador Ley 21.015 solo lo ve el titular y el personal municipal autorizado.
- Los seeds `017` y `019` son exclusivamente locales; no ejecutarlos en producción.
- Los scripts de `Data/Schema` son incrementales y aún no sustituyen migraciones EF Core versionadas.
- Las dependencias NuGet se verifican con `dotnet list ProviEmplea.slnx package --vulnerable --include-transitive`; el escaneo no revisa el runtime instalado. Usar .NET 10.0.16 o superior en desarrollo/despliegue; el entorno verificado en esta sesión aún tiene 10.0.15.

## Pruebas automatizadas

```powershell
dotnet test ProviEmplea.slnx
```

El proyecto `tests/ProviEmplea.UnitTests` prueba validación/formato de RUT, reglas de validación del perfil, rechazo de formatos de CV no permitidos, presentación de la landing y acceso anónimo a endpoints protegidos. La suite no requiere Oracle; las pruebas integrales con Oracle, perfiles y flujos completos siguen siendo una tarea separada.

## Documentación

| Documento | Contenido |
|---|---|
| [Estado del proyecto](docs/ESTADO-PROYECTO.md) | Funcionalidades, pendientes, decisiones abiertas y validaciones |
| [Guía del entorno local](docs/GUIA-ENTORNO-LOCAL.md) | Instalación, instalador, cuentas de prueba, solución de problemas |
| [Spec de base de datos Oracle](docs/ORACLE-DATABASE-SPEC.md) | Esquema, scripts, usuarios, grants, sinónimos y codificación |
| [Contrato de autenticación y Admin](docs/CONTRATO-AUTH-ADMIN.md) | API y permisos |
| [Análisis de solución](docs/ANALISIS-SOLUCION-PROPUESTA.md) | Decisiones de arquitectura |
| [Changelog](CHANGELOG.md) | Cambios relevantes |

## Origen del proyecto

ProviEmplea parte de un prototipo previo (React/Node), cuyo alcance se tomó como referencia. Esa trazabilidad se conserva solo como referencia histórica en [MIGRATION-SPEC.md](MIGRATION-SPEC.md) y [docs/MIGRATION-INVENTORY.md](docs/MIGRATION-INVENTORY.md); no es necesaria para operar ni desarrollar el proyecto.


