# Tests système, charge et recette (`tests/`)

- `load/` — Scripts de tests de charge k6 (paliers 10 / 25 / 50 utilisateurs simultanés, HTTP + SignalR).
- `fixtures/gis_invalid/` — Jeux de fichiers GeoJSON pièges (géométries auto-intersectantes, hors WGS84, XSS) pour `MOD-08-T07`.
- `ops/` — Rapports horodatés des campagnes de sauvegarde, restauration et PRA (`MOD-21-T07`, `MOD-23-T04`).
