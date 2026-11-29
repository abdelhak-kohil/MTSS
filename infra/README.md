# Infrastructure & Exploitation LAN (`infra/`)

- `docker/` — Dockerfiles multi-stage non-root (`backend.Dockerfile` .NET 8 LTS, `frontend.Dockerfile` Node 20 + Nginx 1.27).
- `nginx/` — Configuration reverse proxy HTTPS TLS 1.2/1.3, upgrade SignalR WebSocket (`/hubs/`) et diffusion locale SIG (`/tiles/`, `/cesium-assets/`).
- `scripts/` — Génération de certificats dev (`generate_dev_certs.*`), CI locale (`run_ci_local.ps1`), seeding (`seed_demo.sh`), et scripts de sauvegarde/restauration (`MOD-21`).
- `sql/` — Scripts SQL idempotents générés depuis les migrations EF Core 8 (`0001_initial_schema.sql`).
- `docker-compose.yml` & `.env.example` — Orchestration isolée (`public_net` + `internal_net`, PostgreSQL jamais exposé sur l'hôte).
