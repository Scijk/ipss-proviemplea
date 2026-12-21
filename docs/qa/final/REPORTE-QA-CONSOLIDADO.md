# Reporte QA consolidado y cierre definitivo

Fecha: 2026-12-21
Base exacta del desarrollador: `01853630af3d234b9c78aa502dc2f0f46a46e3cf` (`origin/main`).
Commit QA previo: `5098f3e258c33eed1e12a74f464490c219303e6a`.
Candidata final: commit QA previo más QA-009..QA-012 y documentación de cierre.
Entorno: Recovery aislado; automatización en instancias controladas y validación manual informada sobre la aplicación corregida en `http://127.0.0.1:5087`.

## 1. Resultado de la revisión de cierre

- Después de `git fetch origin main`, `origin/main` permanece en `0185363`; la rama QA estaba un commit por delante y cero por detrás. No hubo cambios nuevos del desarrollador que integrar.
- Se revisó el diff completo y los archivos no rastreados. No se detectó sustitución de funcionalidad del desarrollador ni una regresión no intencional abierta.
- Los cambios de aplicación posteriores al commit QA previo quedaron limitados a QA-009..QA-012. El resto corresponde a pruebas y documentación.
- La compilación normal terminó con 0 advertencias y 0 errores.
- La auditoría NuGet no informó paquetes vulnerables directos ni transitivos en los cinco proyectos.
- La regresión definitiva terminó 85/85 aprobada. No se repitió tras los cambios exclusivamente documentales.
- La validación manual confirmó CP-043 y CP-062. CP-063 permanece parcialmente aprobado hasta la reproducción por otro integrante.
- La entrega se realiza como commit local y ZIP externo; sin merge ni push.
- No se alteraron la matriz Excel original ni las bases originales. Las ejecuciones usaron Recovery y los registros manuales ficticios se preservan solo allí.

## 2. Rondas y procedencia de cambios

| Ronda | Base | Resultado | Procedencia principal |
|---|---|---|---|
| Ronda 1 histórica | `be602ad` | 23 acumuladas: 22 aprobadas y 1 fallida | Detección de QA-001..QA-005; la única prueba fallida reprodujo QA-002 |
| Ronda 2 histórica | `be602ad` | 33 acumuladas: 31 aprobadas y 2 fallidas | Nueve aprobadas y una fallida nuevas; se abrió QA-006 y las fallas acumuladas fueron QA-002 y QA-006 |
| Ronda 03 histórica | `22c139b` | Evidencia preservada en su worktree histórico | Hallazgos e instalación Oracle anteriores; no se modificaron en este cierre |
| QA final inicial | `0185363` | Commit local `5098f3e`; 78/78 | Verificación de correcciones del desarrollador para QA-001..QA-005, complementos QA para QA-003/QA-004 y corrección QA de QA-006 |
| QA adicional automatizada | `5098f3e` más worktree | 85/85 | QA-009, QA-010 y QA-011; QA-012 introducida y corregida por QA |
| Cierre manual | Misma candidata corregida | CP-043 y CP-062 aprobados; CP-063 parcial | Resultados manuales informados sobre puerto 5087 |

La base `0185363` incorporó correcciones del desarrollador para QA-001, QA-002 y las soluciones iniciales de QA-003..QA-005; también agregó currículum privado y migración 024, marca de contratación, revocación de sesión y el proyecto unitario inicial.

Correcciones complementarias QA del commit `5098f3e`: validación estricta del destino Oracle, manejo de BOM/`pipefail`, RUT y limpieza local de QA-006, respuesta HTTP de API, integración de pruebas Oracle/Playwright y documentación técnica.

Correcciones QA posteriores: partición autenticada del rate limit, confirmación visible de alta de Administrador, descarga vigente del currículum y restauración del middleware de rate limit.

## 3. Revisión funcional y visual del diff

- Vista Razor modificada: `Pages/Admin/Funcionarios.cshtml`, únicamente para mostrar el aviso de éxito ya emitido por el alta. Reutiliza las clases existentes `alert alert-success` y agrega `role="status"`.
- No se modificaron CSS ni JavaScript.
- No se eliminaron ni sustituyeron rutas, botones, menús o elementos de navegación.
- Las rutas añadidas al diff pertenecen a pruebas o health checks; la ruta pública de producto no cambió.
- `Program.cs` cambia exclusivamente canalización, respuestas API y partición del limitador.
- `Perfil.cshtml.cs` agrega `Cache-Control: no-store` a la descarga privada del currículum; no cambia la interfaz.
- Las diferencias visuales intencionales se reducen al aviso de confirmación del alta de Administrador.
- Los archivos no rastreados válidos son pruebas y documentación. Los TRX crudos se excluyen del commit y del ZIP.

