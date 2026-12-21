# Continuidad QA final

## Estado de código

- Base exacta del desarrollador: `01853630af3d234b9c78aa502dc2f0f46a46e3cf` (`origin/main`).
- Commit QA previo: `5098f3e258c33eed1e12a74f464490c219303e6a`.
- Rama: `qa/final-ronda-03`.
- El commit que contiene este documento es el cierre definitivo de QA.
- Estado esperado: rama local por delante de `origin/main`; sin merge ni push.
- La Ronda 03 histórica y sus worktrees no se modificaron.

Contenido del cierre:

- proyectos y pruebas unitarias, integración/Oracle y funcionales Playwright;
- correcciones QA del instalador, fixtures, respuestas API y QA-009..QA-012;
- matriz de 71 casos actualizada con la validación manual informada;
- informe y registro consolidado de hallazgos;
- evidencias sanitizadas, manifiesto y diff completo en el ZIP externo.

## Resultado reproducible

- Build: 0 advertencias, 0 errores.
- Unitarias: 48/48.
- Integración/Oracle: 28/28.
- Funcionales Playwright: 9/9 en ejecuciones controladas.
- Total automatizado: **85/85**, 0 fallidas, 0 omitidas.
- NuGet: sin paquetes vulnerables directos o transitivos reportados.
- Ensayo manual: CP-043 y CP-062 aprobados con los resultados informados en el reporte consolidado.
- CP-063: aprobado parcialmente; falta reproducción por otro integrante.

Los cambios posteriores a estas 85 pruebas son documentales. La suite no se repitió por esa razón.

## Recursos preservados

- Oracle original: no modificado.
- Evidencias y worktrees históricos: no modificados.
- Recovery: preservado.
- Registros ficticios de Talento y Empresa creados durante el ensayo manual: preservados únicamente en Recovery para una eventual presentación.
- Esos registros no se incorporan al repositorio, las evidencias sanitizadas ni el ZIP.
- Secretos: permanecen en User Secrets/AppData.

## Integración segura

Usar un worktree limpio basado exactamente en `01853630af3d234b9c78aa502dc2f0f46a46e3cf`:

```powershell
$Patch = 'C:\ruta\ZIP-extraido\ProviEmplea-QA-Definitivo-<commit>\Diff\QA-FINAL.diff'
git worktree add C:\ruta\proviemplea-validacion 01853630af3d234b9c78aa502dc2f0f46a46e3cf
Set-Location C:\ruta\proviemplea-validacion
git apply --check $Patch
git apply $Patch
```

`git apply --check` debe terminar sin salida y con código 0. No aplicar el diff sobre otra base sin revisar conflictos y diferencias funcionales.

## Compilación y regresión

En la terminal de la aplicación, seleccionar el AppData de Recovery, compilar y usar el arranque comprobado sin perfil de lanzamiento:

```powershell
$env:APPDATA = 'C:\ruta\Ronda03-Recovery\appdata'
dotnet restore .\ProviEmplea.slnx
dotnet build .\ProviEmplea.slnx --no-restore
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run --project .\src\ProviEmplea.Web\ProviEmplea.Web.csproj --no-build --no-launch-profile -- --urls http://127.0.0.1:5087
```

En otra terminal de pruebas, definir el mismo AppData, las variables `PROVIEMPLEA_QA_*` de las cuentas ficticias locales y la URL comprobada. No registrar sus valores:

```powershell
$env:APPDATA = 'C:\ruta\Ronda03-Recovery\appdata'
$env:PROVIEMPLEA_BASE_URL = 'http://127.0.0.1:5087'
dotnet test .\tests\ProviEmplea.UnitTests\ProviEmplea.UnitTests.csproj --no-build
dotnet test .\tests\ProviEmplea.IntegrationTests\ProviEmplea.IntegrationTests.csproj --no-build
dotnet list .\ProviEmplea.slnx package --vulnerable --include-transitive
```

Las funcionales comparten una aplicación, Oracle y una IP. Ejecutar cada flujo nuevo por separado y reiniciar la aplicación entre comandos para restablecer el limitador en memoria:

```powershell
dotnet test .\tests\ProviEmplea.FunctionalTests\ProviEmplea.FunctionalTests.csproj --no-build --filter "FullyQualifiedName~Talent_RegistrationApprovalAndResumeLifecycle_WorkEndToEnd"
dotnet test .\tests\ProviEmplea.FunctionalTests\ProviEmplea.FunctionalTests.csproj --no-build --filter "FullyQualifiedName~Company_RegistrationPendingApprovalAndNewLogin_WorkEndToEnd"
dotnet test .\tests\ProviEmplea.FunctionalTests\ProviEmplea.FunctionalTests.csproj --no-build --filter "FullyQualifiedName~AdministratorCreation_ValidatesRequiredFieldsAndDuplicateEmail"
dotnet test .\tests\ProviEmplea.FunctionalTests\ProviEmplea.FunctionalTests.csproj --no-build --filter "FullyQualifiedName~CompanyRejection_RequiresReasonAndPersistsHistory"
dotnet test .\tests\ProviEmplea.FunctionalTests\ProviEmplea.FunctionalTests.csproj --no-build --filter "FullyQualifiedName!~EndToEndWorkflowTests"
```

La ejecución agrupada de los cuatro flujos nuevos puede consumir las 10 solicitudes GET/POST de login por IP y no representa la evidencia definitiva.

## Diferencias visuales intencionales

- El directorio de funcionarios muestra la confirmación de alta ya emitida por el flujo.
- No hay cambios CSS o JavaScript.
- No hay rutas, botones, menús ni navegación eliminados o sustituidos.

## Pendientes

- Confirmación OMIL del plazo exacto de antigüedad máxima del certificado.
- Decisión sobre retirar o mantener la opción futura de obtención directa mediante Municipalidad.
- Decisiones institucionales y alcances por confirmar registrados en la matriz.
- Reproducción del traspaso por un segundo integrante para cerrar CP-063.
