# Dossier SIG Hors Ligne (`gis/`)

- `qgis_projects/` — Projets QGIS de conception et validation topologique (`EPSG:4326`).
- `sample_geojson/` — Jeux de couches GeoJSON fictives (RFC 7946) validées par `MTSS.Cli verify-geojson`.
- `tiles/` — Tuiles cartographiques locales 2D (`MBTiles` / `PMTiles`) servies par Nginx sous `/tiles/` sans accès Internet.
- `cesium_assets/` — Imagerie locale, terrain et modèles 3D `glTF`/`GLB` pour CesiumJS autonome (zéro dépendance Cesium ion).
