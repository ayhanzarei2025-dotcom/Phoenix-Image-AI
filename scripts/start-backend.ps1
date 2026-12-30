# Phoenix Image — Start Backend (Windows PowerShell)
# Run from repository root

$ErrorActionPreference = "Stop"

$backendDir = Join-Path $PSScriptRoot "..\backend"
Set-Location $backendDir

Write-Host "Starting Phoenix Image Backend on 127.0.0.1:8000 ..." -ForegroundColor Cyan

# Prefer existing venv if present
if (Test-Path "..\.venv\Scripts\Activate.ps1") {
    & "..\.venv\Scripts\Activate.ps1"
}

python -m uvicorn app:app --host 127.0.0.1 --port 8000 --log-level info
