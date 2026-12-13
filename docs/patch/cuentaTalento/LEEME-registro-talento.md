# Adelanto: registro de talento en dos pasos

Implementa el mockup aprobado (Paso 1, Paso 2 y confirmación) sobre `main` (commit `e383dc1`).
Compila sin errores y se probó el flujo completo en local. **No se probó contra Oracle**: ver "Pruebas" más abajo.

## Cómo aplicarlo

```powershell
git checkout main
git pull
git checkout -b feature/registro-talento
git am registro-talento-dos-pasos.patch
dotnet build ProviEmplea.slnx
```

El patch trae 3 commits independientes:

1. `fix: autenticar antes de validar antiforgery`. Es necesario para todo lo demás. En `Program.cs`, el middleware antiforgery corría antes de `UseAuthentication()`, así que **todo POST de Razor con sesión iniciada respondía 400**. Afecta a todas las áreas protegidas, no solo al registro.
2. `fix: validar solo el formulario enviado en Mi perfil de talento`. La página tiene dos formularios y los campos vacíos de uno invalidaban al otro. El perfil no se guardaba y no mostraba ningún error.
3. `feat: registro de talento en dos pasos`.

Los commits figuran con autor "Claude". Para dejarlos a tu nombre, después de `git am` ejecuta:

```powershell
git rebase main --exec "git commit --amend --no-edit --reset-author"
```

## Base de datos

Antes de probar con Oracle, ejecuta una sola vez `Data/Schema/003-talent-birth-date.sql`. Agrega `TALENTOS.FECHA_NACIMIENTO DATE NULL`. Es nullable para no romper los perfiles que ya existen; el registro nuevo la exige.

## Qué cambia

| Ruta | Qué hace |
|---|---|
| `/registro/talento` | Paso 1: nombres, apellidos, RUT, fecha de nacimiento, teléfono, correo y contraseña. Crea el usuario y el perfil en una transacción y deja la sesión iniciada. |
| `/registro/talento/certificado` | Paso 2: carga el certificado (PDF, JPG o PNG, máximo 5 MB). Tiene zona de arrastrar y soltar, ayuda para obtenerlo y la opción "Lo subiré más tarde", que cierra la sesión. |
| `/registro/talento/en-validacion` | Paso 3: muestra el N° de solicitud y los próximos pasos. |
| Login | Un talento que aún no está aprobado vuelve al paso 2 si no tiene certificado, o al paso 3 si ya lo subió. |

Validaciones del paso 1: RUT con dígito verificador, correo y RUT no repetidos, edad mínima (18, configurable), formato de teléfono, contraseña de al menos 8 caracteres con una mayúscula y un número, y confirmación de contraseña.

Archivos principales: `Pages/Registro/Talento*`, `Pages/Registro/_TalentoPasosAside.cshtml`, `Services/AuthService.cs` (`RegisterTalentWithIdentityAsync`), `Services/TalentDocumentService.cs` (`GetLatestProofIdAsync`), `Configuration/TalentRegistrationSettings.cs`, y el bloque `rt-` al final de `wwwroot/css/site.css`. Además, la escritura de la cookie de sesión quedó centralizada en `AuthCookie.Append/Delete` y ahora la usan el login, el logout y el registro.

## Decisiones pendientes

1. **Nombres y apellidos se guardan juntos** en `NOMBRE_COMPLETO`, porque no existen columnas separadas. Se evitó cambiar más el esquema. El modelo propuesto v0.2 los separa en `talento_identidad`.
2. **Formatos del certificado.** El mockup dice PDF, JPG y PNG, pero la HU 3 también acepta Word. Se siguió el mockup: la restricción está en la página y el servicio sigue aceptando Word.
3. **El N° de solicitud es provisorio.** Se arma como `VAL-` más 6 caracteres del id del documento, porque aún no existe una entidad de solicitud de validación con correlativo.
4. **Textos que debe confirmar la OMIL**: la antigüedad máxima del certificado, el plazo de revisión y el enlace al trámite municipal. Están en `appsettings.json`, sección `RegistroTalento`, y se cambian sin tocar código.
5. **Aviso por correo.** La pantalla de confirmación promete avisar por correo, pero la aplicación todavía no tiene un servicio de envío de correos.
6. **Acceso al panel de un talento pendiente.** El login lo redirige al flujo de registro, pero `/talento/perfil` sigue abierta si alguien escribe la URL directamente. Falta decidir si se bloquea.
7. **El API `/api/auth/register/talento` sigue con el flujo antiguo**, que pide solo correo y contraseña. Hay que alinearlo o deprecarlo.
8. **La vista Admin de talentos no muestra la fecha de nacimiento.**

## Pruebas

Se probó con una base SQLite temporal, que no forma parte del patch, recorriendo estos casos: registro completo, campos vacíos, RUT inválido, menor de edad, contraseñas distintas, correo repetido, RUT repetido, "Lo subiré más tarde" y regreso por login, archivo con formato no permitido, vista en móvil y revisión desde Admin.

Falta validar con Oracle y Devart: el guardado de `FECHA_NACIMIENTO` (está mapeada como `DateTime?` a `DATE`, igual que `FECHA_INICIO` en experiencia laboral) y la transacción del paso 1.

## Otros hallazgos, fuera de este patch

- **Perfil de empresa:** el formulario no carga los datos guardados, porque `OnGet` llama a `LoadAsync(populateInput: false)`. Además, las etiquetas muestran nombres de propiedades del código (`NombreEmpresa`, `TelefonoContacto`).
- **Rate limit:** la política `auth-write` (10 peticiones por minuto por IP) también se aplica a los GET de las páginas que la usan.
- **Dependencias:** `Microsoft.Bcl.Cryptography 10.0.2` tiene una vulnerabilidad de severidad alta (NU1903).
