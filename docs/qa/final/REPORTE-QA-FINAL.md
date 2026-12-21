# Reporte QA final

Fecha: 2026-12-21
Base evaluada: `origin/main` en `01853630af3d234b9c78aa502dc2f0f46a46e3cf`
Ronda anterior preservada: commit base `22c139b`, worktree `C:\Desarrollo\Repos\ipss-proviemplea-qa-ronda03`
Rama de trabajo: `qa/final-ronda-03` (entrega en commit local; sin merge ni push)

## 1. Alcance

Se integraron las pruebas QA de Ronda 03 con las pruebas unitarias incorporadas por desarrollo, se aplicó la migración `024-talent-resume-document-type.sql` y se evaluaron las funciones nuevas de currículum, marca de contratación y revocación de sesión. Las correcciones se limitaron a defectos reproducidos en esta ejecución.

El Oracle original `ipss-oracle19c` y la evidencia `ipss-oracle19c-qa-r03` no se modificaron. Las pruebas principales reutilizaron `ipss-oracle19c-recovery-r03-recovery`. La instalación limpia usó el contenedor y volumen nuevos `ipss-oracle19c-qa-final-clean` y `proviemplea-qa-final-clean-oradata`; quedaron preservados y el contenedor quedó detenido.

### Origen de los cambios evaluados

- **Desarrollador, presente en `0185363`:** carga privada de currículum y migración `024`, marca de contratación, revocación de sesión por usuario/rol/estado empresarial y proyecto unitario inicial.
- **QA final:** integración de pruebas heredadas, cobertura Oracle/Playwright y casos de currículum/contratación/revocación; correcciones de RUT, instalador, limpieza de fixtures y códigos HTTP API; documentación y evidencia.
- **Fuera de alcance:** nuevas funciones de producto, decisiones municipales de privacidad/retención, arquitectura productiva de Oracle y cierre de brechas funcionales históricas.

## 2. Línea base antes de corregir

| Suite | Aprobadas | Fallidas | Omitidas |
|---|---:|---:|---:|
| Unitarias | 48 | 0 | 0 |
| Integración/Oracle | 20 | 2 | 0 |
| Funcionales Playwright | 4 | 1 | 0 |
| **Total** | **72** | **3** | **0** |

Fallos reproducidos:

1. `QA-006`: dos RUT de talento y dos RUT de empresa del fixture local tenían dígito verificador inválido.
2. La prueba heredada esperaba acceso parcial de una empresa pendiente, pero la nueva validación por solicitud revoca correctamente toda sesión de empresa que deja de estar `Validada`; el contrato actual es `401`.
3. La prueba funcional esperaba el encabezado anterior “Seguimiento de solicitudes”; la pantalla actual y legítima usa “Solicitudes de empresas”.

Durante la cobertura nueva se reprodujo además un defecto: un `PATCH` no autorizado de Asesor al endpoint de contratación terminaba en `400` vacío en vez de `403`, porque la página HTML de error se reejecutaba para rutas API.

## 3. Correcciones aplicadas

### 3.1 Datos locales y QA-006

- `017-local-test-accounts.sql`: los cuatro RUT ficticios ahora pasan el mismo validador chileno usado por la aplicación.
- `012-local-registration-cleanup.sql`: elimina las empresas ficticias por sus IDs estables; nunca por la sola coincidencia de RUT.
- La prueba `LocalRegistrationFixtures_UseValidNationalIds` se mantuvo; no se debilitó ni se omitió.

### 3.2 Instalador Oracle

- **R03-ENV001:** el healthcheck de la imagen puede informar `healthy` antes del cierre real de DBCA. `setup-local.ps1` ahora exige además `DATABASE IS READY TO USE!` antes del inventario o cualquier escritura.
- En instalación limpia se observó explícitamente `HEALTH=healthy` y `DBCA_MARKER=False`; el instalador seguía esperando. Solo continuó después del marcador.
- Windows PowerShell 5.1 introdujo un BOM en la primera entrada SQL del contenedor limpio. El flujo elimina ese BOM antes de SQL*Plus y conserva `pipefail`, por lo que los errores del cliente siguen deteniendo la instalación.
- **QA-003:** la cadena se parsea y valida por su valor efectivo antes del primer SQL de escritura. Exige una única definición de servidor, puerto, usuario, servicio y `Direct=True`; rechaza duplicados y los destinos alternativos `Data Source`/`SID`.
- Si el contenedor predeterminado no existe, PowerShell 5.1 prepara `.env` y usa Compose. Un `ContainerName` personalizado inexistente se rechaza antes de Compose, porque el archivo incluido crea únicamente `ipss-oracle19c`.
- **QA-002:** se recreó el estado heredado que compartía identidad entre empresa y asesor. El instalador restauró las identidades separadas, eliminó el funcionario residual y mantuvo cero roles incompatibles. Una segunda ejecución produjo los mismos invariantes.

### 3.3 API y contratos actuales

- Las rutas `/api` deshabilitan la reejecución de páginas HTML de estado. El `PATCH /api/v1/admin/usuarios/{id}/contratado` conserva `403` para Asesor; las páginas web mantienen su pantalla pública 404/403.
- Las expectativas de empresa pendiente se actualizaron a `401`, consistente con `SessionValidator`.
- La prueba de duplicidad de RUT dejó de depender de los valores inválidos antiguos y usa el segundo perfil real como colisión.
- El encabezado funcional de solicitudes se alineó con la pantalla actual.

## 4. Funciones nuevas evaluadas

