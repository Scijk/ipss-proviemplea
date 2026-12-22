# Estado del proyecto

**Actualizado:** 20 de diciembre de 2026
**Base:** estado del repositorio y del spec. La referencia histórica del prototipo original está en [MIGRATION-INVENTORY.md](MIGRATION-INVENTORY.md).

## Resumen

ProviEmplea cuenta con una vertical funcional de autenticación, talento, registro y validación municipal de empresas, vitrina CV ciego y seguimiento de solicitudes. Compila con .NET 10 sin advertencias; el inventario NuGet está libre de avisos de vulnerabilidades. Oracle 19c local y el instalador se probaron en diciembre de 2026; siguen pendientes pruebas automatizadas de flujo extremo a extremo. El runtime instalado en el entorno de desarrollo es 10.0.15 y debe actualizarse a 10.0.16 (o superior), ya que `dotnet list package` no analiza el runtime.

## Implementado

- **Inicio público (landing):** `Pages/Index.cshtml` con layout propio `_LandingLayout` y `wwwroot/css/landing.css`: presentación, cómo funciona, CV ciego, beneficios, preguntas frecuentes y llamado a la acción. No incluye cifras ni alianzas de empresas inventadas.
- **Perfil de talento ampliado:** competencias e idiomas adicionales ingresados por texto (se incorporan a los catálogos compartidos, con reutilización sin distinguir mayúsculas y máximo 10 por envío); indicador Ley 21.015 como casilla; visualización, vista previa y descarga del certificado de residencia guardado; RUT formateado en tiempo real (`rut-format.js`) y mostrado con formato en todas las pantallas.
- **Espacio de trabajo del talento:** encabezado y panel lateral ("Mi perfil", "Mi CV Ciego", "Solicitudes") homologados con los de empresa y Admin; el lateral permanece fijo en escritorio.
- **Paridad visual:** pantalla de error con composición del prototipo y retorno contextual por rol; cabeceras públicas/espacios autenticados homologados en marca y paleta; solicitudes de empresa reconstruidas como resumen filtrable y tabla responsiva con historial, sin exponer identidad.
- **CV de talento:** carga autenticada de PDF hasta 5 MB en almacenamiento privado, con validación de firma/tipo, vista y descarga del archivo propio. La página `/talento/cv-ciego` presenta educación, formación, experiencia, competencias, idiomas y preferencias, omite identificadores y textos libres, y permite imprimir/guardar desde el navegador como PDF.
- **Contratación:** el Administrador puede consultar el directorio de talentos y marcar/desmarcar como contratado; API `PATCH /api/v1/admin/usuarios/{id}/contratado`, solo para Admin. El Asesor no cambia esta marca.
- **Pruebas automatizadas iniciales:** `tests/ProviEmplea.UnitTests` valida RUT/formato, reglas del perfil, rechazo de CV no PDF, landing pública y autenticación requerida en endpoints.
- **Codificación Unicode:** el instalador fuerza `NLS_LANG=AMERICAN_AMERICA.AL32UTF8`, los seeds usan `UNISTR` y `023-repair-catalog-unicode.sql` repara valores con el carácter de reemplazo U+FFFD.
- **Compatibilidad EF Core/Devart:** los booleanos `NUMBER(1)` (`Funcionario.Active`, `TalentProfile.DisabilityProgramOptIn`) usan un `ValueConverter<bool,int>` explícito.
- **Instalador robusto:** compatible con Windows PowerShell 5.1 y 7 (la entrada SQL se envía como bytes UTF-8), contraseñas aleatorias de 24 caracteres (Oracle 19c rechaza más de 30 con `ORA-00972`), servicio Oracle único `ORCLCDB` y verificación de integridad de fixtures tras los seeds.
- **Fixtures locales corregidos:** el Asesor usa su propio identificador (`a5a5a5a5-…`) en `019`, que además repara bases ya inicializadas.
- **Seguridad de dependencias:** `Microsoft.Bcl.Cryptography` fijada en `10.0.16` (GHSA-jhxf-6qff-p2jg) y `JwtBearer`/`OpenApi` en `10.0.16`.

