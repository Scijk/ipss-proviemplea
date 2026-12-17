# ProviEmplea

Migración de ProviEmplea a ASP.NET Core 10, Razor y Oracle 19c según [MIGRATION-SPEC.md](MIGRATION-SPEC.md). El análisis del estado actual, las brechas y la ruta propuesta está en [docs/ANALISIS-SOLUCION-PROPUESTA.md](docs/ANALISIS-SOLUCION-PROPUESTA.md). El sistema legado de referencia está en `D:\Desarrollo\Repos\proviemplea-greudy`; el inventario de sus módulos y contratos está en [docs/MIGRATION-INVENTORY.md](docs/MIGRATION-INVENTORY.md).

El estado vigente de funcionalidades, brechas, decisiones provisionales y validaciones está en [docs/ESTADO-MIGRACION.md](docs/ESTADO-MIGRACION.md). Los cambios relevantes se registran en [CHANGELOG.md](CHANGELOG.md).

## Requisitos de desarrollo

- .NET 10 SDK.
- Docker Desktop con contenedores Linux para Oracle 19c local. La imagen de terceros disponible se limita a pruebas locales; producción requiere una distribución Oracle aprobada y derechos de uso confirmados.
- Acceso aprobado al paquete/licencia de Devart y a la instancia Oracle antes de habilitar persistencia.

## Desarrollo local

Requisitos: .NET 10 SDK, Docker Desktop con contenedores Linux, Oracle local y acceso/licencia Devart para la aplicación. La imagen `doctorkirk/oracle-19c` es de terceros y se usa solo para desarrollo, no como distribución institucional de producción. La guía completa de conexión y configuración está en [docs/GUIA-ENTORNO-LOCAL.md](docs/GUIA-ENTORNO-LOCAL.md).

```powershell
.\setup-local.ps1
dotnet restore ProviEmplea.slnx
dotnet build ProviEmplea.slnx
dotnet run --project src\ProviEmplea.Web
```

Para ejecutar solo las vistas públicas sin Oracle en `Development`, se puede omitir Docker y revisar `/login` y `/registro/talento`. El registro de empresa, la API de catálogos y las áreas autenticadas consultan Oracle. La conexión y licencia Devart se configuran localmente con User Secrets; nunca se guardan en Git. En producción, Oracle y la configuración JWT son obligatorios.

Para probar las vistas con datos locales, `017-local-test-accounts.sql` crea cuentas ficticias de funcionario/Admin, talento, empresa y una solicitud entre empresa y talento; consulta credenciales/estados en [la guía local](docs/GUIA-ENTORNO-LOCAL.md). El script y sus contraseñas son exclusivos de desarrollo. Para crear un Admin con credenciales propias, usa `dotnet run --project tools\ProviEmplea.AdminBootstrap --configuration Release`, que pide los datos en una terminal y solo permite el primer Admin.

La vertical funcional incluye registro de talento, certificado de residencia y registro de empresa en tres pasos con revisión municipal. La empresa nueva queda pendiente; las credenciales correctas no permiten iniciar sesión ni generan token/sesión hasta que el estado municipal sea `Validada`. En el login se informa el estado únicamente después de verificar las credenciales; para credenciales incorrectas se conserva un mensaje genérico. El Admin puede validar, rechazar o solicitar contacto; el primer rechazo permite un reenvío en el flujo autenticado existente. El espacio autenticado de empresa incluye Inicio, Perfil, Vitrina, Solicitudes y Mi cuenta: el perfil puede editarse, mientras que Vitrina, Solicitudes y Mi cuenta muestran actualmente una pantalla de “Estamos trabajando”. Existen servicios/endpoints de selección implementados, pero la interfaz Razor de Vitrina y Solicitudes está temporalmente en construcción. Las vistas protegidas requieren el rol correspondiente y la empresa validada cuando corresponde. La matriz de paridad funcional aún está incompleta. El perfil local activa `Development`; una clave JWT generada en memoria solo sirve para desarrollo.

