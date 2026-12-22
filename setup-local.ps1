#requires -Version 5.1
[CmdletBinding()]
param(
    [string]$ContainerName = "ipss-oracle19c",
    [string]$OracleServiceName = "ORCLCDB",
    [ValidateRange(60, 3600)]
    [int]$StartupTimeoutSeconds = 900,
    [switch]$SkipTestAccounts,
    [switch]$RepairCommunes,
    [switch]$RepairCompanyCatalog
)

$ErrorActionPreference = "Stop"
# Contrato único: el contenedor incluido (docker-compose.oracle.yml) solo expone ORCLCDB, y
# SQL*Plus local (/ as sysdba) y la cadena de conexión de la aplicación usan este mismo valor.
$script:SupportedOracleService = "ORCLCDB"
$repositoryRoot = $PSScriptRoot
$schemaDirectory = Join-Path $repositoryRoot "src\ProviEmplea.Web\Data\Schema"
$webProject = Join-Path $repositoryRoot "src\ProviEmplea.Web\ProviEmplea.Web.csproj"
$composeFile = Join-Path $repositoryRoot "docker-compose.oracle.yml"
$envFile = Join-Path $repositoryRoot ".env"

function Assert-Command {
    param([Parameter(Mandatory)][string]$Name)

    if (-not (Get-Command $Name -ErrorAction SilentlyContinue)) {
        throw "No se encontró '$Name'. Instala la herramienta requerida y vuelve a ejecutar el instalador."
    }
}

# Oracle 19c rechaza en CREATE/ALTER USER ... IDENTIFIED BY valores de más de 30 caracteres
# (ORA-00972), con o sin comillas. Se generan 24 caracteres ASCII alfanuméricos que siempre
# incluyen mayúscula, minúscula y dígito, y comienzan con una letra.
$script:OraclePasswordLength = 24

function New-RandomPassword {
    $alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789".ToCharArray()
    $random = [System.Security.Cryptography.RandomNumberGenerator]::Create()
    $buffer = New-Object byte[] 1
    try {
        while ($true) {
            $characters = New-Object System.Collections.Generic.List[char]
            while ($characters.Count -lt $script:OraclePasswordLength) {
                $random.GetBytes($buffer)
                # Descarta valores que introducirían sesgo en el módulo.
                if ($buffer[0] -ge 248) { continue }
                $characters.Add($alphabet[[int]$buffer[0] % $alphabet.Length])
            }
            $candidate = -join $characters
            if ($candidate -cmatch "^[A-Za-z]" -and $candidate -cmatch "[a-z]" -and
                $candidate -cmatch "[A-Z]" -and $candidate -match "[0-9]") {
                return $candidate
            }
        }
    }
    finally {
        $random.Dispose()
        [Array]::Clear($buffer, 0, $buffer.Length)
    }
}

function Ensure-LocalOracleEnvironmentFile {
    $existingContents = ""
    $shouldGeneratePassword = $true
    if (Test-Path $envFile) {
        $existingContents = Get-Content -LiteralPath $envFile -Raw
        if ($existingContents -match "(?m)^ORACLE_PWD\s*=\s*(.+?)\s*$") {
            $existingPassword = $Matches[1].Trim()
            $shouldGeneratePassword = [string]::IsNullOrWhiteSpace($existingPassword) -or
                $existingPassword -in @("ChangeMeLocal123!", "ProviLocal123!", "CAMBIAR_POR_UNA_CONTRASENA_SEGURA")
        }
    }

    if (-not $shouldGeneratePassword) {
        return
    }

    $password = New-RandomPassword
    if ($existingContents -match "(?m)^ORACLE_PWD\s*=.*$") {
        $existingContents = [regex]::Replace(
            $existingContents,
            "(?m)^ORACLE_PWD\s*=.*$",
            "ORACLE_PWD=$password")
    }
    elseif ([string]::IsNullOrWhiteSpace($existingContents)) {
        $existingContents = "ORACLE_PWD=$password`n"
    }
    else {
        $existingContents = $existingContents.TrimEnd() + "`nORACLE_PWD=$password`n"
    }

    $encoding = New-Object System.Text.UTF8Encoding($false)
    [System.IO.File]::WriteAllText($envFile, $existingContents, $encoding)
    Write-Host "Se generó o reemplazó la contraseña de Oracle en .env. El archivo está excluido de Git."
}