- Login y registro de talento/empresa en Razor y API JSON, autenticación JWT y navegación por rol.
- Registro de empresa en tres pasos, con datos de persona de contacto, empresa, comuna y aceptación versionada de términos; las altas quedan pendientes de validación municipal.
- Pantalla de estado empresarial y edición de perfil; reenvío permitido una sola vez tras el primer rechazo.
- Login empresarial bloqueado server-side hasta `Validada`; los mensajes de estado solo se muestran tras verificar las credenciales y los errores de credenciales mantienen respuesta genérica.
- Primer ingreso aprobado con aviso de validación; RUT formateado únicamente en vistas y rubros/tipos presentados con etiquetas canónicas por ID.
- Navegación empresarial para Inicio, Perfil, Vitrina, Solicitudes y Mi cuenta. Vitrina y detalle muestran perfiles ciegos con educación, perfeccionamiento, experiencia, competencias, idiomas y preferencias laborales; las empresas validadas pueden solicitar intermediación.
- Revisión Admin de empresas con acciones validar, rechazar y solicitar contacto, auditoría de decisiones y restricciones server-side de vitrina/solicitudes hasta la validación.
- Catálogo de comunas de 16 regiones/346 comunas en `Properties/RegionComunas.json` y script idempotente para cargarlo en Oracle.
- Scripts `015-repair-commune-unicode.sql` y `016-repair-company-catalog-unicode.sql` para reparar etiquetas existentes dañadas; los scripts de reparación no alteran IDs ni relaciones.
- Perfil laboral de talento con alta/edición/baja lógica de educación, perfeccionamiento, competencias e idiomas, preferencias de jornada/modalidad y actualización de experiencia laboral. El indicador Ley 21.015 solo es visible para el titular y personal municipal autorizado.
- Carga del certificado de residencia (PDF, Word, JPG o PNG, hasta 5 MB) a almacenamiento local fuera de `wwwroot`; acceso restringido al titular o Admin.
- Perfil de empresa y contacto.
- Vitrina y detalle Razor de CV ciego; perfiles aprobados con experiencia, filtros de educación/competencia/idioma y solicitudes de intermediación sin duplicados activos.
- Solicitudes empresa-talento con vistas de seguimiento para talento, empresa y Admin/Asesor; el historial público solo muestra eventos de estado, y las notas internas se restringen a OMIL.
- Grafo confirmado: `Solicitado → Contactado/Cerrado`; `Contactado → Entrevista/No seleccionado/Cerrado`; `Entrevista → Seleccionado/No seleccionado/Cerrado`; estados finales solo pueden pasar a `Cerrado`.
- Migración reejecutable `021-talent-profile-parity.sql` para el perfil laboral y `022-recruitment-request-history.sql` para eventos/nota interna; el instalador local las aplica en orden.
- Revisión Admin de talentos pendientes y descarga del certificado.
- Toma exclusiva de casos de talento y empresa por Admin/Asesor; pestaña de casos propios, liberación por el responsable o por Admin, bloqueo de decisiones si otro funcionario tiene el caso y bitácora de asignación/cierre.
- Scripts bootstrap Oracle `001-authentication.sql` y `002-talent-selection.sql`, en ese orden.
- Guía local, contrato API, README y exclusión de archivos subidos en Git actualizados.

## Pendiente frente al prototipo y el spec

