# Backend MTSS — Solution .NET 8 LTS (`backend/MTSS.sln`)

- `src/MTSS.Domain` — Entités métier, énumérations, contrat `ISimulationPlugin` (aucune dépendance infra).
- `src/MTSS.Application` — Options typées (`IOptions<T>`), DTOs, validateurs FluentValidation, services applicatifs.
- `src/MTSS.Infrastructure` — `MtssDbContext` (EF Core 8 + Npgsql + NetTopologySuite), migrations PostGIS, `Argon2PasswordHasher`, `DemoDataSeeder`.
- `src/MTSS.Simulation` — Moteur de simulation constructive (`BackgroundService`, horloge monotone, ordonnanceur, plugins V2+).
- `src/MTSS.Api` — Point d'entrée ASP.NET Core Web API (`/api/v1/*`), SignalR (`/hubs/v1/*`), Serilog JSON, RFC 7807 `ProblemDetails`, Health Checks.
- `src/MTSS.Cli` — Outil CLI d'exploitation (`seed-demo`, `bootstrap-admin`, `verify-geojson`).
- `tests/MTSS.UnitTests` & `tests/MTSS.IntegrationTests` — Suites xUnit, FluentAssertions et Testcontainers.