function Get-ContainerState {
    $state = & docker inspect --format "{{.State.Status}}" $ContainerName 2>$null
    if ($LASTEXITCODE -ne 0) {
        return $null
    }

    return ($state | Out-String).Trim()
}

function Test-OracleDatabaseCreationComplete {
    $logs = (& cmd.exe /d /c "docker logs $ContainerName 2>nul" | Out-String)
    return $LASTEXITCODE -eq 0 -and $logs.Contains("DATABASE IS READY TO USE!")
}

function Ensure-OracleContainer {
    $state = Get-ContainerState
    if (-not $state) {
        if ($ContainerName -ne "ipss-oracle19c") {
            throw "La creación automática solo admite ContainerName=ipss-oracle19c. Crea primero el contenedor personalizado o usa el nombre predeterminado."
        }
        Ensure-LocalOracleEnvironmentFile
        Write-Host "No existe el contenedor '$ContainerName'; iniciando Oracle con Docker Compose..."
        & docker compose --env-file $envFile -f $composeFile up -d
        if ($LASTEXITCODE -ne 0) {
            throw "Docker Compose no pudo iniciar Oracle."
        }
    }
    elseif ($state -ne "running") {
        Write-Host "Iniciando el contenedor Oracle existente..."
        & docker start $ContainerName
        if ($LASTEXITCODE -ne 0) {
            throw "No fue posible iniciar el contenedor '$ContainerName'."
        }
    }
    else {
        Write-Host "El contenedor Oracle ya está iniciado."
    }

    $deadline = [DateTime]::UtcNow.AddSeconds($StartupTimeoutSeconds)
    do {
        $health = & docker inspect --format "{{if .State.Health}}{{.State.Health.Status}}{{else}}{{.State.Status}}{{end}}" $ContainerName 2>$null
        if ($LASTEXITCODE -eq 0) {
            $healthStatus = ($health | Out-String).Trim()
            if ($healthStatus -eq "healthy" -and (Test-OracleDatabaseCreationComplete)) {
                Write-Host "Oracle está saludable y DBCA terminó."
                return
            }
            if ($healthStatus -eq "unhealthy" -or $healthStatus -eq "exited" -or $healthStatus -eq "dead") {
                throw "El contenedor Oracle reportó estado '$healthStatus'. Revisa 'docker logs $ContainerName'."
            }
        }

        if ([DateTime]::UtcNow -ge $deadline) {
            throw "Oracle no quedó saludable en $StartupTimeoutSeconds segundos. Revisa 'docker logs $ContainerName'."
        }
        Start-Sleep -Seconds 5
    } while ($true)
}

function Invoke-OracleSql {
    param(
        [Parameter(Mandatory)][string]$Sql,
        [Parameter(Mandatory)][string]$Description
    )

    $startInfo = New-Object System.Diagnostics.ProcessStartInfo
    $startInfo.FileName = "docker"
    $startInfo.Arguments = "exec -i $ContainerName bash -lc `"set -o pipefail; export NLS_LANG=AMERICAN_AMERICA.AL32UTF8; export ORACLE_SID=$script:SupportedOracleService; export ORACLE_HOME=/opt/oracle/product/19c/dbhome_1; export PATH=`$ORACLE_HOME/bin:`$PATH; sed '1s/^\xEF\xBB\xBF//' | sqlplus -s / as sysdba`""
    $startInfo.UseShellExecute = $false
    $startInfo.RedirectStandardInput = $true
    $startInfo.RedirectStandardOutput = $true
    $startInfo.RedirectStandardError = $true
    $startInfo.CreateNoWindow = $true
    # StandardInputEncoding no existe en Windows PowerShell 5.1 (.NET Framework); la entrada se
    # escribe como bytes UTF-8 sobre BaseStream para que funcione igual en 5.1 y en 7.
    $startInfo.StandardOutputEncoding = [System.Text.Encoding]::UTF8
    $startInfo.StandardErrorEncoding = [System.Text.Encoding]::UTF8

    $process = New-Object System.Diagnostics.Process
    $process.StartInfo = $startInfo
    if (-not $process.Start()) {
        throw "No fue posible iniciar Docker para $Description."
    }

    $stdoutTask = $process.StandardOutput.ReadToEndAsync()
    $stderrTask = $process.StandardError.ReadToEndAsync()
    $payload = "WHENEVER SQLERROR EXIT SQL.SQLCODE ROLLBACK;`nSET DEFINE OFF`n$Sql`nEXIT`n" -replace "`r`n", "`n"
    $payloadBytes = (New-Object System.Text.UTF8Encoding($false)).GetBytes($payload)
    $stdin = $process.StandardInput.BaseStream
    $stdin.Write($payloadBytes, 0, $payloadBytes.Length)
    $stdin.Flush()
    $stdin.Close()
    $process.WaitForExit()
    $stdout = $stdoutTask.GetAwaiter().GetResult()
    $stderr = $stderrTask.GetAwaiter().GetResult()
    $exitCode = $process.ExitCode
    $process.Dispose()

    if ($exitCode -ne 0 -or $stdout -match "(?m)^\s*(ORA|SP2)-\d+") {
        $details = ($stdout + [Environment]::NewLine + $stderr).Trim()
        throw "$Description falló (código $exitCode). No se continuó con el resto. $details"
    }

    return $stdout
}

