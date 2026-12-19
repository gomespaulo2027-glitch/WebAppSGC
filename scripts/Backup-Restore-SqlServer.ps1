[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)][ValidateSet("Backup", "VerifyRestore")][string]$Mode,
    [string]$Instance = ".\SQLEXPRESS",
    [Parameter(Mandatory = $true)][string]$Database,
    [Parameter(Mandatory = $true)][string]$BackupFile,
    [string]$VerifyDatabase = "WebAppSGC_RestoreVerification"
)
$ErrorActionPreference = "Stop"
Import-Module SqlServer -ErrorAction Stop
$server = New-Object Microsoft.SqlServer.Management.Smo.Server($Instance)
if (-not $server.Databases.Contains($Database)) { throw "Base de dados '$Database' não existe." }

if ($Mode -eq "Backup") {
    $directory = Split-Path -Parent $BackupFile
    if (-not (Test-Path -LiteralPath $directory)) { New-Item -ItemType Directory -Path $directory -Force | Out-Null }
    $backup = New-Object Microsoft.SqlServer.Management.Smo.Backup
    $backup.Action = [Microsoft.SqlServer.Management.Smo.BackupActionType]::Database
    $backup.Database = $Database
    $backup.Initialize = $true
    $backup.Checksum = $true
    $backup.Devices.AddDevice($BackupFile, [Microsoft.SqlServer.Management.Smo.DeviceType]::File)
    $backup.SqlBackup($server)
    Write-Host "Backup concluído: $BackupFile"
    exit 0
}

if ($server.Databases.Contains($VerifyDatabase)) { throw "Base de verificação '$VerifyDatabase' já existe. Escolha outro nome; não será apagada." }
$escapedBackup = $BackupFile.Replace("'", "''")
Invoke-Sqlcmd -ServerInstance $Instance -Database master -AbortOnError -Query "RESTORE VERIFYONLY FROM DISK = N'$escapedBackup' WITH CHECKSUM;"
$restore = New-Object Microsoft.SqlServer.Management.Smo.Restore
$restore.Action = [Microsoft.SqlServer.Management.Smo.RestoreActionType]::Database
$restore.Database = $VerifyDatabase
$restore.ReplaceDatabase = $false
$restore.Devices.AddDevice($BackupFile, [Microsoft.SqlServer.Management.Smo.DeviceType]::File)
$files = $restore.ReadFileList($server)
$dataDirectory = $server.Settings.DefaultFile
$logDirectory = $server.Settings.DefaultLog
if ([string]::IsNullOrWhiteSpace($dataDirectory) -or [string]::IsNullOrWhiteSpace($logDirectory)) { throw "Configure os directórios de dados e log predefinidos do SQL Server." }
foreach ($file in $files) {
    $safeName = $file.LogicalName -replace '[^A-Za-z0-9_-]', '_'
    $extension = [IO.Path]::GetExtension($file.PhysicalName)
    $targetDirectory = if ($file.Type -eq "L") { $logDirectory } else { $dataDirectory }
    $targetPath = Join-Path $targetDirectory "$VerifyDatabase-$safeName$extension"
    $relocation = New-Object Microsoft.SqlServer.Management.Smo.RelocateFile($file.LogicalName, $targetPath)
    $restore.RelocateFiles.Add($relocation)
}
try {
    $restore.SqlRestore($server)
    $escapedDb = $VerifyDatabase.Replace("]", "]]")
    Invoke-Sqlcmd -ServerInstance $Instance -Database master -AbortOnError -Query "DBCC CHECKDB (N'$escapedDb') WITH NO_INFOMSGS;"
    Write-Host "Restauro de verificação e DBCC CHECKDB concluídos para '$VerifyDatabase'."
}
finally {
    if ($server.Databases.Contains($VerifyDatabase)) {
        $server.KillAllProcesses($VerifyDatabase)
        $server.Databases[$VerifyDatabase].Drop()
    }
}