| Función | Evidencia | Resultado |
|---|---|---|
| Currículum PDF | Carga HTTP, persistencia, descarga propia, bytes/tipo, `nosniff`, aislamiento entre talentos y rechazo por rol | Aprobada |
| CV ciego | Lista explícita de propiedades; sin nombre, correo, RUT, teléfono, dirección, resumen ni descripciones libres | Aprobada |
| Marca contratado | Solo Admin; cambio persistido, reversión y prohibición para Asesor | Aprobada |
| Revocación de empresa | El mismo token pasa con empresa validada y recibe `401` inmediatamente después de cambiar a pendiente | Aprobada |
| Migración 024 | `CK_ARCHIVOS_TIPO` acepta únicamente `comprobante_residencia` y `cv` | Aprobada |

Riesgo de privacidad no resuelto por código: institución educativa y lugar de trabajo permanecen en el CV ciego y pueden permitir identificación indirecta en comunidades pequeñas. No se declara defecto sin una política municipal que defina ese límite; requiere decisión formal de minimización.

## 5. Oracle limpio, legado e idempotencia

La instalación limpia y su repetición terminaron correctamente con Windows PowerShell 5.1. Verificación posterior:

- `NLS_CHARACTERSET=AL32UTF8`.
- Usuarios `PROVIEMPLEA_DDL` y `PROVIEMPLEA`: 2 de 2 en estado `OPEN`.
- 36 tablas del esquema propietario.
- Cero membresías/funcionarios con rol incompatible.
- Restricción de archivos compatible con currículum.

En Recovery, el escenario heredado y dos ejecuciones consecutivas conservaron:

- empresa validada: una identidad y membresía con rol `empresa`;
- asesor: una identidad y funcionario con rol `asesor`;
- funcionario residual en el identificador empresarial: 0;
- incoherencias de rol: 0.

## 6. Regresión final

| Verificación | Resultado |
|---|---|
| `dotnet build ProviEmplea.slnx --no-restore` | Correcta; 0 advertencias, 0 errores |
| Unitarias | 48/48 aprobadas |
| Integración/Oracle | 25/25 aprobadas |
| Funcionales Playwright | 5/5 aprobadas |
| **Total automatizado** | **78/78 aprobadas; 0 fallidas; 0 omitidas** |
| NuGet directo y transitivo | 0 paquetes vulnerables en los orígenes actuales |
| Smoke visual | Landing real en `http://127.0.0.1:5087`, título `Inicio - ProviEmplea`, acciones y composición visibles |

## 7. Estado consolidado de hallazgos

| Hallazgo | Estado final | Evidencia |
|---|---|---|
| QA-001 | Cerrado | Restore/build y auditoría NuGet correctos |
| QA-002 | Cerrado | Instalación limpia, reparación heredada y repetición verificadas |
| QA-003 | Cerrado | Host, puerto, usuario y servicio local validados antes de modificar Oracle |
| QA-004 | Cerrado | Instalador completo en Windows PowerShell 5.1; BOM corregido |
| QA-005 | Cerrado | Usuarios creados y en estado `OPEN`; aplicación e integración conectan |
| QA-006 | Cerrado | Cuatro fixtures corregidos y prueba Oracle aprobada |
| QA-007 | Cerrado en los entornos evaluados | `AL32UTF8`, reparación `023` aplicada y suite con textos Unicode aprobada |
| QA-008 / R03-ORACLE-002 | Cerrado en los entornos evaluados | Espera DBCA corregida; usuarios Recovery y clean permanecen `OPEN` durante instalación y regresión |
| R03-ENV001 | Cerrado | Instalador bloqueado mientras health era `healthy` pero faltaba el marcador DBCA |

## 8. Revisión precommit

- Diff completo revisado respecto de `0185363`, incluidos los doce archivos nuevos de pruebas e informes.
- Defectos concretos corregidos en esta revisión: limpieza empresarial basada en RUT, aceptación de parámetros de conexión duplicados/contradictorios y creación ambigua con un nombre de contenedor personalizado inexistente.
- Comprobación aislada con Windows PowerShell 5.1: conexión canónica aceptada; servidor/servicio duplicados, alias contradictorio y `Direct=False` rechazados antes de SQL; contenedor predeterminado inexistente deriva a Compose sin reconstruir Oracle.
- Reinicio real de Recovery: volvió a `healthy` y el marcador `DATABASE IS READY TO USE!` aumentó de 1 a 2, confirmando que la imagen lo vuelve a emitir en reinicios.
- Regresión posterior a las correcciones: 78/78 aprobadas, build sin advertencias ni errores.
- Auditoría del conjunto a versionar: sin claves privadas, secretos, valores de licencia, rutas personales ni binarios/ZIP generados.

### Runtime .NET

- SDK activo `10.0.405`; host, `Microsoft.NETCore.App` y `Microsoft.AspNetCore.App` usados por el proyecto: `10.0.16`.
- También hay runtimes antiguos instalados (`6.0.5`, `9.0.0/9.0.1` y varios `10.0.x`). No forman parte del paquete ni de la ejecución net10 validada, pero deben gestionarse a nivel de estación.
- `dotnet list package --vulnerable --include-transitive` audita dependencias NuGet; no audita la seguridad de los runtimes instalados. Esta revisión inventarió runtimes, no ejecutó un escáner de vulnerabilidades del sistema.

## 9. Riesgos restantes

1. Definir institucionalmente si institución y lugar de trabajo deben ocultarse o generalizarse en el CV ciego.
2. Definir almacenamiento, retención, respaldo y eliminación de currículums; actualmente se guardan fuera de `wwwroot` en disco local.
3. La imagen Oracle de terceros es solo para desarrollo/QA; producción requiere medios y operación aprobados.
4. Persisten brechas funcionales ya documentadas del producto (por ejemplo Mi cuenta, correo transaccional y decisiones legales); no se ampliaron en esta QA final.