function Get-UserSecrets {
    [xml]$project = Get-Content -LiteralPath $webProject -Raw
    $secretsId = $project.Project.PropertyGroup.UserSecretsId |
        Where-Object { -not [string]::IsNullOrWhiteSpace($_) } |
        Select-Object -First 1
    if (-not $secretsId) {
        throw "No se encontró UserSecretsId en el proyecto Web."
    }

    $secretsPath = Join-Path $env:APPDATA "Microsoft\UserSecrets\$secretsId\secrets.json"
    $secrets = [PSCustomObject]@{}
    if (Test-Path $secretsPath) {
        try {
            $loaded = Get-Content -LiteralPath $secretsPath -Raw | ConvertFrom-Json
            if ($loaded) {
                $secrets = $loaded
            }
        }
        catch {
            throw "No fue posible leer el archivo local de User Secrets. Revisa el JSON en '$secretsPath'."
        }
    }

    $secrets = @{
        Path = $secretsPath
        Values = $secrets
    }
    $legacyProperties = @($secrets["Values"].PSObject.Properties | Where-Object { $_.Name.Contains(":") })
    foreach ($property in $legacyProperties) {
        Set-SecretValue -Secrets $secrets -Name $property.Name -Value ([string]$property.Value)
    }
    if ($legacyProperties.Count -gt 0) {
        Save-UserSecrets -Secrets $secrets -Name $legacyProperties[0].Name -Value ([string]$legacyProperties[0].Value)
    }
    return $secrets
}

function Get-SecretValue {
    param(
        [Parameter(Mandatory)]$Secrets,
        [Parameter(Mandatory)][string]$Name
    )

    $current = $Secrets["Values"]
    $legacyProperty = $current.PSObject.Properties[$Name]
    if ($legacyProperty) {
        return [string]$legacyProperty.Value
    }
    foreach ($segment in $Name.Split(":")) {
        if ($null -eq $current) {
            return $null
        }
        $property = $current.PSObject.Properties[$segment]
        if (-not $property) {
            return $null
        }
        $current = $property.Value
    }
    if ($null -eq $current) { return $null }
    return [string]$current
}

function Set-SecretValue {
    param(
        [Parameter(Mandatory)]$Secrets,
        [Parameter(Mandatory)][string]$Name,
        [Parameter(Mandatory)][string]$Value
    )

    $segments = $Name.Split(":")
    $current = $Secrets["Values"]
    for ($index = 0; $index -lt $segments.Length - 1; $index++) {
        $property = $current.PSObject.Properties[$segments[$index]]
        if (-not $property -or $null -eq $property.Value) {
            $child = [PSCustomObject]@{}
            $current | Add-Member -MemberType NoteProperty -Name $segments[$index] -Value $child -Force
            $current = $child
        }
        else {
            $current = $property.Value
        }
    }

    $current | Add-Member -MemberType NoteProperty -Name $segments[-1] -Value $Value -Force
    [void]$Secrets["Values"].PSObject.Properties.Remove($Name)
}