## 4. Defectos reproducidos y corregidos


### QA-009 — Un usuario autenticado consume el límite global por IP

- **Estado inicial:** Abierto, reproducido antes de modificar producto.
- **Severidad:** Media.
- **Caso:** registro y aprobación de Talento, seguidos por rechazo de archivo no PDF, carga, descarga y reemplazo del currículum PDF.
- **Resultado esperado:** cada identidad autenticada conserva su propio límite; el flujo legítimo finaliza.
- **Resultado observado:** el reemplazo del currículum respondía `429 Demasiadas solicitudes`, incluso después de iniciar el caso con una ventana limpia.
- **Causa:** la política `auth-write` compartía una única partición por IP entre registro anónimo, Administrador y Talento.
- **Estado final:** Cerrado. `auth-write` usa `NameIdentifier` para usuarios autenticados y conserva la IP para solicitudes anónimas. La autenticación ocurre antes del limitador.
- **Evidencia final:** `QA-RateLimiting-Dirigida.trx`, `QA-Cierre-Integracion.trx` y `QA-Cierre-CP041-044-052-053-064.trx`.

### QA-010 — El alta de Administrador pierde la confirmación

- **Estado inicial:** Abierto, reproducido antes de modificar producto.
- **Severidad:** Baja.
- **Caso:** crear una cuenta Administrador válida desde `/admin/usuarios/nuevo`.
- **Resultado esperado:** el directorio confirma “Administrador creado correctamente.” después de la redirección.
- **Resultado observado:** la cuenta se creaba y aparecía en el directorio, pero no se mostraba confirmación.
- **Causa:** `CrearUsuarioModel` escribía `Notice` en `TempData`; `FuncionariosModel` no recuperaba ni presentaba ese valor.
- **Estado final:** Cerrado. `FuncionariosModel` consume el valor y la vista presenta el aviso con `role="status"`.
- **Evidencia final:** `QA-Cierre-CP011-013-015.trx`, con aserción sobre el mensaje visible.

### QA-011 — La descarga del currículum reemplazado puede devolver la versión anterior

- **Estado inicial:** Abierto, reproducido antes de modificar producto.
- **Severidad:** Alta.
- **Caso:** cargar un currículum, descargarlo, reemplazarlo y descargar nuevamente desde el mismo enlace.
- **Resultado esperado:** la segunda descarga contiene exactamente el PDF de reemplazo.
- **Resultado observado:** la segunda descarga devolvía los bytes del primer PDF.
- **Causa:** la respuesta del enlace estable `?handler=Curriculum&descargar=true` permitía reutilizar una descarga cacheada.
- **Estado final:** Cerrado. La respuesta privada del currículum incluye `Cache-Control: no-store`.
- **Evidencia final:** `QA-Cierre-CP041-044-052-053-064.trx`, con comparación byte a byte de la primera y la segunda versión.

### QA-012 — Regresión de QA: el middleware de limitación quedó desactivado

- **Estado inicial:** Abierto, detectado e informado durante la revisión técnica previa al paquete.
- **Severidad:** Alta.
- **Origen:** regresión introducida durante el propio trabajo QA al corregir QA-009. Al mover autenticación antes del limitador se reemplazó accidentalmente la llamada a `UseRateLimiter()` en vez de reinsertarla.
- **Resultado esperado:** las políticas `login` y `auth-write` se ejecutan después de autenticar y antes de antiforgery/autorización.
- **Resultado observado:** las políticas estaban registradas, pero ninguna solicitud era limitada.
- **Estado final:** Cerrado por QA. El orden efectivo es `UseAuthentication()`, `UseRateLimiter()`, antiforgery y `UseAuthorization()`.
- **Evidencia final:** `QA-RateLimiting-Dirigida.trx` y la misma prueba incluida en `QA-Cierre-Integracion.trx`.

