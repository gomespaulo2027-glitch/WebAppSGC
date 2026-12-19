[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)][ValidateSet("Backup", "VerifyRestore")][string]$Mode,
    [string]$Instance = ".\SQLEXPRESS",
    [Parameter(Mandatory = $true)][ValidatePattern('^[A-Za-z0-9_]{1,64}$')][string]$Database,
    [Parameter(Mandatory = $true)][string]$BackupFile,
    [ValidatePattern('^[A-Za-z0-9_]{1,64}$')][string]$VerifyDatabase = "WebAppSGC_RestoreVerification",
    [System.Management.Automation.PSCredential]$SqlCredential,
    [switch]$TrustServerCertificate
)
$ErrorActionPreference = "Stop"
Import-Module SqlServer -ErrorAction Stop

if (-not [IO.Path]::IsPathRooted($BackupFile)) {
    throw "BackupFile tem de ser um caminho absoluto no sistema de ficheiros do servidor SQL."
}
if ($Mode -eq "VerifyRestore" -and $Database -eq $VerifyDatabase) {
    throw "A base de verificação tem de ter um nome diferente da base de origem."
}

$connection = [Microsoft.SqlServer.Management.Common.ServerConnection]::new()
$connection.ServerInstance = $Instance
$connection.LoginSecure = ($null -eq $SqlCredential)
$connection.TrustServerCertificate = [bool]$TrustServerCertificate
if ($SqlCredential) {
    $connection.Login = $SqlCredential.UserName
    $connection.SecurePassword = $SqlCredential.Password
}
$server = [Microsoft.SqlServer.Management.Smo.Server]::new($connection)

if (-not $server.Databases.Contains($Database)) {
    throw "A base de dados '$Database' não existe na instância '$Instance'."
}

if ($Mode -eq "Backup") {
    $backup = [Microsoft.SqlServer.Management.Smo.Backup]::new()
    $backup.Action = [Microsoft.SqlServer.Management.Smo.BackupActionType]::Database
    $backup.Database = $Database
    $backup.Initialize = $true
    $backup.Checksum = $true
    $backup.Devices.AddDevice($BackupFile, [Microsoft.SqlServer.Management.Smo.DeviceType]::File)
    $backup.SqlBackup($server)
    Write-Host "Backup concluído: $BackupFile"
    exit 0
}

if ($server.Databases.Contains($VerifyDatabase)) {
    throw "A base de verificação '$VerifyDatabase' já existe. Escolha outro nome; o script não a apaga."
}

$escapedBackup = $BackupFile.Replace("'", "''")
$server.ConnectionContext.ExecuteNonQuery("RESTORE VERIFYONLY FROM DISK = N'$escapedBackup' WITH CHECKSUM;")

$restore = [Microsoft.SqlServer.Management.Smo.Restore]::new()
$restore.Action = [Microsoft.SqlServer.Management.Smo.RestoreActionType]::Database
$restore.Database = $VerifyDatabase
$restore.ReplaceDatabase = $false
$restore.Devices.AddDevice($BackupFile, [Microsoft.SqlServer.Management.Smo.DeviceType]::File)

$files = $restore.ReadFileList($server)
$dataDirectory = $server.Settings.DefaultFile
$logDirectory = $server.Settings.DefaultLog
if ([string]::IsNullOrWhiteSpace($dataDirectory) -or [string]::IsNullOrWhiteSpace($logDirectory)) {
    throw "Configure os directórios de dados e log predefinidos do SQL Server."
}

$uniqueSuffix = [Guid]::NewGuid().ToString("N")
foreach ($file in $files) {
    $safeName = $file.LogicalName -replace '[^A-Za-z0-9_-]', '_'
    $extension = [IO.Path]::GetExtension($file.PhysicalName)
    $targetDirectory = if ($file.Type -eq "L") { $logDirectory } else { $dataDirectory }
    $targetPath = Join-Path $targetDirectory "$VerifyDatabase-$safeName-$uniqueSuffix$extension"
    $relocation = [Microsoft.SqlServer.Management.Smo.RelocateFile]::new($file.LogicalName, $targetPath)
    $restore.RelocateFiles.Add($relocation)
}

try {
    $restore.SqlRestore($server)
    $server.ConnectionContext.ExecuteNonQuery("DBCC CHECKDB (N'$VerifyDatabase') WITH NO_INFOMSGS;")
    Write-Host "Restauro de verificação e DBCC CHECKDB concluídos para '$VerifyDatabase'."
}
finally {
    if ($server.Databases.Contains($VerifyDatabase)) {
        $server.ConnectionContext.ExecuteNonQuery("ALTER DATABASE [$VerifyDatabase] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [$VerifyDatabase];")
    }
}
