$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
if (-not $env:PRINTMIND_OTLP_KEY) {
    $bytes = New-Object byte[] 32
    [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
    $env:PRINTMIND_OTLP_KEY = [BitConverter]::ToString($bytes).Replace('-', '')
}
docker compose -f "$root/docker-compose.yml" -f "$root/docker-compose.dashboard.yml" up -d dashboard
if ($LASTEXITCODE) { throw 'Could not start the local Aspire dashboard.' }
$env:PrintMind__Dashboard = 'Local'
Write-Host 'Open http://127.0.0.1:18888 and use the login token from the local dashboard container logs.'