function Save-UserSecrets {
    param(
        [Parameter(Mandatory)]$Secrets,
        [Parameter(Mandatory)][string]$Name,
        [Parameter(Mandatory)][string]$Value
    )

    Set-SecretValue -Secrets $Secrets -Name $Name -Value $Value
    $secretsPath = $Secrets["Path"]
    $directory = Split-Path -Parent $secretsPath
    [System.IO.Directory]::CreateDirectory($directory) | Out-Null
    $temporaryPath = "$secretsPath.tmp"
    $json = $Secrets["Values"] | ConvertTo-Json -Depth 20
    $encoding = New-Object System.Text.UTF8Encoding($false)
    [System.IO.File]::WriteAllText($temporaryPath, $json + [Environment]::NewLine, $encoding)

    if (Test-Path $secretsPath) {
        $backupPath = "$secretsPath.$([Guid]::NewGuid().ToString('N')).bak"
        try {
            [System.IO.File]::Replace($temporaryPath, $secretsPath, $backupPath)
        }
        finally {
            if (Test-Path $backupPath) {
                Remove-Item -LiteralPath $backupPath
            }
        }
    }
    else {
        [System.IO.File]::Move($temporaryPath, $secretsPath)
    }
}

function Get-ExpectedSchemaTables {
    $creationScripts = @(
        "001-authentication.sql",
        "002-talent-selection.sql",
        "003-talent-birth-date.sql",
        "004-full-model.sql",
        "013-company-validation-flow.sql",
        "020-review-case-assignment.sql"
    )
    $tableNames = foreach ($scriptName in $creationScripts) {
        $path = Join-Path $schemaDirectory $scriptName
        if (-not (Test-Path $path)) {
            throw "Falta el script requerido '$path'."
        }
        foreach ($match in [regex]::Matches(
                (Get-Content -LiteralPath $path -Raw),
                "(?im)^\s*CREATE\s+TABLE\s+([A-Z][A-Z0-9_]*)")) {
            $match.Groups[1].Value.ToUpperInvariant()
        }
    }
    return @($tableNames | Sort-Object -Unique)
}

function Get-OracleInventory {
    param([Parameter(Mandatory)][string[]]$ExpectedTables)

    $tableList = ($ExpectedTables | ForEach-Object { "'$_'" }) -join ","
    $sql = @"
SET HEADING OFF FEEDBACK OFF PAGESIZE 0 VERIFY OFF ECHO OFF
SELECT 'OWNER_EXISTS=' || COUNT(*) FROM DBA_USERS WHERE USERNAME = 'PROVIEMPLEA_DDL';
SELECT 'RUNTIME_EXISTS=' || COUNT(*) FROM DBA_USERS WHERE USERNAME = 'PROVIEMPLEA';
SELECT 'TABLES_FOUND=' || COUNT(*) FROM ALL_TABLES WHERE OWNER = 'PROVIEMPLEA_DDL' AND TABLE_NAME IN ($tableList);
"@
    $output = Invoke-OracleSql -Sql $sql -Description "inventario Oracle"
    $values = @{}
    foreach ($line in ($output -split "`r?`n")) {
        if ($line -match "^\s*(OWNER_EXISTS|RUNTIME_EXISTS|TABLES_FOUND)=(\d+)\s*$") {
            $values[$Matches[1]] = [int]$Matches[2]
        }
    }
    foreach ($name in @("OWNER_EXISTS", "RUNTIME_EXISTS", "TABLES_FOUND")) {
        if (-not $values.ContainsKey($name)) {
            throw "No se pudo interpretar el inventario de Oracle. Salida: $output"
        }
    }
    return $values
}

