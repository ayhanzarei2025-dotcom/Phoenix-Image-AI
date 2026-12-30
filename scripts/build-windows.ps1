# Phoenix Image — Build Windows x64 package
# Run from repository root on a Windows machine with .NET 8 SDK

$ErrorActionPreference = "Stop"

Write-Host "=== Phoenix Image Build ===" -ForegroundColor Cyan

$project = Join-Path $PSScriptRoot "..\src\PhoenixImage\PhoenixImage.csproj"
$output = Join-Path $PSScriptRoot "..\dist\PhoenixImage"

Write-Host "Restoring packages..."
dotnet restore $project

Write-Host "Building Release..."
dotnet publish $project `
    -c Release `
    -r win-x64 `
    --self-contained true `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -o $output

Write-Host ""
Write-Host "Build finished." -ForegroundColor Green
Write-Host "Output: $output"
Write-Host ""
Write-Host "IMPORTANT:" -ForegroundColor Yellow
Write-Host "- This package contains the WPF application only."
Write-Host "- You still need Python + backend + model weights on the machine."
Write-Host "- See docs/SETUP-WINDOWS.md and docs/RELEASE.md for full offline setup."
