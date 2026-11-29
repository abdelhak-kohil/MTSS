# Registre des décisions validées — MTSS (`MOD-00-T01`)

| ID | Sujet | Décision retenue | Options écartées | Date | Statut |
| --- | --- | --- | --- | --- | --- |
| `DEC-01` | Stack Backend | **ASP.NET Core (.NET 8 LTS, C#)**, monolithe modulaire (`Domain`/`Application`/`Infrastructure`/`Simulation`/`Api`) | Python/FastAPI, microservices | 2026-11-29 | Validée |
| `DEC-02` | Framework Frontend | **React 18 + TypeScript strict + Vite** + Zustand + TanStack Query | Blazor (interop WebGL lourd), Vue 3 | 2026-11-29 | Validée |
| `DEC-03` | Couche Temps Réel | **ASP.NET Core SignalR** (WebSocket privilégié) + protocole séquencé `event_seq` + rattrapage `/sync` | WebSocket bas niveau sur mesure | 2026-11-29 | Validée |
| `DEC-04` | Base de données & SIG | **PostgreSQL 16 + PostGIS 3.4** via **EF Core 8 + Npgsql + NetTopologySuite** (`EPSG:4326`) | SQL Server Spatial, MongoDB | 2026-11-29 | Validée |
| `DEC-05` | Moteur de simulation | Moteur natif **C#** (`BackgroundService` + `PeriodicTimer` + `Channels` + `PriorityQueue`) + contrat `ISimulationPlugin` V2+ | Mesa Python (possible en sidecar optionnel V2+) | 2026-11-29 | Validée |
| `DEC-06` | Génération PDF hors ligne | **PdfSharp / MigraDoc** (licence MIT permissive) ; `QuestPDF` uniquement si seuil licence vérifié | WeasyPrint, services cloud | 2026-11-29 | Validée |
| `DEC-07` | Niveaux de classification | Champ `classification_level` paramétrable sur exercices/scénarios/couches/rapports (`NON_CLASSIFIE_EXERCICE` par défaut en v1.0) | Modèle sans classification | 2026-11-29 | Validée |
| `DEC-08` | Calendrier & livraisons | **8 Sprints × 2 semaines (16 semaines)**, 24 modules (`MOD-00`–`MOD-23`), 163 tâches, jalons `J0`–`J8` | Cycle en V monolithique | 2026-11-29 | Validée |