function Ensure-DatabaseUsers {
    param(
        [Parameter(Mandatory)]$Inventory,
        [Parameter(Mandatory)]$Secrets
    )

    $statements = [System.Collections.Generic.List[string]]::new()
    $ownerPassword = Get-SecretValue -Secrets $Secrets -Name "Oracle:SchemaOwnerPassword"
    $ownerPasswordToSave = $null
    if ($Inventory.OWNER_EXISTS -eq 0) {
        $ownerPassword = New-RandomPassword
        $statements.Add("CREATE USER PROVIEMPLEA_DDL IDENTIFIED BY $ownerPassword DEFAULT TABLESPACE USERS TEMPORARY TABLESPACE TEMP QUOTA UNLIMITED ON USERS;")
        $statements.Add("GRANT CREATE SESSION, CREATE TABLE, CREATE SEQUENCE, CREATE VIEW TO PROVIEMPLEA_DDL;")
        $ownerPasswordToSave = $ownerPassword
        Write-Host "Se creó el esquema propietario PROVIEMPLEA_DDL con una contraseña aleatoria guardada en User Secrets."
    }

    $connectionString = Get-SecretValue -Secrets $Secrets -Name "ConnectionStrings:Oracle"
    $runtimeUserExists = $Inventory.RUNTIME_EXISTS -eq 1
    $configuredRuntimeUser = $null
    if (-not [string]::IsNullOrWhiteSpace($connectionString)) {
        try {
            $parsedConnection = New-Object System.Data.Common.DbConnectionStringBuilder
            $parsedConnection.set_ConnectionString($connectionString)
        }
        catch {
            throw "ConnectionStrings:Oracle no es una cadena de conexión válida. Corrige el secreto local antes de continuar."
        }

        if (([regex]::Matches($connectionString, "(?i)(?:^|;)\s*Server\s*=")).Count -ne 1 -or
            ([regex]::Matches($connectionString, "(?i)(?:^|;)\s*Port\s*=")).Count -ne 1 -or
            ([regex]::Matches($connectionString, "(?i)(?:^|;)\s*(?:User\s*Id|UID)\s*=")).Count -ne 1 -or
            ([regex]::Matches($connectionString, "(?i)(?:^|;)\s*Service\s+Name\s*=")).Count -ne 1 -or
            ([regex]::Matches($connectionString, "(?i)(?:^|;)\s*Direct\s*=")).Count -ne 1) {
            throw "ConnectionStrings:Oracle debe contener una sola definición de Server, Port, User Id/UID, Service Name y Direct."
        }
        if ($parsedConnection.ContainsKey("Data Source") -or $parsedConnection.ContainsKey("SID")) {
            throw "ConnectionStrings:Oracle contiene parámetros de destino contradictorios. Usa solo Server, Port y Service Name."
        }

        $configuredRuntimeUser = if ($parsedConnection.ContainsKey("User Id")) {
            ([string]$parsedConnection["User Id"]).Trim()
        }
        else {
            ([string]$parsedConnection["UID"]).Trim()
        }
        if ($configuredRuntimeUser -ine "PROVIEMPLEA") {
            throw "ConnectionStrings:Oracle apunta a otro usuario que PROVIEMPLEA; el instalador local no lo modificará."
        }
        if (([string]$parsedConnection["Server"]).Trim() -notin @("localhost", "127.0.0.1")) {
            throw "ConnectionStrings:Oracle no apunta al servidor Oracle local esperado. Corrige el secreto local antes de continuar."
        }
        if (([string]$parsedConnection["Port"]).Trim() -ne "1521") {
            throw "ConnectionStrings:Oracle no apunta al puerto Oracle local esperado. Corrige el secreto local antes de continuar."
        }
        if (([string]$parsedConnection["Service Name"]).Trim() -ine $script:SupportedOracleService) {
            throw "ConnectionStrings:Oracle no apunta al servicio Oracle local esperado. Corrige el secreto local antes de continuar."
        }
        if (([string]$parsedConnection["Direct"]).Trim() -ine "True") {
            throw "ConnectionStrings:Oracle debe usar Direct=True para el destino local."
        }
    }

    $runtimePassword = $null
    $connectionStringToSave = $null
    if (-not $connectionString -or -not $runtimeUserExists) {
        $runtimePassword = New-RandomPassword
        if ($runtimeUserExists) {
            $statements.Add("ALTER USER PROVIEMPLEA IDENTIFIED BY $runtimePassword;")
            Write-Host "Se actualizará la contraseña del usuario runtime local, porque el secreto de conexión no está configurado."
        }
        else {
            $statements.Add("CREATE USER PROVIEMPLEA IDENTIFIED BY $runtimePassword DEFAULT TABLESPACE USERS TEMPORARY TABLESPACE TEMP;")
            $statements.Add("GRANT CREATE SESSION TO PROVIEMPLEA;")
            Write-Host "Se creó el usuario runtime PROVIEMPLEA con privilegios mínimos."
        }
        $connectionString = "Server=localhost;Port=1521;User Id=PROVIEMPLEA;Password=$runtimePassword;Service Name=$OracleServiceName;Direct=True"
        $connectionStringToSave = $connectionString
    }

    if ($statements.Count -gt 0) {
        $sql = "SET ECHO OFF`n" + ($statements -join "`n")
        [void](Invoke-OracleSql -Sql $sql -Description "creación de los usuarios Oracle locales")
    }

    if ($ownerPasswordToSave) {
        Save-UserSecrets -Secrets $Secrets -Name "Oracle:SchemaOwnerPassword" -Value $ownerPasswordToSave
    }
    if ($connectionStringToSave) {
        Save-UserSecrets -Secrets $Secrets -Name "ConnectionStrings:Oracle" -Value $connectionStringToSave
    }

    if (-not $connectionString) {
        throw "No fue posible preparar ConnectionStrings:Oracle en User Secrets."
    }
}

