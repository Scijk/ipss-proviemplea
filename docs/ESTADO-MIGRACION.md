# Estado de la migración

**Actualizado:** 15 de diciembre de 2026
**Base:** estado del repositorio destino y del spec; el inventario del prototipo está en [MIGRATION-INVENTORY.md](MIGRATION-INVENTORY.md).

## Resumen

El destino cuenta con una primera vertical funcional de autenticación, talento, registro y validación municipal de empresas, y selección. Compila con .NET 10. Oracle 19c local y la lectura del catálogo se probaron en diciembre de 2026; siguen pendientes pruebas automatizadas de flujo extremo a extremo.

## Implementado

- Login y registro de talento/empresa en Razor y API JSON, autenticación JWT y navegación por rol.
- Registro de empresa en tres pasos, con datos de persona de contacto, empresa, comuna y aceptación versionada de términos; las altas quedan pendientes de validación municipal.
- Pantalla de estado empresarial y edición de perfil; reenvío permitido una sola vez tras el primer rechazo.
- Login empresarial bloqueado server-side hasta `Validada`; los mensajes de estado solo se muestran tras verificar las credenciales y los errores de credenciales mantienen respuesta genérica.
- Primer ingreso aprobado con aviso de validación; RUT formateado únicamente en vistas y rubros/tipos presentados con etiquetas canónicas por ID.
- Navegación empresarial para Inicio, Perfil, Vitrina, Solicitudes y Mi cuenta. Perfil está disponible; Vitrina, Solicitudes y Mi cuenta muestran un placeholder “Estamos trabajando”.
- Revisión Admin de empresas con acciones validar, rechazar y solicitar contacto, auditoría de decisiones y restricciones server-side de vitrina/solicitudes hasta la validación.
- Catálogo de comunas de 16 regiones/346 comunas en `Properties/RegionComunas.json` y script idempotente para cargarlo en Oracle.
- Scripts `015-repair-commune-unicode.sql` y `016-repair-company-catalog-unicode.sql` para reparar etiquetas existentes dañadas; los scripts de reparación no alteran IDs ni relaciones.
- Perfil mínimo de talento pendiente: nombre completo, RUT, teléfono y resumen opcional; alta, edición y eliminación lógica de experiencia laboral.
- Carga del certificado de residencia (PDF, Word, JPG o PNG, hasta 5 MB) a almacenamiento local fuera de `wwwroot`; acceso restringido al titular o Admin.
- Perfil de empresa y contacto.
- Servicios/endpoints para vitrina de CV ciego y solicitudes de selección, con autorización server-side; las vistas Razor de Vitrina y Solicitudes para empresas están temporalmente en construcción.
- Solicitudes empresa-talento, consulta por empresa/talento y seguimiento Admin/OMIL disponibles en servicios/API.
- Revisión Admin de talentos pendientes y descarga del certificado.
- Scripts bootstrap Oracle `001-authentication.sql` y `002-talent-selection.sql`, en ese orden.
- Guía local, contrato API, README y exclusión de archivos subidos en Git actualizados.

## Pendiente frente al prototipo y el spec

| Área | Pendiente |
|---|---|
| Perfil laboral de talento | Educación, perfeccionamiento, competencias, idiomas y preferencias laborales; definir qué otros documentos forman parte de esta entrega. |
| Administración | Gestión de usuarios asociados a una empresa y configuración de roles/atribuciones de revisores. |
| Solicitudes | Confirmar el grafo de transiciones; completar paridad de detalle, historial y notas conforme al contrato aprobado. |
| Catálogos | Implementar los catálogos que requieran los formularios de talento y definir su administración. |
| Pruebas y privacidad | Añadir pruebas automatizadas unitarias, API e integración para autorización por recurso, CV ciego, estados, RUT y archivos. Las descripciones libres se excluyen del CV ciego; validar el resto de rutas y serializaciones. |
| Oracle y esquema | Probar scripts, EF/Devart y operaciones CRUD contra Oracle. Sustituir bootstrap de ejecución única por migraciones EF versionadas revisables. |
| Migración de datos | Acordar si hay datos/archivos autorizados que migrar; preparar herramienta repetible, reconciliación y rollback. |
| Plataforma y despliegue | Preparar Docker Compose cuando estén disponibles medios Oracle autorizados; validar IIS/Web Deploy, configuración, permisos y recuperación. |
| Paridad visual/funcional | Completar trazabilidad de pantallas, endpoints, validaciones y permisos del prototipo y validar con responsables funcionales. |

Mensajería, dashboards, estadísticas y exportaciones generales siguen fuera del primer alcance según el spec, salvo que se acuerde una dependencia.

## Decisiones implementadas que requieren cierre antes de producción

- El estado de validación municipal de `EMPRESAS` está separado del estado de acceso de `USUARIOS`. Se preservan las empresas existentes como validadas; las nuevas quedan pendientes.
- Un primer rechazo permite un reenvío; si el segundo envío se rechaza, pasa a `Requiere contacto`. El Admin también puede solicitar contacto directamente. Rechazo/contacto exige motivo y comentario.
- El archivo de comunas disponible contiene 346 comunas, pero se requiere confirmar que corresponde a la versión institucional aprobada y mantenerlo actualizado.
- Términos y privacidad se muestran como borradores; deben ser aprobados por asesoría legal antes de producción. No se envían correos automáticos ni existe enlace seguro de corrección por correo.
- Rechazado y Suspendido no forman parte del flujo actual de talento.
- Las solicitudes usan `Solicitado`, `Contactado`, `Entrevista`, `Seleccionado`, `No seleccionado` y `Cerrado`; el grafo de transiciones requiere confirmación.
- El CV ciego no incluye resumen ni descripciones de texto libre para reducir el riesgo de exposición accidental de datos identificatorios.

## Validación realizada

- `dotnet build ProviEmplea.slnx --no-restore`: correcto, cero advertencias y cero errores.
- `git diff --check`: sin errores de formato.
- Catálogo JSON: 16 regiones, 346 comunas, 346 pares región/comuna únicos y sin nombres vacíos.
- Oracle 19c Docker local fue validado en diciembre de 2026; `013` y `014` se aplicaron, se verificaron grants/sinónimos y se comprobó la lectura de las 346 comunas desde la aplicación.

No se ejecutaron pruebas automatizadas de aplicación ni suites completas de integración. El build local pasa; las pruebas integrales de login, aprobación y flujos de selección requieren automatización adicional.

## Documentación relacionada

- [Guía del entorno local](GUIA-ENTORNO-LOCAL.md)
- [Contrato inicial API](CONTRATO-AUTH-ADMIN.md)
- [Inventario del prototipo](MIGRATION-INVENTORY.md)
- [Análisis de solución](ANALISIS-SOLUCION-PROPUESTA.md)
- [Spec rector](../MIGRATION-SPEC.md)