| Área | Pendiente |
|---|---|
| Perfil laboral de talento | Revisar con usuarios municipales si se requieren documentos o campos adicionales fuera del alcance acordado. |
| Administración | Gestión de usuarios asociados a una empresa no es funcionalidad implementada en el prototipo: su pantalla la marcaba como "disponible próximamente". Si se requiere, definirla como nueva funcionalidad con invitación/recuperación segura. Configuración de roles/atribuciones de revisores también pendiente. |
| Solicitudes | Ampliar pruebas automatizadas de permisos/estados y validar escenarios concurrentes contra Oracle local; la historia y las notas internas ya están conectadas. |
| Catálogos | Implementar los catálogos que requieran los formularios de talento y definir su administración. |
| Pruebas y privacidad | La primera suite automatizada cubre validaciones y algunos endpoints públicos/protegidos, pero no es suite completa. Añadir integración para autorización por recurso, CV ciego, estados, RUT y archivos con datos Oracle controlados; comprobar omisión de PII en API/vistas. |
| Oracle y esquema | Probar operaciones adicionales de `020-review-case-assignment.sql` y ampliar pruebas de concurrencia en Oracle. Sustituir bootstrap de ejecución única por migraciones EF versionadas revisables. |
| Archivos y almacenamiento | **Pendiente de confirmar la forma de almacenamiento institucional.** Hoy los certificados y CV se guardan en disco (`FileStorage:RootPath` o `App_Data/Uploads`), con metadatos en `ARCHIVOS_TALENTO`. Falta definir la ruta y el respaldo reales por ambiente, permisos, retención y cómo se trasladan los archivos en despliegue (Web Deploy no debe borrar `App_Data`). |
| Carga de datos históricos | Acordar si hay datos/archivos autorizados del sistema anterior que cargar; preparar herramienta repetible, reconciliación y rollback. |
| Catálogos compartidos | Definir moderación de las competencias e idiomas que agregan los talentos por texto libre. |
| Homologación visual | Se actualizaron errores, cabeceras públicas/autenticadas y solicitudes de empresa; queda revisar con diseño la unificación de componentes del registro de empresa y talento y validar todo el recorrido en móvil. |
| Landing | Incorporar cifras, empresas socias y galería solo cuando existan datos reales aprobados. |
| Instalador | Probar `setup-local.ps1` también en PowerShell 7 y sobre un contenedor desechable desde cero. |
| Plataforma y despliegue | Preparar Docker Compose cuando estén disponibles medios Oracle autorizados; validar IIS/Web Deploy, configuración, permisos y recuperación. |
| Paridad visual/funcional | Completar trazabilidad de pantallas, endpoints, validaciones y permisos del prototipo y validar con responsables funcionales. La revisión confirmó que la gestión de usuarios de empresa era un placeholder ("disponible próximamente") y no una función existente que falte reconstruir. |

Mensajería, dashboards, estadísticas y exportaciones generales siguen fuera del primer alcance según el spec, salvo que se acuerde una dependencia.

## Próximo release (no implementado)

| Funcionalidad | Descripción | Dependencia o decisión previa |
|---|---|---|
| Correo transaccional | Notificaciones automáticas de estado de validación (talento y empresa), solicitudes de corrección y enlace seguro por correo. Hoy no se envía ningún correo. | Servidor SMTP institucional y plantillas aprobadas |
| Recuperación de contraseña | Restablecimiento seguro por correo con token de un solo uso y expiración. | Correo transaccional |
| Invitación de usuarios de empresa | Alta de usuarios adicionales asociados a una empresa, con invitación y activación segura. Hoy es un placeholder en la pantalla de Administración. | Correo transaccional y definición funcional |
| Mi cuenta (empresa) | Pantalla de gestión de cuenta de la empresa; la entrada de navegación existe pero continúa pendiente. | Definición funcional |
| Licencia Devart final | Reemplazar la licencia trial por la licencia final entregada por el municipio, con registro en el acta de entrega. | Licencia emitida por el municipio |
| Mensajería | Comunicación entre empresa, talento y OMIL dentro de la plataforma. | Fuera del primer alcance; requiere acuerdo |
| Dashboards y estadísticas | Indicadores de gestión, tableros para Admin y resúmenes históricos. | Fuera del primer alcance; requiere acuerdo |
| Exportaciones generales | Exportación de listados y reportes (CSV/Excel/PDF). | Fuera del primer alcance; requiere acuerdo |
| Configuración de roles de revisores | Administración de atribuciones de Admin y Asesor desde la aplicación. | Definición funcional |
| Administración de catálogos | Alta, edición y moderación de catálogos (competencias e idiomas aportados por talentos incluidos). | Definición de responsables |
| Carga de datos históricos | Herramienta repetible de carga, reconciliación y rollback desde el sistema anterior. | Acuerdo sobre datos autorizados |
| Almacenamiento institucional | Ruta, respaldo, retención y despliegue de `App_Data/Uploads` en ambiente real. | Infraestructura confirmada por el municipio |
| Migraciones EF Core | Reemplazar los scripts bootstrap por migraciones EF versionadas y revisables. | Validación del proveedor Devart |
| Pruebas de integración | Flujos extremo a extremo con Oracle, autorización por recurso, CV ciego, RUT, archivos y concurrencia. | Oracle de pruebas controlado |
| Despliegue | Docker Compose con medios Oracle autorizados, IIS/Web Deploy, permisos y recuperación. | Medios y servidor confirmados por el municipio |
| Términos y privacidad | Textos definitivos aprobados por asesoría legal (hoy son borradores). | Revisión legal |

