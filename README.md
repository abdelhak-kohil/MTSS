# MTSS — Military Training Simulation System

**Système de simulation et d'entraînement à la planification opérationnelle et à la coordination (CAX / CPX)**

## Stack technique de référence (v1.0)

| Couche | Technologie |
| --- | --- |
| **Backend** | ASP.NET Core (.NET 8 LTS, C#), FluentValidation, Serilog JSON, RFC 7807 `ProblemDetails` |
| **Base de données & SIG** | PostgreSQL 16 + PostGIS 3.4 via EF Core 8 + Npgsql + NetTopologySuite (`EPSG:4326`) |
| **Temps réel** | ASP.NET Core SignalR (WebSocket forcé, tickets éphémères, séquence monotone `event_seq`) |
| **Simulation** | Moteur natif C# (`BackgroundService`, `PeriodicTimer`, `Channels`, contrat `ISimulationPlugin` V2+) |
| **Frontend** | React 18 + TypeScript (strict) + Vite + Zustand + TanStack Query + `@microsoft/signalr` |
| **Cartographie 2D / 3D** | Leaflet (tuiles locales MBTiles/PMTiles) & CesiumJS autonome hors ligne (zéro dépendance Cesium ion) |
| **Infrastructure LAN** | Docker Compose, Nginx HTTPS/WebSocket, Ubuntu Server LTS (ou Windows Server) |

## Arborescence

- `backend/` — Solution `.NET 8 LTS` (`MTSS.sln` : `Domain`, `Application`, `Infrastructure`, `Simulation`, `Api`, `Cli`, `UnitTests`, `IntegrationTests`)
- `frontend/` — Application SPA React 18 + TypeScript + Vite
- `gis/` — Projets QGIS, couches GeoJSON d'exemple, packs de tuiles locales et assets 3D CesiumJS
- `infra/` — Dockerfiles multi-stage non-root, `docker-compose.yml`, configuration Nginx TLS, scripts d'exploitation
- `docs/` — Cahier des charges, roadmap 24 modules / 163 tâches, ADR, registres décisions/licences/risques
- `scripts/` — Scripts développeur (`scripts/dev.ps1`)
- `tests/` — Tests de charge, fixtures SIG et scénarios UAT

## Commandes rapides (PowerShell)

```powershell
.\scripts\dev.ps1 help     # Lister toutes les commandes disponibles
.\scripts\dev.ps1 build    # Compiler backend (.NET 8) et frontend (React/TS)
.\scripts\dev.ps1 test     # Lancer xUnit (backend) et Vitest (frontend)
.\scripts\dev.ps1 up       # Démarrer la stack Docker Compose (PostGIS + API + Frontend + Nginx)
.\scripts\dev.ps1 migrate  # Appliquer les migrations EF Core sur PostgreSQL/PostGIS
.\scripts\dev.ps1 seed     # Charger le jeu de données fictif de démonstration (idempotent)
```

## Documentation de référence

- [Prompt_Cahier_des_Charges_MTSS.md](docs/Prompt_Cahier_des_Charges_MTSS.md)
- [Roadmap_Modules_et_Taches_MTSS.md](docs/Roadmap_Modules_et_Taches_MTSS.md)
- [decisions_validees.md](docs/decisions_validees.md)
- [registre_licences.md](docs/registre_licences.md)
- [registre_risques.md](docs/registre_risques.md)
- [ADR](docs/adr/)
