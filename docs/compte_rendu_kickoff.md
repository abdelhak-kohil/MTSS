# Compte rendu de lancement (Kickoff) — Projet MTSS (`MOD-00-T01`)

- **Date :** 2026-11-29
- **Jalon visé :** `J0 — Kickoff` puis `J1 — Socle (Fin Sprint 1)`
- **Périmètre validé :**
  - Socle v1.0 : plateforme web CAX / CPX complète (Authentification Argon2id/JWT, RBAC/ABAC, ORBAT, scénarios versionnés immuables, cycle de vie exercices, COP 2D Leaflet & 3D CesiumJS 100 % hors ligne, moteur de simulation déterministe C#, SignalR temps réel, MSEL, messagerie, SITREP, décisions/COA/tâches, EXCON, RETEX/AAR, administration et packaging LAN hors ligne).
  - Architecture extensible V2+ : contrat `ISimulationPlugin` livré en v1.0, marquage `classification_level` intégré au modèle de données dès le socle, prérequis de durcissement/homologation documentés.
- **Décisions actées :** `DEC-01` à `DEC-08` (voir [decisions_validees.md](decisions_validees.md)).
- **Actions immédiates (Sprint 1) :**
  1. Finaliser `MOD-00` (dépôt Git, ADR-001..006, registre licences, registre risques).
  2. Exécuter `MOD-01` (solution `.NET 8 LTS`, API ASP.NET Core, SPA React/TS, Docker Compose, Nginx TLS, CI locale).
  3. Exécuter `MOD-02` (entités EF Core 8 / PostGIS, migrations initiales, index GiST/GIN et seeder fictif idempotent).