Los registros fallidos iniciales de QA-009, QA-010 y QA-011 fueron sobrescritos durante sus repeticiones. Su evidencia previa estable es la observación transcrita en este informe; los TRX conservados con esos nombres son posteriores a la corrección. No se presenta un TRX aprobado como evidencia de la falla inicial.

## 5. Revisión de seguridad de middlewares

- `login` mantiene partición por IP y una ventana fija de 10 solicitudes por minuto.
- `auth-write` limita por identidad autenticada; una solicitud anónima o con credencial no válida cae en la partición por IP.
- Las escrituras anónimas siguen limitadas: no existe una rama que omita el limitador.
- Antiforgery permanece después del limitador y antes de autorización. No se desactivó ni se agregó una excepción.
- La prueba dirigida consume 10 solicitudes y comprueba `429` en la número 11 para login y escritura anónima; también comprueba particiones independientes para Administrador y Asesor.
- La validación de sesión y las políticas de autorización existentes permanecen activas.

Limitación heredada documentada: `[EnableRateLimiting("login")]` está aplicado a la página Razor completa, por lo que cuentan el GET del formulario y el POST. Una corrida diagnóstica de los cuatro flujos nuevos contra una sola instancia acumuló el límite y terminó 2 aprobada/2 fallidas. No se cambió esa regla en este cierre. Los cuatro escenarios se repitieron individualmente contra instancias temporales limpias y aprobaron; el TRX diagnóstico fallido no forma parte de la evidencia distribuible.

## 6. Regresión definitiva

| Suite | Aprobadas | Fallidas | Omitidas | Evidencia |
|---|---:|---:|---:|---|
| Unitarias | 48 | 0 | 0 | `QA-Cierre-Unitarias.trx` |
| Integración/Oracle | 28 | 0 | 0 | `QA-Cierre-Integracion.trx` |
| Talento, aprobación y currículum | 1 | 0 | 0 | `QA-Cierre-CP041-044-052-053-064.trx` |
| Empresa pendiente, aprobación e ingreso | 1 | 0 | 0 | `QA-Cierre-CP047-050-054-055.trx` |
| Alta de Administrador | 1 | 0 | 0 | `QA-Cierre-CP011-013-015.trx` |
| Rechazo de Empresa e historial | 1 | 0 | 0 | `QA-Cierre-CP056-060-Rechazo.trx` |
| Funcionales Playwright heredadas | 5 | 0 | 0 | `QA-Cierre-Funcional-Heredada.trx` |
| **Total definitivo** | **85** | **0** | **0** | |

`QA-RateLimiting-Dirigida.trx` contiene una ejecución dirigida adicional aprobada. No se suma al total porque la misma prueba ya integra las 28 pruebas de integración.

## 7. Paralelismo y cobertura de concurrencia

Se mantiene `parallelizeTestCollections: false` solamente en el ensamblado funcional. Razones:

- todas las clases usan la misma aplicación externa, la misma base Recovery y la misma IP de origen;
- varias pruebas crean y eliminan relaciones Oracle;
- el limitador en memoria hace que ejecuciones simultáneas interfieran entre sí sin representar concurrencia de usuarios independientes.

La serialización funcional evita interferencia del arnés; no oculta defectos de concurrencia de aplicación:

- integración conserva la configuración normal del runner;
- `ReviewAssignment_AllowsOnlyOneConcurrentOwner` lanza operaciones concurrentes con `Task.WhenAll`;
- esa prueba aprobó dentro de `QA-Cierre-Integracion.trx`.

## 8. Comprobaciones adicionales y ensayo manual

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Flujo completo de Talento | Aprobada | Automatización y ensayo manual informado |
| Certificado obligatorio, CP-043 | Aprobada | Sin certificado no finaliza; cuenta guardada pero restringida |
| Certificado, asignación, descarga y aprobación | Aprobada | Ensayo manual informado |
| Perfil y ciclo de currículum | Aprobada | Automatización y ensayo manual informado |
| Empresa pendiente, aprobación e ingreso | Aprobada | Automatización y ensayo manual informado |
| Vitrina y CV ciego | Aprobada | Disponible en ensayo manual; minimización indirecta sigue siendo decisión institucional |
| Solicitud y estado Contactado | Aprobada técnicamente | Solicitud recibida por Administración y actualización visible para Empresa |
| Rechazo de segunda Empresa | Aprobada técnicamente | Rechazo, historial y restricción de acceso confirmados |
| Permisos de Asesor | Aprobada en el alcance existente | Bandejas y solicitudes disponibles; gestión de funcionarios bloqueada |
| Ensayo CP-062 | Aprobada | Recorrido anterior informado sobre puerto 5087 |

