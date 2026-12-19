[CmdletBinding()]
param([string]$Configuration = "Release")
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$publishDir = Join-Path $root "artifacts\publish"
if (Test-Path -LiteralPath $publishDir) { Remove-Item -LiteralPath $publishDir -Recurse -Force }
$project = Join-Path $root "src\SCG.UI.Web\SCG.UI.Web.csproj"
dotnet publish $project --configuration $Configuration --runtime win-x64 --self-contained true -p:PublishSingleFile=false --output $publishDir
if ($LASTEXITCODE -ne 0) { throw "dotnet publish falhou." }
Write-Host "Publicação criada em $publishDir"
