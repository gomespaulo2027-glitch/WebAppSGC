[CmdletBinding()]
param([Parameter(Mandatory = $true)][string]$InstallDir, [string]$ServiceName = "WebAppSGC")
$ErrorActionPreference = "Stop"
$exe = Join-Path $InstallDir "SCG.UI.Web.exe"
if (-not (Test-Path -LiteralPath $exe)) { throw "Executável não encontrado: $exe" }
if (-not ([Security.Principal.WindowsPrincipal] [Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)) { throw "Execute o instalador como Administrador." }
$existing = Get-Service -Name $ServiceName -ErrorAction SilentlyContinue
if ($existing) {
    if ($existing.Status -ne "Stopped") { Stop-Service -Name $ServiceName -Force }
    & sc.exe delete $ServiceName | Out-Null
    Start-Sleep -Seconds 2
}
$binaryPath = '"' + $exe + '"'
& sc.exe create $ServiceName binPath= $binaryPath start= auto obj= "NT AUTHORITY\LocalService" DisplayName= "WebAppSGC"
if ($LASTEXITCODE -ne 0) { throw "Falha ao criar serviço Windows (sc.exe: $LASTEXITCODE)." }
& sc.exe description $ServiceName "Serviço local da aplicação WebAppSGC."
if ($LASTEXITCODE -ne 0) { throw "Falha ao configurar a descrição do serviço." }
& sc.exe failure $ServiceName reset= 86400 actions= restart/5000/restart/15000/""/0 | Out-Null
Write-Host "Serviço criado. Configure SQL Server, certificado HTTPS e variáveis externas antes de o iniciar."