No se atribuyen al ensayo manual comprobaciones distintas de las informadas. Las identidades ficticias creadas manualmente permanecen en Recovery para una eventual presentación; no se incluyen en repositorio, evidencias ni ZIP.

## 9. Reconciliación de la matriz

- Matriz original externa: 63 casos, CP-001..CP-063.
- SHA-256 de la matriz original: `a2888dab450b85fa4da37bef8a77937c5ad3c7bb4133b946946c86271eac5a83`.
- La matriz original no fue modificada.
- Copia actualizada: `MATRIZ-CASOS-PRUEBA-ACTUALIZADA.csv`, 71 casos, CP-001..CP-071.
- CP-043 y CP-062 pasan a Aprobada exclusivamente por los resultados manuales informados.
- CP-063 permanece Aprobada parcial.

Estados finales:

- 46 Aprobada.
- 19 Pendiente.
- 4 Aprobada parcial.
- 2 Aprobada técnicamente.

Clasificación de alcance, sin cambios:

- **Comprometida (47):** CP-001..CP-011, CP-013, CP-015, CP-035..CP-058, CP-061..CP-066 y CP-068..CP-071.
- **Alcance por confirmar (17):** CP-012, CP-014, CP-016..CP-022, CP-026..CP-031, CP-033 y CP-034.
- **Condicional (3):** CP-023, CP-059 y CP-060.
- **Decisión institucional (4):** CP-024, CP-025, CP-032 y CP-067.

Pendientes que requieren decisión:

- CP-012 y CP-014..CP-022: alta de Asesor, RUT y ciclo de vida de funcionarios.
- CP-024 y CP-025: protección del último Administrador y política de revocación por cambios futuros de rol/inactividad.
- CP-026..CP-034: invitaciones; alcance, vigencia, reenvío y vínculo con destinatario.
- CP-059 y CP-060: confirmar estados, motivos y exposición institucional del seguimiento/rechazo.
- CP-067: decidir si institución educativa y lugar de trabajo deben ocultarse para reducir identificación indirecta.

## 10. Observaciones de contenido, no defectos funcionales

- **OBS-CONT-001 — Antigüedad máxima del certificado:** sustituir el texto provisional solamente cuando la OMIL confirme el plazo exacto. No se modifica ni se inventa un valor en este cierre.
- **OBS-CONT-002 — Obtención directa mediante Municipalidad:** revisar si corresponde retirar la opción actual, porque el servicio no está disponible y representa una posibilidad futura. No se modifica en este cierre.

Estas observaciones no amplían el alcance académico ni cambian el estado funcional de los casos.

## 11. Evidencias y procedencia

- Los TRX originales permanecen sin modificar en `TestResults/qa-cierre` y se excluyen del commit y del ZIP.
- Los TRX crudos contienen usuario, equipo, raíz de despliegue y rutas locales; no son adecuados para distribución.
- La entrega usa copias sanitizadas con manifiesto y SHA-256.
- La sanitización reemplaza identidad del runner, equipo, raíces locales, correos y RUT; no altera los originales.
- La copia sanitizada fue revisada sin coincidencias para identidad local, correos, RUT, contraseñas, JWT, claves privadas, cadenas de conexión ni licencias.
- Las credenciales del fixture funcional se reciben por variables de entorno; no se documentan ni se incluyen.
- Los registros manuales ficticios permanecen únicamente en Recovery.

## 12. CP-063 y continuidad

### CP-063 — Aprobada parcial

La compilación, las 85 pruebas, el ensayo manual, la matriz, las evidencias y el procedimiento están preparados. Sigue pendiente que un segundo integrante ejecute la guía en un entorno aislado y confirme que puede reproducir el arranque y el recorrido sin asistencia.

La integración debe partir exactamente de `01853630af3d234b9c78aa502dc2f0f46a46e3cf`. El diff de entrega se valida en un worktree temporal antes de distribuirlo. No se modifica `main` ni los worktrees históricos.
