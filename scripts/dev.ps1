param(
    [Parameter(Position = 0)]
    [ValidateSet("help", "build", "test", "lint", "up", "down", "migrate", "seed", "certs")]
    [string]$Command = "help"
)

$ErrorActionPreference = "Stop"
$Root = Split-Path -Parent $PSScriptRoot

switch ($Command) {
    "help" {
        Write-Host "MTSS Dev Helper — Commandes disponibles :" -ForegroundColor Cyan
        Write-Host "  .\scripts\dev.ps1 build    -> Compile backend (.NET 8) et frontend (Vite)"
        Write-Host "  .\scripts\dev.ps1 test     -> Exécute xUnit (backend) et Vitest (frontend)"
        Write-Host "  .\scripts\dev.ps1 lint     -> Vérifie dotnet format et ESLint"
        Write-Host "  .\scripts\dev.ps1 certs    -> Génère les certificats TLS dev locaux pour Nginx"
        Write-Host "  .\scripts\dev.ps1 up       -> Démarre la stack Docker Compose"
        Write-Host "  .\scripts\dev.ps1 down     -> Arrête la stack Docker Compose"
        Write-Host "  .\scripts\dev.ps1 migrate  -> Applique les migrations EF Core (PostgreSQL/PostGIS)"
        Write-Host "  .\scripts\dev.ps1 seed     -> Charge les données de démonstration fictives (idempotent)"
    }
    "build" {
        dotnet build "$Root\backend\MTSS.sln" -c Release
        Push-Location "$Root\frontend"
        npm run build
        Pop-Location
    }
    "test" {
        dotnet test "$Root\backend\MTSS.sln" --verbosity normal
        Push-Location "$Root\frontend"
        npm run test
        Pop-Location
    }
    "lint" {
        dotnet format "$Root\backend\MTSS.sln" --verify-no-changes
        Push-Location "$Root\frontend"
        npm run lint
        Pop-Location
    }
    "certs" {
        & "$Root\infra\scripts\generate_dev_certs.ps1"
    }
    "up" {
        docker compose -f "$Root\infra\docker-compose.yml" --env-file "$Root\infra\.env" up -d --build
    }
    "down" {
        docker compose -f "$Root\infra\docker-compose.yml" down
    }
    "migrate" {
        dotnet ef database update --project "$Root\backend\src\MTSS.Infrastructure" --startup-project "$Root\backend\src\MTSS.Api"
    }
    "seed" {
        dotnet run --project "$Root\backend\src\MTSS.Cli" -- seed-demo
    }
}
