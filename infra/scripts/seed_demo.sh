#!/usr/bin/env bash
set -euo pipefail
docker compose -f "$(cd "$(dirname "$0")/.." && pwd)/docker-compose.yml" exec -T backend \
  dotnet /app/cli/MTSS.Cli.dll seed-demo