## Decisiones implementadas que requieren cierre antes de producción

- El estado de validación municipal de `EMPRESAS` está separado del estado de acceso de `USUARIOS`. Se preservan las empresas existentes como validadas; las nuevas quedan pendientes.
- Un primer rechazo permite un reenvío; si el segundo envío se rechaza, pasa a `Requiere contacto`. El Admin también puede solicitar contacto directamente. Rechazo/contacto exige motivo y comentario.
- Admin y Asesor pueden tomar casos; solo quien lo tomó o un Admin puede liberarlo. No hay liberación automática ni reasignación administrativa; el caso vuelve a la cola al liberarse o cerrarse por decisión.
- El archivo de comunas disponible contiene 346 comunas, pero se requiere confirmar que corresponde a la versión institucional aprobada y mantenerlo actualizado.
- Términos y privacidad se muestran como borradores; deben ser aprobados por asesoría legal antes de producción. No se envían correos automáticos ni existe enlace seguro de corrección por correo.
- Rechazado y Suspendido no forman parte del flujo actual de talento.
- El grafo de estados de solicitudes está acordado; solo Admin/Asesor puede actualizar estados y notas internas. El historial de notas no se expone a talento ni empresa.
- El CV ciego no incluye resumen ni descripciones de texto libre para reducir el riesgo de exposición accidental de datos identificatorios.

## Validación realizada

- `dotnet build ProviEmplea.slnx --no-restore`: correcto, cero advertencias y cero errores.
- `dotnet build src\ProviEmplea.Web\ProviEmplea.Web.csproj -c Release --no-restore -o artifacts\recruitment-parity-build`: correcto, cero advertencias y cero errores después de completar perfil, vitrina y seguimiento.
- `git diff --check`: sin errores de formato.
- Catálogo JSON: 16 regiones, 346 comunas, 346 pares región/comuna únicos y sin nombres vacíos.
- Oracle 19c Docker local fue validado en diciembre de 2026; `013` y `014` se aplicaron, se verificaron grants/sinónimos y se comprobó la lectura de las 346 comunas desde la aplicación.
- `020-review-case-assignment.sql` aplicado en Oracle local con grants/sinónimos; `/health/ready` respondió `ready`. Smoke tests autenticados comprobaron que Asesor toma casos de talento y empresa, aparecen en “Mis casos tomados”, el titular puede liberar y Administrador puede liberar una toma ajena.

- 20 de diciembre de 2026: `setup-local.ps1` ejecutado de punta a punta en Windows PowerShell 5.1 sobre el esquema existente; `019` aplicado dos veces (idempotente) y fixtures coherentes (empresa validada con rol `empresa`, asesor separado); 300 contraseñas generadas cumplen longitud 24 y composición; `dotnet list package --vulnerable --include-transitive` sin hallazgos; escaneo sin caracteres U+FFFD en los catálogos.
- Hallazgos de QA inicial (QA-001 a QA-005) corregidos y verificados según lo anterior.
- `dotnet test ProviEmplea.slnx`: 13 pruebas aprobadas (RUT, validación de perfil, formato de CV, landing y endpoints protegidos); no depende de Oracle.
- `dotnet --list-runtimes` devuelve `Microsoft.NETCore.App` y `Microsoft.AspNetCore.App` 10.0.15; ambos están afectados por avisos de seguridad de .NET y se deben llevar a 10.0.16 o superior antes de exponer la aplicación.

No se ejecutaron suites completas de integraci��n. El build y las pruebas actuales pasan; las pruebas integrales de login, aprobación, carga/descarga CV, contratado y flujos de selección con Oracle requieren automatización adicional.

## Documentación relacionada

- [Guía del entorno local](GUIA-ENTORNO-LOCAL.md)
- [Contrato inicial API](CONTRATO-AUTH-ADMIN.md)
- [Inventario del prototipo](MIGRATION-INVENTORY.md)
- [Análisis de solución](ANALISIS-SOLUCION-PROPUESTA.md)
- [Spec original de la migración (referencia histórica)](../MIGRATION-SPEC.md)
- [Spec de base de datos Oracle](ORACLE-DATABASE-SPEC.md)