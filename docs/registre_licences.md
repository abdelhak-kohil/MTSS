# Registre des licences open-source et données SIG — MTSS (`MOD-00-T05`)

> **Règle de gouvernance :** toute nouvelle dépendance NuGet, npm, image Docker ou source SIG doit être enregistrée et vérifiée ici avant intégration sur `main`.

## 1. Licences logicielles (Backend, Frontend, Infra)

| Composant | Rôle | Licence officielle | Compatibilité | Points d'attention |
| --- | --- | --- | --- | --- |
| **.NET 8 LTS / ASP.NET Core / EF Core / SignalR** | Runtime, Web API, ORM, Temps réel | MIT | Compatible | Support LTS Microsoft |
| **Npgsql / Npgsql.EntityFrameworkCore.PostgreSQL** | Pilote PostgreSQL | PostgreSQL License (permissive) | Compatible | Aucune restriction |
| **NetTopologySuite & GeoJSON** | Géométries spatiales & GeoJSON RFC 7946 | BSD-3-Clause | Compatible | Mention copyright |
| **FluentValidation** | Validation DTOs & règles métier | Apache-2.0 | Compatible | Mention NOTICE |
| **Konscious.Security.Cryptography** | Hachage Argon2id | MIT | Compatible | Version verrouillée |
| **Serilog & Serilog.AspNetCore** | Journalisation JSON structurée | Apache-2.0 | Compatible | Mention NOTICE |
| **PdfSharp / MigraDoc** | Génération PDF AAR hors ligne | MIT | Compatible | Privilégié sur QuestPDF (licence conditionnelle) |
| **xUnit / Testcontainers** | Tests unitaires & intégration | Apache-2.0 | Compatible | Tests uniquement |
| **PostgreSQL 16** | SGBDR | PostgreSQL License | Compatible | Service conteneurisé |
| **PostGIS 3.4** | Extension spatiale | GPLv2 | Compatible (service séparé) | Ne pas lier statiquement au code |
| **React 18 / Vite / Zustand / TanStack Query** | Frontend SPA | MIT | Compatible | Zéro appel CDN externe |
| **@microsoft/signalr** | Client temps réel Frontend | MIT | Compatible | Aligné ASP.NET Core 8 |
| **Leaflet** | Cartographie 2D | BSD-2-Clause | Compatible | Attribution affichée |
| **CesiumJS** | Globe 3D WebGL | Apache-2.0 | Compatible | Mode LAN autonome sans Cesium ion |
| **Nginx** | Reverse proxy HTTPS/WS | BSD-2-Clause | Compatible | Image épinglée |

## 2. Licences des données cartographiques et assets 3D

| Source | Usage | Licence | Obligation |
| --- | --- | --- | --- |
| **Natural Earth** | Fond global hors ligne (2D/3D) | Domaine public (CC0) | Attribution recommandée |
| **OpenStreetMap (extraits locaux)** | Fond détaillé LAN (MBTiles/PMTiles) | ODbL 1.0 | Attribution obligatoire `© OpenStreetMap contributors` |
| **Modèles 3D glTF/GLB** | Symbologie entités 3D locales | CC0 / CC-BY 4.0 / création interne | Provenance tracée dans `gis/cesium_assets/LICENSES.txt` |