Los roles `admin` y `asesor` están separados: ambos pueden revisar talentos/empresas y hacer seguimiento, pero solo `admin` puede administrar funcionarios y entrar al panel de administración. La bandeja visual conjunta enlaza a los detalles de revisión. La asignación de casos, el cálculo de SLA hábil, la persistencia de checklist/evidencia SII, la bitácora general y las invitaciones siguen pendientes y se señalan en pantalla. `018-employee-advisor-role.sql` registra el rol asesor y el seed local `019-local-advisor-account.sql` agrega una cuenta para probarlo.

## Migración de datos

Los scripts Oracle están en `src/ProviEmplea.Web/Data/Schema`:

- Esquema vacío: ejecutar una vez y en orden `001-authentication.sql`, `002-talent-selection.sql`, `003-talent-birth-date.sql`, `004-full-model.sql`, `013-company-validation-flow.sql` y `014-seed-communes.sql`.
- Esquema existente con `001`–`004`: ejecutar solo `013-company-validation-flow.sql` una vez y después `014-seed-communes.sql` (carga idempotente). Si una carga previa dejó tildes dañadas, ejecutar también `015-repair-commune-unicode.sql` para comunas y `016-repair-company-catalog-unicode.sql` para rubros/tipos, como propietario del esquema; los IDs y referencias se conservan.
- Después de crear objetos, ejecutar `005-local-runtime-grants.sql` y `009-local-runtime-synonyms.sql` como administrador Oracle. Estos scripts conceden al usuario runtime solo `SELECT`, `INSERT`, `UPDATE` y `DELETE` en las tablas propiedad de `PROVIEMPLEA_DDL`, y crean sinónimos privados para que EF/Devart resuelva los nombres sin prefijo. Volver a ejecutarlos después de agregar tablas para extender grants y sinónimos. La aplicación nunca debe conectarse como `SYS`, `SYSTEM` o `PROVIEMPLEA_DDL`.
- Ejecutar `018-employee-advisor-role.sql` para registrar el rol Asesor. Solo para desarrollo local, después cargar `017-local-test-accounts.sql` y `019-local-advisor-account.sql` como `PROVIEMPLEA_DDL`: preparan cuentas separadas de Administrador y Asesor, talento aprobado/pendiente, empresa validada/pendiente y una solicitud. No ejecutar los seeds locales en producción; las credenciales se documentan en la guía local.
- `013` separa el estado municipal de la empresa del estado de acceso del usuario y agrega dirección, comuna, teléfono empresarial, sitio web, reenvíos, campos de contacto/consentimiento e historial de revisión. Las empresas previas conservan estado `Validada`; las nuevas quedan `Pendiente`.
- `Properties/RegionComunas.json` contiene 346 comunas en 16 regiones. `014` las carga en `COMUNAS` con literales `UNISTR` para preservar tildes sin depender de la codificación del cliente SQL; sus IDs son generados por Oracle y no representan códigos CUT oficiales. `015` repara las etiquetas dañadas de comunas; `016` repara los nombres canónicos de rubros y tipos. La interfaz de empresa presenta los nombres de rubro/tipo canónicos asociados a sus IDs y formatea el RUT para visualización; esto no modifica el RUT guardado.

La aplicación de `013` y `014`, grants y sinónimos fue verificada contra Oracle 19c local el 12 de diciembre de 2026. La conexión de la aplicación respondió `/health/ready = ready` y el endpoint de catálogos leyó las 346 comunas. `013` es de ejecución única y no debe repetirse en un esquema que ya lo tenga aplicado. Las instrucciones, el detalle de columnas, claves y permisos están en [docs/ORACLE-DATABASE-SPEC.md](docs/ORACLE-DATABASE-SPEC.md); los scripts son incrementales/bootstrap y todavía no sustituyen migraciones EF Core versionadas.

No ejecutar scripts de esquema con la identidad runtime ni copiar datos personales a ambientes no aprobados. Los certificados se guardan fuera de `wwwroot`, en `App_Data/Uploads`, carpeta excluida de Git. El origen usa Sequelize configurado con dialecto MySQL; cualquier migración de datos requiere validar el esquema y un respaldo autorizado.
