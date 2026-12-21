# Continuidad QA final

## Estado de código

- Base exacta: `01853630af3d234b9c78aa502dc2f0f46a46e3cf` (`origin/main`).
- Rama/worktree: `qa/final-ronda-03` en `C:\Desarrollo\Repos\ipss-proviemplea-qa-final`.
- Estado al cierre: un commit local en `qa/final-ronda-03`; sin merge ni push.
- La evidencia de Ronda 03 permanece en `C:\Desarrollo\Repos\ipss-proviemplea-qa-ronda03`, sin cambios de esta ronda.

Contenido del commit local:

- integración de los proyectos QA funcional e integración y de las pruebas RUT/contrato;
- pruebas nuevas de currículum, marca contratado y revocación de empresa;
- correcciones QA en `Program.cs`, `setup-local.ps1`, fixtures `012`/`017` y expectativas obsoletas;
- documentación de contrato, guía local, changelog e informes finales.

## Recursos Oracle preservados

| Uso | Contenedor | Volumen | Estado al cierre |
|---|---|---|---|
| Oracle original | `ipss-oracle19c` | original existente | No modificado |
| Evidencia Ronda 03 | `ipss-oracle19c-qa-r03` | evidencia existente | No modificado |
| Regresión final | `ipss-oracle19c-recovery-r03-recovery` | `proviemplea-qa-r03-recovery-oradata` | En ejecución y saludable |
| Instalación limpia final | `ipss-oracle19c-qa-final-clean` | `proviemplea-qa-final-clean-oradata` | Detenido; preservado |

No se eliminó ningún contenedor ni volumen. Los secretos permanecen en User Secrets/AppData y no se copiaron a los informes.

## Resultado reproducible

- Build: 0 advertencias, 0 errores.
- Pruebas posteriores a la revisión precommit: 48 unitarias + 25 integración/Oracle + 5 Playwright = **78 aprobadas**, 0 fallidas, 0 omitidas.
- NuGet: sin paquetes vulnerables directos o transitivos reportados.
- Runtime usado: SDK `10.0.405`, host/NETCore/ASP.NET Core `10.0.16`. La auditoría NuGet no cubre runtimes; la estación conserva otras versiones antiguas instaladas.
- Oracle clean: `AL32UTF8`, 2 usuarios abiertos, 36 tablas, integridad de roles en cero y restricción de CV correcta.
- Instalador: clean, repetido, Recovery, heredado, reinicio y destinos incompatibles/contradictorios controlados.

Comandos de regresión, desde el worktree final y con el AppData de Recovery seleccionado:

```powershell
dotnet build ProviEmplea.slnx --no-restore
dotnet test tests/ProviEmplea.UnitTests/ProviEmplea.UnitTests.csproj --no-build
dotnet test tests/ProviEmplea.IntegrationTests/ProviEmplea.IntegrationTests.csproj --no-build
dotnet test tests/ProviEmplea.FunctionalTests/ProviEmplea.FunctionalTests.csproj --no-build
dotnet list ProviEmplea.slnx package --vulnerable --include-transitive
```

Las pruebas funcionales requieren `PROVIEMPLEA_BASE_URL` y las variables `PROVIEMPLEA_QA_*` de las cuentas ficticias documentadas; no registrar sus valores en logs o commits.

La revisión precommit confirmó que el conjunto versionado no contiene secretos, licencias, rutas de perfiles personales ni artefactos de compilación. El ZIP de entrega se genera fuera del repositorio en `C:\Desarrollo\Entregas\ProviEmplea-QA-Final-0185363.zip`.

## Próximo paso seguro

Revisar el commit local y el ZIP de entrega antes de cualquier integración. Antes de despliegue institucional, cerrar las decisiones de privacidad indirecta del CV ciego y de ciclo de vida de archivos. No reutilizar la imagen Oracle de QA como arquitectura productiva.