function Invoke-SchemaScript {
    param(
        [Parameter(Mandatory)][string]$Name,
        [switch]$SetDdlSchema
    )

    $path = Join-Path $schemaDirectory $Name
    if (-not (Test-Path $path)) {
        throw "Falta el script '$path'."
    }

    $prefix = if ($SetDdlSchema) { "ALTER SESSION SET CURRENT_SCHEMA = PROVIEMPLEA_DDL;`n" } else { "" }
    $sql = "PROMPT Aplicando $Name`n$prefix" + (Get-Content -LiteralPath $path -Raw)
    [void](Invoke-OracleSql -Sql $sql -Description "aplicación de $Name")
    Write-Host "Aplicado: $Name"
}

Assert-Command -Name "docker"
if ($ContainerName -notmatch "^[A-Za-z0-9_.-]+$") {
    throw "ContainerName solo puede contener letras, números, punto, guion y guion bajo."
}
if ($OracleServiceName -ine $script:SupportedOracleService) {
    throw "El instalador local solo admite el servicio '$($script:SupportedOracleService)' (el del contenedor incluido). Valor recibido: '$OracleServiceName'."
}
$OracleServiceName = $script:SupportedOracleService
if (-not (Test-Path $composeFile) -or -not (Test-Path $webProject)) {
    throw "Ejecuta setup-local.ps1 desde el repositorio ProviEmplea."
}

& docker info *> $null
if ($LASTEXITCODE -ne 0) {
    throw "Docker no está disponible. Inicia Docker Desktop e inténtalo nuevamente."
}

Ensure-OracleContainer
$expectedTables = Get-ExpectedSchemaTables
$secrets = Get-UserSecrets
$inventory = Get-OracleInventory -ExpectedTables $expectedTables

if ($inventory.TABLES_FOUND -eq 0) {
    Write-Host "Esquema Oracle vacío; se aplicarán los scripts de creación en orden."
    Ensure-DatabaseUsers -Inventory $inventory -Secrets $secrets
    foreach ($scriptName in @(
            "001-authentication.sql",
            "002-talent-selection.sql",
            "003-talent-birth-date.sql",
            "004-full-model.sql",
            "013-company-validation-flow.sql",
            "014-seed-communes.sql",
            "020-review-case-assignment.sql"
        )) {
        Invoke-SchemaScript -Name $scriptName -SetDdlSchema
    }
}
elseif ($inventory.TABLES_FOUND -eq $expectedTables.Count) {
    Write-Host "El esquema Oracle ya está completo; se omitirán las migraciones de ejecución única."
    Ensure-DatabaseUsers -Inventory $inventory -Secrets $secrets
    Invoke-SchemaScript -Name "014-seed-communes.sql" -SetDdlSchema
}
elseif ($inventory.TABLES_FOUND -eq ($expectedTables.Count - 1)) {
    $previousSchemaTables = @($expectedTables | Where-Object { $_ -ne "HISTORIAL_ASIGNACION_REVISION" })
    $previousInventory = Get-OracleInventory -ExpectedTables $previousSchemaTables
    if ($previousInventory.TABLES_FOUND -ne $previousSchemaTables.Count) {
        throw "Esquema parcial detectado ($($inventory.TABLES_FOUND) de $($expectedTables.Count) tablas requeridas). No se ejecutó ningún script de creación; revisa el estado Oracle antes de continuar."
    }

    Write-Host "Esquema existente detectado; se aplicará la migración de asignación de casos."
    Ensure-DatabaseUsers -Inventory $inventory -Secrets $secrets
    Invoke-SchemaScript -Name "020-review-case-assignment.sql" -SetDdlSchema
    Invoke-SchemaScript -Name "014-seed-communes.sql" -SetDdlSchema
}
else {
    throw "Esquema parcial detectado ($($inventory.TABLES_FOUND) de $($expectedTables.Count) tablas requeridas). No se ejecutó ningún script de creación; revisa el estado Oracle antes de continuar."
}

