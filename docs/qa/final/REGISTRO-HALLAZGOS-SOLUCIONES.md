# Registro consolidado de hallazgos y soluciones

Fecha: 2026-12-21
Base exacta del desarrollador: `01853630af3d234b9c78aa502dc2f0f46a46e3cf`
Commit QA previo: `5098f3e258c33eed1e12a74f464490c219303e6a`

## Funciones del desarrollador evaluadas

| Función presente en `0185363` | Resultado QA | Corrección QA asociada |
|---|---|---|
| Currículum privado y migración 024 | Aprobada | QA-011 impide reutilizar una descarga anterior después del reemplazo |
| Marca de contratación | Aprobada | Ninguna funcional; se corrigió la respuesta API para conservar `403` |
| Revocación de sesión | Aprobada | Expectativas QA alineadas con `401` para Empresa que deja de estar validada |
| Proyecto unitario inicial | Aprobada | Integrado en la solución y ampliado con cobertura contractual |

## Hallazgos funcionales y técnicos

| ID | Ronda | Origen de la corrección | Estado | Solución y evidencia |
|---|---|---|---|---|
| QA-001 | QA final inicial | QA | Cerrado | Restore, build y auditoría NuGet correctos |
| QA-002 | Ronda 03/QA final | QA | Cerrado | Separación y reparación idempotente de identidades Empresa/Asesor |
| QA-003 | QA final inicial | QA | Cerrado | Validación efectiva de host, puerto, usuario, servicio y parámetros contradictorios antes de escribir en Oracle |
| QA-004 | QA final inicial | QA | Cerrado | Entrada SQL UTF-8 compatible con Windows PowerShell 5.1 y 7; eliminación controlada de BOM |
| QA-005 | QA final inicial | QA | Cerrado | Contraseñas locales compatibles con Oracle 19c y usuarios abiertos |
| QA-006 | QA final inicial | QA | Cerrado | Cuatro RUT ficticios corregidos; limpieza empresarial por ID estable |
| QA-007 | Ronda 03/QA final | QA | Cerrado en los entornos evaluados | Reparación y comprobación de Unicode en Oracle |
| QA-008 / R03-ORACLE-002 | QA final inicial | QA | Cerrado en los entornos evaluados | Instalador espera el término real de DBCA y conserva usuarios disponibles |
| R03-ENV001 | QA final inicial | QA | Cerrado | Healthcheck complementado con `DATABASE IS READY TO USE!` |
| QA-009 | QA adicional | QA | Cerrado | `auth-write` limita por `NameIdentifier` autenticado y por IP para anónimos; prueba dirigida aprobada |
| QA-010 | QA adicional | QA | Cerrado | Confirmación de alta de Administrador transferida con `TempData` y mostrada con `role="status"` |
| QA-011 | QA adicional | QA | Cerrado | Descarga de currículum con `Cache-Control: no-store`; comparación byte a byte aprobada |
| QA-012 | QA adicional | QA, regresión propia | Cerrado | Al corregir QA-009 se omitió `UseRateLimiter()`; QA detectó la regresión, restauró el orden autenticación → limitador → antiforgery → autorización y agregó prueba dirigida |

## Validación manual informada

- CP-043: sin certificado no finaliza el registro; la cuenta queda guardada pero restringida.
- Registro, certificado, asignación, descarga, aprobación e ingreso posterior de Talento: correctos.
- Perfil y ciclo de currículum: correctos.
- Registro, bloqueo pendiente, aprobación e ingreso de Empresa: correctos.
- Vitrina de Talentos y CV ciego: disponibles.
- Solicitud de contacto y estado Contactado: visibles para los actores informados.
- Rechazo de segunda Empresa, historial y restricción: correctos.
- Asesor: bandejas y solicitudes disponibles; gestión de funcionarios bloqueada.

No se registran como manuales comprobaciones distintas de las informadas.

## Observaciones de contenido

| ID | Tipo | Estado | Acción pendiente |
|---|---|---|---|
| OBS-CONT-001 | Contenido, no defecto funcional | Abierta | Reemplazar la antigüedad máxima provisional del certificado solo después de que la OMIL confirme el plazo exacto |
| OBS-CONT-002 | Contenido, no defecto funcional | Abierta | Confirmar si debe retirarse la opción de obtención directa mediante Municipalidad; actualmente no está disponible y sería futura |

No se modifican estas opciones ni se inventan valores en el cierre.

## Limitaciones de evidencia

- Los TRX fallidos iniciales de QA-009, QA-010 y QA-011 fueron sobrescritos. La evidencia previa estable es la observación transcrita en los informes; los TRX conservados son posteriores a la corrección.
- Una ejecución agrupada de cuatro flujos funcionales terminó 2 aprobada/2 fallidas al acumular el límite heredado de login, que cuenta GET y POST por IP. Los cuatro flujos aprobaron por separado contra instancias temporales limpias.
- CP-063 permanece parcialmente aprobado hasta que otro integrante reproduzca el procedimiento.
- Los alcances condicionales, por confirmar y de decisión institucional conservan esa clasificación; no se convierten en defectos.
