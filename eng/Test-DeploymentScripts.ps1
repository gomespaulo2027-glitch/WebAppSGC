$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$scriptPaths = @(
    (Join-Path $root "scripts\Install-WebAppSGC-Service.ps1"),
    (Join-Path $root "scripts\Remove-WebAppSGC-Service.ps1"),
    (Join-Path $root "scripts\Backup-Restore-SqlServer.ps1"),
    (Join-Path $PSScriptRoot "Publish-Windows.ps1")
)
foreach ($path in $scriptPaths) {
    $tokens = $null
    $errors = $null
    [System.Management.Automation.Language.Parser]::ParseFile($path, [ref]$tokens, [ref]$errors) | Out-Null
    if ($errors.Count -gt 0) { throw "Erro de sintaxe em $path : $($errors -join '; ')" }
}
Write-Host "Sintaxe PowerShell validada para $($scriptPaths.Count) scripts."
