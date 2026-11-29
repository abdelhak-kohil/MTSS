$ErrorActionPreference = "Stop"
$Root = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)

Write-Host "=== [1/4] Backend .NET 8 — Build strict (TreatWarningsAsErrors) ===" -ForegroundColor Cyan
dotnet build "$Root\backend\MTSS.sln" -c Release --no-restore -p:UseSharedCompilation=false -m:1

Write-Host "=== [2/4] Backend .NET 8 — Tests Unitaires & Integration (xUnit) ===" -ForegroundColor Cyan
dotnet test "$Root\backend\tests\MTSS.UnitTests\MTSS.UnitTests.csproj" -c Release --no-build -m:1
dotnet test "$Root\backend\tests\MTSS.IntegrationTests\MTSS.IntegrationTests.csproj" -c Release --no-build -m:1

Write-Host "=== [3/4] Frontend React/TS — Lint, Tests Vitest & Build ===" -ForegroundColor Cyan
Push-Location "$Root\frontend"
npm run lint
npm run test
npm run build
Pop-Location

Write-Host "=== [4/4] CI locale MTSS — SUCCES ===" -ForegroundColor Green