Invoke-SchemaScript -Name "021-talent-profile-parity.sql" -SetDdlSchema
Invoke-SchemaScript -Name "022-recruitment-request-history.sql" -SetDdlSchema
Invoke-SchemaScript -Name "023-repair-catalog-unicode.sql" -SetDdlSchema
Invoke-SchemaScript -Name "024-talent-resume-document-type.sql" -SetDdlSchema
Invoke-SchemaScript -Name "025-login-lockout.sql" -SetDdlSchema


if ($RepairCommunes) {
    Invoke-SchemaScript -Name "015-repair-commune-unicode.sql"
}
if ($RepairCompanyCatalog) {
    Invoke-SchemaScript -Name "016-repair-company-catalog-unicode.sql" -SetDdlSchema
}

Invoke-SchemaScript -Name "005-local-runtime-grants.sql"
Invoke-SchemaScript -Name "009-local-runtime-synonyms.sql"
Invoke-SchemaScript -Name "018-employee-advisor-role.sql" -SetDdlSchema

if (-not $SkipTestAccounts) {
    Invoke-SchemaScript -Name "017-local-test-accounts.sql"
    Invoke-SchemaScript -Name "019-local-advisor-account.sql"

    # Integridad de fixtures: cada membresía empresarial debe pertenecer a un usuario con rol
    # empresa y ningún funcionario puede tener el rol empresa/talento.
    $integrity = Invoke-OracleSql -Description "verificación de fixtures locales" -Sql @"
SET HEADING OFF FEEDBACK OFF PAGESIZE 0
SELECT 'FIXTURE_ROL_INVALIDO=' || (
    (SELECT COUNT(*) FROM PROVIEMPLEA_DDL.USUARIOS_EMPRESA ue
        JOIN PROVIEMPLEA_DDL.USUARIOS u ON u.ID_USUARIO = ue.ID_USUARIO
        JOIN PROVIEMPLEA_DDL.ROLES r ON r.ID_ROL = u.ID_ROL WHERE LOWER(r.NOMBRE) <> 'empresa') +
    (SELECT COUNT(*) FROM PROVIEMPLEA_DDL.FUNCIONARIOS f
        JOIN PROVIEMPLEA_DDL.USUARIOS u ON u.ID_USUARIO = f.ID_USUARIO
        JOIN PROVIEMPLEA_DDL.ROLES r ON r.ID_ROL = u.ID_ROL WHERE LOWER(r.NOMBRE) IN ('empresa', 'talento'))
) FROM DUAL;
"@
    if ($integrity -notmatch "FIXTURE_ROL_INVALIDO=0\b") {
        throw "Los fixtures locales son incoherentes (membresía empresarial o funcionario con un rol incompatible). Revisa 017 y 019."
    }
}

$finalInventory = Get-OracleInventory -ExpectedTables $expectedTables
if ($finalInventory.TABLES_FOUND -ne $expectedTables.Count) {
    throw "La verificación final no encontró todas las tablas esperadas."
}

Write-Host ""
Write-Host "Oracle local está preparado."
Write-Host "Los secretos de la aplicación se guardan en User Secrets; no se muestran en pantalla."
if (-not $SkipTestAccounts) {
    Write-Host "Se cargaron las cuentas ficticias documentadas en docs\GUIA-ENTORNO-LOCAL.md."
}
Write-Host "Inicia la aplicación con: dotnet run --project src\ProviEmplea.Web"
