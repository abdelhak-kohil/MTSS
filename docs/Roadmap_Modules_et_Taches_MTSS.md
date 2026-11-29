# Roadmap Complète, Découpage Modulaire et Plan de Tâches Pas-à-Pas — MTSS

## Plan d'ingénierie de bout en bout : de l'initialisation jusqu'à la mise en exploitation LAN

> **Objet du document :** ce guide constitue la **feuille de route opérationnelle et technique exhaustive** pour concevoir, développer, intégrer, tester, sécuriser et déployer la plateforme **MTSS** (*Military Training Simulation System* — Système de simulation et d'entraînement à la planification opérationnelle et à la coordination).  
> **Granularité :** **8 grandes étapes**, **24 modules spécialisés (`MOD-00` à `MOD-23`)** et **163 tâches atomiques détaillées pas-à-pas**, avec dépendances exactes, livrables, fichiers cibles, critères d'acceptation (*Definition of Done*) et vérifications obligatoires.

---

## 1. Vue d'ensemble de la Roadmap et de la stratégie de construction

### 1.1 Principes directeurs de réalisation

1. **Construction incrémentale et démontrable :** chaque sprint de 2 semaines produit un incrément exécutable, testé et démontrable en revue de sprint.
2. **Monolithe modulaire maîtrisé :** un backend **ASP.NET Core (.NET 8 LTS, C#)** structuré en projets modulaires isolés (`Domain`, `Application`, `Infrastructure`, `Simulation`, `Api`), couplé à **SignalR** pour le temps réel et une interface SPA **React 18 + TypeScript (Vite)**, sans complexité microservices injustifiée pour 5–50 utilisateurs.
3. **Zéro dépendance Internet en exécution (LAN-first) :** dès l'Étape 3, les fonds cartographiques 2D (MBTiles/PMTiles), les assets 3D CesiumJS (imagerie/terrain/glTF locaux), les polices, le cache NuGet/npm et les images Docker fonctionnent intégralement hors ligne.
4. **Sécurité et traçabilité dès le socle (*Security & Audit by Design*) :** RBAC/ABAC serveur à deux niveaux (politiques ASP.NET Core `IAuthorizationHandler` système + exercice), cloisonnement strict entre exercices, marquage de classification paramétrable et journalisation d'audit intégrés dès le Sprint 2.
5. **Extensibilité V2+ native :** le noyau de simulation v1.0 expose un contrat de plugin C# fortement typé et versionné (`ISimulationPlugin`) préparant l'ajout ultérieur de modules tactiques/d'arbitrage constructif et le durcissement homologable sans refonte architecturale.

### 1.2 Arborescence cible du dépôt Git (`d:\MTSS`)

```text
MTSS/
├── docs/                                # Cahier des charges, roadmap, ADR, guides utilisateur/admin/exploitation
│   ├── adr/                             # Architecture Decision Records (ADR-001..ADR-xxx)
│   ├── Prompt_Cahier_des_Charges_MTSS.md
│   └── Roadmap_Modules_et_Taches_MTSS.md
├── backend/                             # Solution .NET 8 LTS (ASP.NET Core Web API, SignalR, EF Core, Simulation)
│   ├── MTSS.sln                         # Solution principale .NET 8
│   ├── Directory.Build.props            # Nullable enable, TreatWarningsAsErrors, Roslyn Analyzers
│   ├── Directory.Packages.props         # Central Package Management (versions NuGet verrouillées)
│   ├── src/
│   │   ├── MTSS.Api/                    # Program.cs, Contrôleurs /api/v1/*, Hubs SignalR /hubs/v1/*, Middlewares
│   │   ├── MTSS.Application/            # Services métier, DTOs, FluentValidation, Policies RBAC/ABAC
│   │   ├── MTSS.Domain/                 # Entités métier, Enums, machines à états, contrat ISimulationPlugin
│   │   ├── MTSS.Infrastructure/         # EF Core 8 (MtssDbContext), Npgsql/NetTopologySuite, Migrations, Seed, PDF/CSV
│   │   ├── MTSS.Simulation/             # SimulationHostedService, Horloge, Ordonnanceur, Entités, Ressources, Plugins/
│   │   └── MTSS.Cli/                    # Outil CLI exploitation (bootstrap-admin, seed-demo, verify-geojson)
│   └── tests/
│       ├── MTSS.UnitTests/              # Tests unitaires xUnit (métier, simulation, métriques, DAG, RBAC)
│       └── MTSS.IntegrationTests/       # Tests API, SignalR, PostGIS, sécurité (WebApplicationFactory + Testcontainers)
├── frontend/                            # SPA TypeScript (React 18 + Vite + Leaflet + CesiumJS + @microsoft/signalr)
│   ├── package.json
│   └── src/
│       ├── api/                         # Client HTTP typé, gestion refresh token, client SignalR résilient
│       ├── stores/                      # État global (auth, exercice actif, COP 2D/3D, horloge, messages)
│       ├── components/                  # Design system, garde RBAC, bandeaux classification, modales
│       ├── features/                    # Modules UI (auth, orbat, scenarios, map2d, map3d, msel, chat, tasks, excon, aar, admin)
│       ├── pages/                       # Écrans SCR-01 à SCR-15
│       └── tests/                       # Tests composants (Vitest) et E2E (Playwright)
├── gis/                                 # Projets QGIS, jeux de validation, packs hors ligne (tuiles/glTF)
│   ├── qgis_projects/
│   ├── sample_geojson/
│   ├── tiles/                           # MBTiles / PMTiles locaux (hors Git si volumineux, documentés)
│   └── cesium_assets/                   # Imagerie locale, terrain, modèles glTF/GLB
├── infra/                               # Infrastructure Docker Compose, Nginx, scripts d'exploitation
│   ├── docker/                          # Dockerfiles multi-stage backend (.NET 8) / frontend (Node+Nginx)
│   ├── nginx/                           # Configuration reverse proxy HTTPS + SignalR WebSocket + tuiles
│   ├── scripts/                         # backup.sh, restore.sh, offline_pack.sh, bootstrap_admin.sh
│   ├── docker-compose.yml
│   └── .env.example
└── tests/                               # Tests de charge (k6/Locust), fixtures SIG pièges, scénarios UAT
```

### 1.3 Tableau directeur des 24 modules (`MOD-00` à `MOD-23`)

| Étape | Module | Intitulé du module | Sprint cible | Nb tâches | Charge estimée (JH) | Prérequis majeurs | Jalon |
| --- | --- | --- | --- | --- | --- | --- | --- |
| **Étape 1** | `MOD-00` | Cadrage projet, gouvernance et conventions d'ingénierie | Sprint 1 | 6 | 4,0 | Aucun | `J0` Kickoff |
| **Étape 1** | `MOD-01` | Environnement de développement, Docker Compose et CI locale | Sprint 1 | 7 | 6,0 | `MOD-00` | `J1` Socle |
| **Étape 1** | `MOD-02` | Modélisation PostgreSQL/PostGIS, ORM, Migrations et Seeding | Sprint 1 | 8 | 8,0 | `MOD-01` | `J1` Socle |
| **Étape 2** | `MOD-03` | Authentification sécurisée et cycle de vie des sessions | Sprint 2 | 7 | 6,5 | `MOD-02` | `J2` Cœur Métier |
| **Étape 2** | `MOD-04` | Utilisateurs, RBAC à deux niveaux et cloisonnement | Sprint 2 | 7 | 6,5 | `MOD-03` | `J2` Cœur Métier |
| **Étape 2** | `MOD-05` | Organisations, Ordre de Bataille (ORBAT) et participants | Sprint 2 | 7 | 6,0 | `MOD-04` | `J2` Cœur Métier |
| **Étape 2** | `MOD-06` | Éditeur de scénarios, versionnement immuable et import/export | Sprint 2–3 | 7 | 7,5 | `MOD-05` | `J2` Cœur Métier |
| **Étape 2** | `MOD-07` | Instanciation et machine à états du cycle de vie des exercices | Sprint 3 | 6 | 5,5 | `MOD-06` | `J2` Cœur Métier |
| **Étape 3** | `MOD-08` | Pipeline SIG hors ligne, tuiles locales et validation PostGIS | Sprint 3 | 7 | 7,0 | `MOD-02`, `MOD-06` | `J3` COP 2D/3D |
| **Étape 3** | `MOD-09` | Visualisation cartographique 2D (COP 2D avec Leaflet) | Sprint 3 | 7 | 7,5 | `MOD-07`, `MOD-08` | `J3` COP 2D/3D |
| **Étape 3** | `MOD-10` | Visualisation géographique 3D (CesiumJS) et synchro 2D ↔ 3D | Sprint 4 | 7 | 8,5 | `MOD-08`, `MOD-09` | `J3` COP 2D/3D |
| **Étape 4** | `MOD-11` | Noyau du moteur de simulation, horloge simulée et ordonnanceur | Sprint 4 | 7 | 8,5 | `MOD-07` | `J4` Simu + RT |
| **Étape 4** | `MOD-12` | Modèles d'entités, ressources, transitions et plugins V2+ | Sprint 4 | 7 | 8,5 | `MOD-11`, `MOD-08` | `J4` Simu + RT |
| **Étape 4** | `MOD-13` | Couche temps réel SignalR / WebSocket, séquencement et resynchronisation | Sprint 4–5 | 7 | 8,0 | `MOD-03`, `MOD-11` | `J4` Simu + RT |
| **Étape 5** | `MOD-14` | Gestion des événements et injects pédagogiques (MSEL) | Sprint 5 | 7 | 7,5 | `MOD-11`, `MOD-13` | `J5` Exercice Live |
| **Étape 5** | `MOD-15` | Messagerie temps réel multi-canaux | Sprint 5 | 6 | 6,0 | `MOD-05`, `MOD-13` | `J5` Exercice Live |
| **Étape 5** | `MOD-16` | Comptes rendus structurés (SITREP) et pièces jointes | Sprint 5–6 | 6 | 6,0 | `MOD-14`, `MOD-15` | `J5` Exercice Live |
| **Étape 5** | `MOD-17` | Décisions, ordres, modes d'action (COA) et tâches | Sprint 6 | 7 | 7,5 | `MOD-12`, `MOD-14` | `J5` Exercice Live |
| **Étape 5** | `MOD-18` | Pupitre et tableau de bord de contrôle instructeur (EXCON) | Sprint 6 | 6 | 6,5 | `MOD-14`..`MOD-17` | `J5` Exercice Live |
| **Étape 6** | `MOD-19` | Moteur d'évaluation transparente et indicateurs AAR | Sprint 6–7 | 6 | 6,5 | `MOD-18` | `J6` RETEX/AAR |
| **Étape 6** | `MOD-20` | Relecture chronologique (Replay) et exports PDF / CSV / JSON | Sprint 7 | 6 | 7,0 | `MOD-10`, `MOD-19` | `J6` RETEX/AAR |
| **Étape 7** | `MOD-21` | Console d'administration, audit, observabilité et sauvegardes | Sprint 7 | 7 | 6,5 | `MOD-04`, `MOD-18` | `J7` Recette |
| **Étape 7** | `MOD-22` | Tests complets, charge, sécurité OWASP et recette UAT | Sprint 7–8 | 8 | 10,0 | `MOD-00`..`MOD-21` | `J7` Recette |
| **Étape 8** | `MOD-23` | Packaging LAN hors ligne, déploiement labo, docs et transfert | Sprint 8 | 7 | 7,5 | `MOD-22` | `J8` Livraison |
| **TOTAL** | **24 modules** | **Solution MTSS v1.0 complète (prête pour extensions V2+)** | **8 Sprints (16 sem.)** | **163 tâches** | **169,0 JH** | **Équipe cible : 3–4 ETP** | **VSR finale** |

### 1.4 Graphe de dépendances et chemin critique

```mermaid
flowchart LR
    M00["MOD-00 Cadrage"] --> M01["MOD-01 Infra & CI"]
    M01 --> M02["MOD-02 BDD PostGIS"]
    M02 --> M03["MOD-03 Auth"]
    M03 --> M04["MOD-04 RBAC"]
    M04 --> M05["MOD-05 ORBAT"]
    M05 --> M06["MOD-06 Scénarios"]
    M06 --> M07["MOD-07 Cycle Exercices"]

    M02 --> M08["MOD-08 SIG Hors Ligne"]
    M06 --> M08
    M07 --> M09["MOD-09 COP 2D Leaflet"]
    M08 --> M09
    M09 --> M10["MOD-10 COP 3D CesiumJS"]

    M07 --> M11["MOD-11 Noyau Simulation"]
    M11 --> M12["MOD-12 Entités & Plugins"]
    M08 --> M12
    M11 --> M13["MOD-13 SignalR Temps Réel"]
    M03 --> M13

    M13 --> M14["MOD-14 MSEL / Injects"]
    M13 --> M15["MOD-15 Messagerie"]
    M14 --> M16["MOD-16 SITREP"]
    M15 --> M16
    M12 --> M17["MOD-17 Ordres & Tâches"]
    M14 --> M17
    M16 --> M18["MOD-18 Pupitre EXCON"]
    M17 --> M18

    M18 --> M19["MOD-19 Évaluation AAR"]
    M19 --> M20["MOD-20 Replay & Exports"]
    M10 --> M20
    M18 --> M21["MOD-21 Admin & Backups"]
    M20 --> M22["MOD-22 QA, Sécurité & UAT"]
    M21 --> M22
    M22 --> M23["MOD-23 Déploiement LAN"]
```

**Chemin critique principal :** `MOD-00 → MOD-01 → MOD-02 → MOD-03 → MOD-04 → MOD-05 → MOD-06 → MOD-07 → MOD-11 → MOD-13 → MOD-14 → MOD-18 → MOD-19 → MOD-20 → MOD-22 → MOD-23`.  
**Chantiers parallélisables clés :** dès `MOD-02`/`MOD-06` prêts, le pôle **SIG 2D/3D (`MOD-08` → `MOD-09` → `MOD-10`)** avance en parallèle du pôle **Simulation & Temps réel (`MOD-11` → `MOD-12` → `MOD-13`)**, et **`MOD-15` (Messagerie)** + **`MOD-21` (Admin)** avancent en parallèle de **`MOD-17` (Décisions/Tâches)**.

### 1.5 Plan de livraison par Sprints (8 Sprints × 2 semaines = 16 semaines)

| Sprint | Semaines | Modules livrés | Incrément démontrable en revue de sprint |
| --- | --- | --- | --- |
| **Sprint 1** | S1 – S2 | `MOD-00`, `MOD-01`, `MOD-02` | Stack Docker Compose fonctionnelle (PostGIS + ASP.NET Core .NET 8 + React + Nginx TLS) + schéma EF Core migré + données de démonstration chargées. |
| **Sprint 2** | S3 – S4 | `MOD-03`, `MOD-04`, `MOD-05`, `MOD-06` (début) | Connexion sécurisée Argon2id/JWT, RBAC/ABAC actif, création d'organisations/ORBAT et ébauche d'éditeur de scénarios. |
| **Sprint 3** | S5 – S6 | `MOD-06` (fin), `MOD-07`, `MOD-08`, `MOD-09` | Scénario versionné validé, exercice instancié et affichage complet de la **COP 2D hors ligne (Leaflet + tuiles locales)** avec couches GeoJSON. |
| **Sprint 4** | S7 – S8 | `MOD-10`, `MOD-11`, `MOD-12`, `MOD-13` (début) | **COP 3D CesiumJS autonome synchronisée 2D ↔ 3D** + moteur de simulation C# (`BackgroundService`, horloge, entités, ressources, snapshots) fonctionnel en serveur. |
| **Sprint 5** | S9 – S10 | `MOD-13` (fin), `MOD-14`, `MOD-15`, `MOD-16` (début) | **Premier exercice multi-utilisateurs temps réel** : SignalR résilient, diffusion d'injects MSEL et messagerie multi-canaux en direct. |
| **Sprint 6** | S11 – S12 | `MOD-16` (fin), `MOD-17`, `MOD-18`, `MOD-19` (début) | Exercice jouable de bout en bout : SITREP, décisions/COA/tâches et **pupitre instructeur EXCON complet** (pause, vitesse, injects live). |
| **Sprint 7** | S13 – S14 | `MOD-19` (fin), `MOD-20`, `MOD-21`, `MOD-22` (début) | **RETEX/AAR complet** (indicateurs transparents, replay chronologique synchronisé, PDF/CSV) + console d'administration & sauvegardes. |
| **Sprint 8** | S15 – S16 | `MOD-22` (fin), `MOD-23` | Audit sécurité, tests de charge 50 utilisateurs, **recette UAT signée (VSR)**, déploiement serveur Ubuntu LAN hors ligne et transfert de compétences. |

### 1.6 Processus standard obligatoire pour exécuter chaque tâche

Avant de marquer **n'importe quelle tâche (`MOD-XX-TYY`)** comme terminée, l'équipe applique systématiquement ces 7 étapes :

1. **Vérifier les prérequis :** toutes les tâches amont listées sont fusionnées sur `main` (ou `develop`) avec CI verte.
2. **Créer une branche dédiée :** `feat/MOD-XX-TYY-description-courte` (ou `chore/`, `fix/`, `test/`).
3. **Écrire / valider les contrats en premier :** DTO C# + validateur FluentValidation, migration EF Core ou interface TypeScript avant la logique.
4. **Implémenter par petits commits atomiques :** respecter `dotnet format` / analyseurs Roslyn (C# strict nullable) et ESLint/TypeScript strict (Frontend).
5. **Écrire et exécuter les tests associés :** tests unitaires, API ou E2E définis dans la tâche (aucune régression).
6. **Valider le critère d'acceptation (DoD) :** vérifier manuellement et automatiquement que le livrable satisfait exactement le critère chiffré.
7. **Revue de code et fusion :** Pull Request relue par un pair, CI 100 % verte, puis mise à jour du suivi de roadmap.

---

## ÉTAPE 1 — CADRAGE, INFRASTRUCTURE & SOCLE DE DONNÉES

---

### Module `MOD-00` — Cadrage projet, gouvernance et conventions d'ingénierie

> **Objectif :** figer les décisions structurantes, l'organisation du dépôt, les conventions de qualité et la gestion des risques avant d'écrire la première ligne de code applicatif.  
> **Responsable principal :** Chef de projet / Architecte logiciel | **Charge totale :** 4,0 JH | **Prérequis :** Cahier des charges validé.

#### `MOD-00-T01` — Réunion de lancement et verrouillage des décisions structurantes (`DEC-xx`)
- **Rôle :** Chef de projet / Commanditaire | **Priorité :** `MUST` | **Charge :** 0,5 JH | **Prérequis :** Aucun.
- **Livrables / Fichiers :** `docs/decisions_validees.md`, `docs/compte_rendu_kickoff.md`.
- **Étapes pas-à-pas :**
  1. Passer en revue les hypothèses de référence (5–50 utilisateurs, LAN hors ligne, stack **ASP.NET Core .NET 8 LTS / SignalR / EF Core + PostGIS / React + TypeScript / Leaflet / CesiumJS**).
  2. Trancher explicitement le gestionnaire d'état Frontend (`Zustand + TanStack Query`) et la bibliothèque PDF C# (`PdfSharp/MigraDoc` MIT vs `QuestPDF` selon licence vérifiée).
  3. Valider la liste des niveaux de classification configurables supportés par l'instance (`NON CLASSIFIÉ / EXERCICE`, etc.).
  4. Confirmer le calendrier cible (16 semaines / 8 sprints) et les dates de revues de sprint.
  5. Faire signer/approuver le registre `DEC-01`..`DEC-xx` par le commanditaire.
- **Critère d'acceptation :** 100 % des décisions bloquantes de Phase 0 sont tranchées et archivées dans `docs/decisions_validees.md`.
- **Vérification :** Revue formelle de lancement validée.

#### `MOD-00-T02` — Initialisation du dépôt Git, stratégie de branches et hooks qualité
- **Rôle :** DevOps / Lead Dev | **Priorité :** `MUST` | **Charge :** 0,5 JH | **Prérequis :** `MOD-00-T01`.
- **Livrables / Fichiers :** `.gitignore`, `.gitattributes`, `.editorconfig`, `.pre-commit-config.yaml`, `CONTRIBUTING.md`.
- **Étapes pas-à-pas :**
  1. Initialiser le dépôt Git (`git init -b main`) et créer la branche d'intégration `develop` si GitFlow simplifié choisi.
  2. Créer un `.gitignore` strict couvrant .NET (`bin/`, `obj/`, `*.user`, `.vs/`), Node (`node_modules`, `dist`), secrets (`.env`, `appsettings.Local.json`, `*.pem`, `*.key`), sauvegardes (`*.sql.gz`) et tuiles lourdes (`gis/tiles/*.mbtiles`).
  3. Configurer `.editorconfig` (UTF-8, fin de ligne LF, conventions de nommage C# / 4 espaces C# / 2 espaces TS-JSON-YAML).
  4. Configurer les hooks de pré-commit (détection de secrets `gitleaks`/`detect-secrets`, vérif YAML/JSON, `dotnet format --verify-no-changes`, Prettier).
  5. Documenter la convention de commits (`Conventional Commits` : `feat(mod-03): ...`) et les règles de Pull Request dans `CONTRIBUTING.md`.
- **Critère d'acceptation :** Un commit contenant un faux secret ou du code mal formaté est automatiquement bloqué par `pre-commit`.
- **Vérification :** Exécution de `pre-commit run --all-files` avec code retour `0`.

#### `MOD-00-T03` — Création de l'arborescence monorepo standardisée
- **Rôle :** Architecte logiciel | **Priorité :** `MUST` | **Charge :** 0,5 JH | **Prérequis :** `MOD-00-T02`.
- **Livrables / Fichiers :** Dossiers `backend/`, `frontend/`, `gis/`, `infra/`, `tests/`, `docs/adr/`, `README.md`.
- **Étapes pas-à-pas :**
  1. Créer la structure de répertoires conforme à la Section 1.2.
  2. Ajouter un `README.md` racine décrivant l'architecture, les prérequis matériels/logiciels et les commandes de démarrage rapide.
  3. Créer un `Makefile` (ou `justfile` / scripts PowerShell `scripts/dev.ps1`) unifiant les commandes courantes (`up`, `down`, `migrate`, `seed`, `test`, `lint`).
  4. Vérifier que chaque sous-dossier dispose d'un README court expliquant sa responsabilité.
- **Critère d'acceptation :** Un nouveau développeur comprend l'organisation complète du dépôt en moins de 10 minutes via `README.md`.
- **Vérification :** Revue d'architecture et exécution de la commande d'aide (`make help` ou `scripts/dev.ps1 help`).

#### `MOD-00-T04` — Rédaction des Architecture Decision Records (ADR) fondateurs
- **Rôle :** Architecte logiciel | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-00-T01`.
- **Livrables / Fichiers :** `docs/adr/ADR-001-monolithe-modulaire.md` à `ADR-006-securite-classification.md`.
- **Étapes pas-à-pas :**
  1. `ADR-001` : Justification du monolithe modulaire ASP.NET Core (.NET 8 LTS) + `BackgroundService` simulation vs microservices (et seuil d'introduction d'un backplane Redis SignalR).
  2. `ADR-002` : Choix du moteur de simulation natif C# (`PeriodicTimer` + `System.Threading.Channels` + contrat `ISimulationPlugin` V2+, avec option future de sidecar Python/Mesa si requis pour la recherche).
  3. `ADR-003` : Stratégie SIG 100 % hors ligne (MBTiles/PMTiles + CesiumJS autonome sans dépendance Cesium ion) et choix React/TypeScript plutôt que Blazor pour l'interop 2D/3D.
  4. `ADR-004` : Authentification (Argon2id + JWT court terme + refresh cookie `HttpOnly` + tickets SignalR éphémères).
  5. `ADR-005` : Modèle temps réel séquencé (`event_seq`) et resynchronisation différentielle.
  6. `ADR-006` : Stratégie de marquage de classification et prérequis d'homologation pour déploiements sensibles V2+.
- **Critère d'acceptation :** Les 6 ADR sont rédigés au format *Contexte / Décision / Alternatives écartées / Conséquences* et validés par l'équipe.
- **Vérification :** Revue technique collégiale.

#### `MOD-00-T05` — Audit préalable des licences open-source et données cartographiques
- **Rôle :** Architecte / Chef de projet | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-00-T01`.
- **Livrables / Fichiers :** `docs/registre_licences.md`.
- **Étapes pas-à-pas :**
  1. Recenser la licence officielle exacte de chaque brique (.NET 8 / ASP.NET Core / EF Core MIT, Npgsql PostgreSQL License, NetTopologySuite BSD-3, FluentValidation Apache-2.0, Konscious.Security.Cryptography MIT, PdfSharp/MigraDoc MIT, PostGIS GPLv2 — usage serveur séparé, Leaflet BSD-2, CesiumJS Apache-2.0, Nginx BSD-2).
  2. Recenser les obligations d'attribution des jeux cartographiques envisagés (OpenStreetMap ODbL, Natural Earth Domaine Public).
  3. Identifier et écarter les paquets NuGet à licence commerciale restrictive ou à dépendance cloud forcée.
  4. Documenter la politique d'ajout de toute nouvelle dépendance.
- **Critère d'acceptation :** Chaque brique de la stack de référence a une licence vérifiée et compatible avec le projet.
- **Vérification :** Revue du tableau `docs/registre_licences.md`.

#### `MOD-00-T06` — Initialisation du registre des risques et du tableau de suivi des sprints
- **Rôle :** Chef de projet | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-00-T01`.
- **Livrables / Fichiers :** `docs/registre_risques.md`, backlog initialisé (GitLab/GitHub Issues ou fichier suivi).
- **Étapes pas-à-pas :**
  1. Créer le registre initial des 14 risques majeurs (`RISK-01`..`RISK-14`) avec score `P × I`, alerte précoce et plan de mitigation.
  2. Importer les 24 modules et 163 tâches dans l'outil de suivi de projet avec labels (`MOD-xx`, `MUST`/`SHOULD`, `backend`/`frontend`/`gis`/`devops`).
  3. Planifier le rituel hebdomadaire de suivi des risques et de démonstration de sprint.
- **Critère d'acceptation :** Le backlog Sprint 1 et Sprint 2 est prêt, assigné et tracé aux identifiants `MOD-XX-TYY`.
- **Vérification :** Vérification de l'outil de suivi par le chef de projet.

---

### Module `MOD-01` — Environnement de développement, Docker Compose et CI locale

> **Objectif :** disposer d'un environnement reproductible en une commande (`docker compose up`), d'un squelette Backend + Frontend typé et d'un pipeline CI automatisé.  
> **Responsable principal :** DevOps / Backend / Frontend | **Charge totale :** 6,0 JH | **Prérequis :** `MOD-00`.

#### `MOD-01-T01` — Initialisation de la solution .NET 8 LTS (`MTSS.sln`, gestion centrale NuGet, analyseurs)
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-00-T03`.
- **Livrables / Fichiers :** `backend/MTSS.sln`, `backend/Directory.Build.props`, `backend/Directory.Packages.props`, `backend/nuget.config`, projets `MTSS.*`.
- **Étapes pas-à-pas :**
  1. Initialiser la solution `.NET 8 LTS` avec les 6 projets (`MTSS.Domain`, `MTSS.Application`, `MTSS.Infrastructure`, `MTSS.Simulation`, `MTSS.Api`, `MTSS.Cli`) et les 2 projets de tests (`MTSS.UnitTests`, `MTSS.IntegrationTests`).
  2. Configurer `Directory.Build.props` avec `<Nullable>enable</Nullable>`, `<AnalysisLevel>latest-recommended</AnalysisLevel>` et `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`.
  3. Activer le **Central Package Management** (`Directory.Packages.props`) et verrouiller les paquets cœur : `Npgsql.EntityFrameworkCore.PostgreSQL`, `Npgsql.EntityFrameworkCore.PostgreSQL.NetTopologySuite`, `NetTopologySuite.IO.GeoJSON`, `FluentValidation.AspNetCore`, `Konscious.Security.Cryptography.Argon2`, `Serilog.AspNetCore`, `Swashbuckle.AspNetCore`.
  4. Verrouiller les paquets de test : `xunit`, `FluentAssertions`, `Microsoft.AspNetCore.Mvc.Testing`, `Testcontainers.PostgreSql`, `coverlet.collector`.
  5. Activer `RestorePackagesWithLockFile=true` (`packages.lock.json`) et préparer un cache NuGet local pour les builds hors ligne.
- **Critère d'acceptation :** `dotnet restore --locked-mode && dotnet build --no-restore` réussit avec 0 erreur et 0 avertissement.
- **Vérification :** `dotnet build backend/MTSS.sln && dotnet format backend/MTSS.sln --verify-no-changes`.

#### `MOD-01-T02` — Squelette ASP.NET Core Web API, `IOptions`, logging JSON Serilog et RFC 7807
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-01-T01`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Program.cs`, `backend/src/MTSS.Api/Middleware/RequestIdMiddleware.cs`, `backend/src/MTSS.Api/Middleware/GlobalExceptionHandler.cs`, `backend/src/MTSS.Application/Common/Options/MtssOptions.cs`.
- **Étapes pas-à-pas :**
  1. Définir des classes d'options fortement typées (`JwtOptions`, `SimulationOptions`, `SecurityOptions`, `StorageOptions`) validées au démarrage via `.ValidateDataAnnotations().ValidateOnStart()`.
  2. Configurer **Serilog** en sortie structurée JSON enrichie automatiquement de `RequestId`, `UserId` et `ExerciseId`.
  3. Ajouter `RequestIdMiddleware` générant/propageant l'en-tête `X-Request-ID`.
  4. Configurer `AddProblemDetails()` + `IExceptionHandler` retournant systématiquement le format **RFC 7807 (`application/problem+json`)**.
  5. Configurer les ASP.NET Core Health Checks `/api/v1/health/live` et `/api/v1/health/ready` (vérification PostgreSQL/PostGIS) + Swagger/OpenAPI 3.1.
- **Critère d'acceptation :** L'API démarre, `/swagger` expose OpenAPI 3.1, une erreur 404/422 renvoie un `ProblemDetails` RFC 7807 valide avec `requestId`.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~HealthAndErrorsTests`.

#### `MOD-01-T03` — Squelette Frontend TypeScript (React + Vite) et Design System de base
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-00-T03`.
- **Livrables / Fichiers :** `frontend/package.json`, `frontend/tsconfig.json`, `frontend/vite.config.ts`, `frontend/src/App.tsx`, `frontend/src/components/Layout.tsx`.
- **Étapes pas-à-pas :**
  1. Initialiser un projet React 18 + TypeScript (mode `strict: true`) + Vite.
  2. Configurer le système de styles (Tailwind CSS ou CSS Modules) avec des **polices embarquées localement** (aucun appel Google Fonts / CDN externe).
  3. Installer le routeur (`react-router-dom`), le client HTTP (`axios` ou wrapper `fetch` typé), le client temps réel (`@microsoft/signalr`), le gestionnaire d'état (`zustand` + `@tanstack/react-query`) et les outils qualité (`eslint`, `prettier`, `vitest`).
  4. Créer le composant `ClassificationBanner` affichant en permanence le bandeau paramétré par l'instance.
  5. Créer la mise en page globale (barre supérieure, menu latéral adaptatif 1366×768 et 1920×1080, zone notifications/toasts).
- **Critère d'acceptation :** `npm run build`, `npm run lint` et `npm run test` passent sans erreur ; zéro requête réseau externe détectée dans DevTools.
- **Vérification :** Inspection onglet Réseau navigateur + exécution des scripts npm.

#### `MOD-01-T04` — Dockerfiles multi-stage sécurisés (utilisateurs non-root)
- **Rôle :** DevOps | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-01-T02`, `MOD-01-T03`.
- **Livrables / Fichiers :** `infra/docker/backend.Dockerfile`, `infra/docker/frontend.Dockerfile`, `.dockerignore`.
- **Étapes pas-à-pas :**
  1. Rédiger `backend.Dockerfile` en 2 étapes (`mcr.microsoft.com/dotnet/sdk:8.0` pour `dotnet publish -c Release` → `mcr.microsoft.com/dotnet/aspnet:8.0` avec utilisateur non-root `app` / `mtss` et port `8080`).
  2. Rédiger `frontend.Dockerfile` en 2 étapes (*build Node* → *static artifacts* servis par Nginx non-root ou montés dans le conteneur Nginx).
  3. Ajouter des instructions `HEALTHCHECK` natives dans les Dockerfiles.
  4. Épingler les tags d'images de base exacts (`mcr.microsoft.com/dotnet/sdk:8.0`, `mcr.microsoft.com/dotnet/aspnet:8.0`, `node:20-alpine`, `postgis/postgis:16-3.4-alpine`, `nginx:1.27-alpine`).
- **Critère d'acceptation :** Les deux images se construisent proprement et les processus tournent sous UID non-root (`id -u != 0`).
- **Vérification :** `docker build` + inspection `docker run --rm ... id`.

#### `MOD-01-T05` — Orchestration `docker-compose.yml` et gestion des variables d'environnement
- **Rôle :** DevOps | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-01-T04`.
- **Livrables / Fichiers :** `infra/docker-compose.yml`, `infra/docker-compose.dev.yml`, `infra/.env.example`.
- **Étapes pas-à-pas :**
  1. Définir les services : `db` (PostgreSQL/PostGIS), `backend` (ASP.NET Core .NET 8), `frontend` (build ou dev server), `tileserver` (prêt pour `MOD-08`), `nginx` (reverse proxy).
  2. Créer deux réseaux Docker isolés : `public_net` (nginx) et `internal_net` (backend, db, tileserver — **PostgreSQL jamais exposé sur l'hôte en mode labo**).
  3. Déclarer des volumes nommés (`pg_data`, `mtss_uploads`, `mtss_backups`) et les `healthcheck` avec `depends_on: condition: service_healthy`.
  4. Définir des limites de ressources (`mem_limit`, `cpus`) réalistes pour éviter l'épuisement de l'hôte.
  5. Documenter chaque variable dans `infra/.env.example` sans jamais commiter de vrai secret.
- **Critère d'acceptation :** `docker compose up -d` démarre tous les services en état `healthy` en moins de 60 secondes.
- **Vérification :** `docker compose ps` + appel `GET /api/v1/health/ready` retournant `200 OK`.

#### `MOD-01-T06` — Configuration Nginx (reverse proxy, HTTPS LAN, SignalR WebSocket et en-têtes sécurité)
- **Rôle :** DevOps | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-01-T05`.
- **Livrables / Fichiers :** `infra/nginx/nginx.conf`, `infra/nginx/conf.d/mtss.conf`, `infra/scripts/generate_dev_certs.sh`.
- **Étapes pas-à-pas :**
  1. Créer un script générant une autorité locale / certificats TLS auto-signés pour le développement et le LAN interne.
  2. Configurer Nginx : redirection HTTP (80) → HTTPS (443), protocoles TLS 1.2/1.3 uniquement, et `ForwardedHeaders` côté Kestrel/ASP.NET Core.
  3. Router `/` vers le SPA Frontend (`try_files $uri /index.html`), `/api/` vers ASP.NET Core, `/tiles/` vers le serveur de tuiles local, et `/hubs/` (SignalR) vers ASP.NET Core avec `proxy_http_version 1.1`, `Upgrade`, `Connection $connection_upgrade`, `proxy_cache off`, `proxy_buffering off` et `proxy_read_timeout 3600s`.
  4. Ajouter les en-têtes de sécurité (`X-Content-Type-Options`, `X-Frame-Options: DENY`, `Referrer-Policy`, `CSP` compatible Leaflet/CesiumJS).
  5. Limiter `client_max_body_size` (ex. `25M` pour GeoJSON/pièces jointes) et activer la compression gzip/brotli sur les assets statiques et GeoJSON.
- **Critère d'acceptation :** Le SPA, `/api/v1/health/ready` et la négociation/upgrade SignalR WebSocket répondent via `https://localhost`.
- **Vérification :** `nginx -t` + requêtes `curl -k` sur `/` et `/api/v1/health/ready`.

#### `MOD-01-T07` — Pipeline CI automatisé (lint, compilation stricte, tests, audit dépendances)
- **Rôle :** DevOps | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-01-T05`.
- **Livrables / Fichiers :** `.github/workflows/ci.yml` (ou `.gitlab-ci.yml`) + script local `infra/scripts/run_ci_local.sh`.
- **Étapes pas-à-pas :**
  1. Définir le job `backend-quality` : `dotnet format --verify-no-changes`, `dotnet build -c Release --warnaserror`, `dotnet test` (xUnit + Testcontainers PostGIS).
  2. Définir le job `frontend-quality` : `eslint`, `tsc --noEmit`, `vitest run`, `vite build`.
  3. Définir le job `docker-build` : vérification de la construction des images Docker sans erreur.
  4. Fournir `run_ci_local.sh` pour pouvoir exécuter exactement les mêmes contrôles sur un serveur LAN isolé sans Internet.
- **Critère d'acceptation :** La CI passe au vert sur une PR de test et échoue volontairement si un test unitaire ou une règle lint est cassée.
- **Vérification :** Exécution complète de `run_ci_local.sh`.

---

### Module `MOD-02` — Modélisation PostgreSQL/PostGIS, EF Core 8, Migrations et Seeding

> **Objectif :** traduire intégralement le modèle de données MTSS en entités EF Core 8 / Npgsql / NetTopologySuite robustes, indexées, migrables et pré-remplies d'un scénario fictif complet de démonstration.  
> **Responsable principal :** Backend / Ingénieur BDD-SIG | **Charge totale :** 8,0 JH | **Prérequis :** `MOD-01`.

#### `MOD-02-T01` — Configuration `MtssDbContext`, Npgsql + NetTopologySuite et EF Core Migrations
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-01-T05`.
- **Livrables / Fichiers :** `backend/src/MTSS.Infrastructure/Persistence/MtssDbContext.cs`, `backend/src/MTSS.Domain/Common/BaseEntity.cs`, `backend/src/MTSS.Infrastructure/Persistence/Migrations/0001_EnableExtensions.cs`.
- **Étapes pas-à-pas :**
  1. Configurer `AddDbContext<MtssDbContext>` avec `UseNpgsql(connStr, o => o.UseNetTopologySuite())`, conventions de nommage `snake_case` (`EFCore.NamingConventions`) et pool Npgsql dimensionné.
  2. Définir les classes/interfaces de base `BaseEntity` (`Guid Id`), `IAuditableEntity` (`DateTimeOffset CreatedAt/UpdatedAt`), `ISoftDeletable` et `IClassifiedEntity` (`ClassificationLevel`).
  3. Configurer `modelBuilder.HasPostgresExtension("postgis")` et `pgcrypto` dans `OnModelCreating`.
  4. Créer la migration initiale `0001_EnableExtensions` et tester la génération de script SQL idempotent (`dotnet ef migrations script --idempotent`).
- **Critère d'acceptation :** `dotnet ef database update` et le retour arrière (`dotnet ef database update 0`) s'exécutent proprement sans erreur.
- **Vérification :** `dotnet ef database update` puis requête `SELECT PostGIS_Version();`.

#### `MOD-02-T02` — Modèles ORM Identité, RBAC et Sessions
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-02-T01`.
- **Livrables / Fichiers :** `backend/src/MTSS.Domain/Entities/Identity.cs`, migration EF `0002_IdentityRbac`.
- **Étapes pas-à-pas :**
  1. Créer la table `users` (`id UUID`, `email UNIQUE`, `username UNIQUE`, `password_hash`, `full_name`, `is_active`, `failed_login_attempts`, `locked_until`, `clearance_level`, timestamps).
  2. Créer `roles` (`scope` ENUM `system`/`exercise`), `permissions` (`code UNIQUE`, `resource`, `action`), `role_permissions` (PK composite), `user_roles` (rôles système globaux).
  3. Créer `user_sessions` (`id`, `user_id`, `refresh_token_hash UNIQUE`, `ip_address`, `user_agent`, `expires_at`, `revoked_at`, `replaced_by_session_id`).
  4. Ajouter les contraintes `CHECK`, `NOT NULL`, politiques `ON DELETE RESTRICT/CASCADE` et index de recherche.
- **Critère d'acceptation :** Toutes les contraintes d'unicité et d'intégrité référentielle sont validées par tests SQL/ORM.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~IdentityModelsTests`.

#### `MOD-02-T03` — Modèles ORM Organisations, ORBAT, Scénarios et Exercices
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-02-T02`.
- **Livrables / Fichiers :** `backend/src/MTSS.Domain/Entities/Organization.cs`, `backend/src/MTSS.Domain/Entities/Scenario.cs`, `backend/src/MTSS.Domain/Entities/Exercise.cs`, migration EF `0003_OrgsScenariosExercises`.
- **Étapes pas-à-pas :**
  1. Créer `organizations` (`parent_id` auto-référencé, `code`, `echelon`, `org_type`, `side/camp`, `color_hex`, `symbol_code`, `classification_level`) et `organization_members`.
  2. Créer `scenarios` et `scenario_versions` (`version_number`, `is_frozen`, `initial_sim_time`, `default_bounds GEOMETRY(Polygon, 4326)`, `config_json JSONB`, `classification_level`, `UNIQUE(scenario_id, version_number)`).
  3. Créer `exercises` (`scenario_version_id`, `status` ENUM 6 états, `random_seed`, `sim_time`, `clock_speed`, `visibility_policy JSONB`, `classification_level`, `version_lock INT` pour verrouillage optimiste).
  4. Créer `participants` (`exercise_id`, `user_id`, `organization_id`, `is_active`, `last_seen_at`) et `exercise_roles` (association participant ↔ rôle d'exercice).
- **Critère d'acceptation :** Impossible d'inscrire deux fois le même utilisateur actif au même exercice ; l'emprise spatiale est stockée en SRID `4326`.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~ExerciseModelsTests`.

#### `MOD-02-T04` — Modèles ORM SIG, Entités, Ressources et Snapshots de simulation
- **Rôle :** Backend / SIG | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-02-T03`.
- **Livrables / Fichiers :** `backend/src/MTSS.Domain/Entities/MapLayer.cs`, `backend/src/MTSS.Domain/Entities/SimulationEntities.cs`, migration EF `0004_GisSimulation`.
- **Étapes pas-à-pas :**
  1. Créer `map_layers` (`scenario_version_id` ou `exercise_id`, `name`, `layer_type`, `source_type`, `geojson_data JSONB` ou géométries normalisées, `bbox GEOMETRY(Polygon, 4326)`, `style_json`, `z_index`, `attribution`, `license`).
  2. Créer `entities` (`exercise_id`, `organization_id`, `entity_type`, `status`, `geom GEOMETRY(GeometryZ, 4326)` ou `Geometry(Geometry, 4326)` + `altitude_m`, `heading_deg`, `speed_kmh`, `attributes JSONB`).
  3. Créer `resources` (`exercise_id`, `organization_id`, `entity_id`, `category`, `unit`, `quantity_total`, `quantity_available`, `alert_threshold`, `replenishment_delay_min`, contrainte `CHECK(quantity_available >= 0 AND quantity_available <= quantity_total)`).
  4. Créer `simulation_snapshots` (`exercise_id`, `event_seq`, `sim_time`, `state_blob JSONB`, `checksum_sha256`) et `simulation_logs` (`exercise_id`, `event_seq`, `sim_time`, `server_ts`, `event_type`, `actor_id`, `payload JSONB`, `UNIQUE(exercise_id, event_seq)`).
- **Critère d'acceptation :** Contrainte `UNIQUE(exercise_id, event_seq)` active et empêchant toute collision de séquence dans un exercice.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~SimulationModelsTests`.

#### `MOD-02-T05` — Modèles ORM MSEL, Canaux, Messagerie, SITREP et Pièces jointes
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-02-T03`.
- **Livrables / Fichiers :** `backend/src/MTSS.Domain/Entities/MselEvent.cs`, `backend/src/MTSS.Domain/Entities/CommsEntities.cs`, migration EF `0005_MselComms`.
- **Étapes pas-à-pas :**
  1. Créer `event_templates` (catalogue réutilisable : `category`, `title`, `default_payload JSONB`, `default_sla_minutes`).
  2. Créer `events` (injects MSEL : `exercise_id`, `template_id`, `trigger_type` `manual`/`scheduled`/`conditional`, `scheduled_sim_time`, `triggered_sim_time`, `status`, `sla_minutes`, `payload JSONB`, `created_by`).
  3. Créer `event_recipients` (`event_id`, `target_type`, `organization_id`, `user_id`, `acknowledged_at`, `acknowledged_sim_time`, `closed_at`).
  4. Créer `channels` (`exercise_id`, `channel_type` `general`/`organization`/`bilateral`/`excon`, `organization_id`), `messages` (`channel_id`, `sender_id`, `client_msg_id UNIQUE`, `priority`, `body`, `sim_time`, `search_vector TSVECTOR`), `reports` (SITREP typés `report_type`, `structured_data JSONB`, `status`, `related_event_id`) et `attachments` (`storage_key UUID`, `original_filename`, `mime_type`, `size_bytes`, `sha256`).
- **Critère d'acceptation :** L'index plein texte sur `messages.search_vector` est créé et l'idempotence `client_msg_id` bloque tout doublon.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~CommsModelsTests`.

#### `MOD-02-T06` — Modèles ORM Décisions, Tâches, Évaluations et Audit
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-02-T05`.
- **Livrables / Fichiers :** `backend/src/MTSS.Domain/Entities/CoordinationEntities.cs`, `backend/src/MTSS.Domain/Entities/EvaluationEntities.cs`, `backend/src/MTSS.Domain/Entities/AuditLog.cs`, migration EF `0006_CoordinationEvalAudit`.
- **Étapes pas-à-pas :**
  1. Créer `decisions` (`exercise_id`, `organization_id`, `author_id`, `validator_id`, `decision_type`, `status`, `context_text`, `options_json JSONB`, `selected_option`, `resource_impact_json JSONB`, `related_event_id`, `related_report_id`).
  2. Créer `tasks` (`exercise_id`, `decision_id`, `organization_id`, `assignee_id`, `category`, `priority`, `status`, `due_sim_time`, `status_reason`), `task_dependencies` (`task_id`, `depends_on_task_id`, `CHECK(task_id <> depends_on_task_id)`) et `task_comments`.
  3. Créer `evaluations` (`exercise_id`, `evaluator_id`, `qualitative_rubric JSONB`, `instructor_notes`, `finalized_at`) et `evaluation_metrics` (`exercise_id`, `metric_code`, `formula_version`, `value_numeric`, `unit`, `weight`, `details_json JSONB`).
  4. Créer `audit_logs` (`id`, `occurred_at`, `actor_user_id`, `exercise_id`, `action`, `resource_type`, `resource_id`, `ip_address`, `request_id`, `before_json`, `after_json`, `outcome`) avec politique d'écriture seule côté applicatif.
- **Critère d'acceptation :** Toutes les liaisons croisées (`event → decision → task → resource`) sont représentées et indexées.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~CoordinationEvalModelsTests`.

#### `MOD-02-T07` — Optimisation des index PostgreSQL/PostGIS (GiST, GIN, composites)
- **Rôle :** Backend / BDD | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-02-T06`.
- **Livrables / Fichiers :** `backend/src/MTSS.Infrastructure/Persistence/Migrations/0007_IndexesAndConstraints.cs`.
- **Étapes pas-à-pas :**
  1. Ajouter les index spatiaux `USING GIST` sur `entities.geom`, `map_layers.bbox`, `scenario_versions.default_bounds`.
  2. Ajouter les index `USING GIN` sur `messages.search_vector` et les colonnes `JSONB` filtrées fréquemment.
  3. Ajouter les index composites multi-tenant par exercice : `(exercise_id, event_seq)`, `(exercise_id, status)`, `(channel_id, created_at DESC)`, `(exercise_id, organization_id)`.
  4. Exécuter `EXPLAIN ANALYZE` sur les 5 requêtes critiques (entités dans une bbox, rattrapage `after_seq`, fil messages récents, injects dus).
- **Critère d'acceptation :** Les requêtes spatiales et de rattrapage utilisent systématiquement les index (`Index Scan` / `Bitmap Index Scan`).
- **Vérification :** Script de benchmark SQL sur 10 000 lignes générées.

#### `MOD-02-T08` — Commande de *seeding* idempotent (données fictives complètes de démonstration)
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-02-T07`.
- **Livrables / Fichiers :** `backend/src/MTSS.Infrastructure/Persistence/Seed/DemoDataSeeder.cs`, `backend/src/MTSS.Cli/Commands/SeedDemoCommand.cs`, `infra/scripts/seed_demo.sh`.
- **Étapes pas-à-pas :**
  1. Alimenter les rôles système (`admin`, `instructor`, `user`), les rôles d'exercice (`excon`, `coordinator`, `participant`, `observer`) et le catalogue exhaustif des permissions.
  2. Créer 8 comptes fictifs de démonstration (1 admin, 1 instructeur/EXCON, 2 coordinateurs, 3 participants, 1 observateur).
  3. Créer une arborescence ORBAT fictive (1 Commandement de théâtre, 3 organisations/unités subordonnées).
  4. Créer 1 scénario complet versionné (`v1.0`) incluant zone géographique fictive, 15 entités, 12 ressources, 10 modèles d'injects MSEL et 1 exercice prêt à lancer.
  5. Garantir l'idempotence totale (ré-exécuter le script ne crée aucun doublon).
- **Critère d'acceptation :** Deux exécutions consécutives de `dotnet run --project backend/src/MTSS.Cli -- seed-demo` produisent exactement le même nombre d'enregistrements sans erreur.
- **Vérification :** Exécution double du seeder + requête de comptage par table.

---

## ÉTAPE 2 — IDENTITÉ, SÉCURITÉ, ORBAT & CYCLE DE VIE DES EXERCICES

---

### Module `MOD-03` — Authentification sécurisée et cycle de vie des sessions

> **Objectif :** sécuriser intégralement l'accès à la plateforme (Argon2id, JWT court terme, refresh tokens rotatifs en cookie `HttpOnly`, anti-brute-force et écran de connexion `SCR-01`).  
> **Responsable principal :** Backend / Frontend | **Charge totale :** 6,5 JH | **Prérequis :** `MOD-02`.

#### `MOD-03-T01` — Service de hachage Argon2id et validateur de politique de mots de passe
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-02-T02`.
- **Livrables / Fichiers :** `backend/src/MTSS.Infrastructure/Security/Argon2PasswordHasher.cs`, `backend/tests/MTSS.UnitTests/Unit/PasswordsTests.cs`.
- **Étapes pas-à-pas :**
  1. Configurer `Konscious.Security.Cryptography.Argon2id` avec des paramètres recommandés OWASP (`Iterations>=2`, `MemorySize>=19456`, `DegreeOfParallelism=1`, sel cryptographique `RandomNumberGenerator.GetBytes(16)`).
  2. Implémenter `IPasswordHasherService` (`HashPassword()`, `VerifyPassword()`, `NeedsRehash()`) avec comparaison en temps constant (`CryptographicOperations.FixedTimeEquals`).
  3. Implémenter un validateur de politique (longueur min 12 caractères, classes de caractères, rejet mot de passe = email/username).
  4. Vérifier que le temps de vérification est constant afin de limiter l'énumération d'utilisateurs (vérification factice si compte inconnu).
- **Critère d'acceptation :** Aucun mot de passe en clair n'est stocké ni journalisé ; un mot de passe faible est rejeté avec `422`.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~PasswordsTests`.

#### `MOD-03-T02` — Émission et validation JWT (access token) + refresh token rotatif `HttpOnly`
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-03-T01`.
- **Livrables / Fichiers :** `backend/src/MTSS.Infrastructure/Security/JwtTokenService.cs`.
- **Étapes pas-à-pas :**
  1. Définir la structure du JWT d'accès (`sub`, `jti`, `iat`, `exp` = 15 min, `roles`, `clearance_level`, algorithme `HS256` ou `EdDSA` configurable).
  2. Générer des refresh tokens cryptographiques opaques (`RandomNumberGenerator.GetBytes(48)` encodés Base64Url), stocker uniquement leur `SHA-256` dans `user_sessions`.
  3. Implémenter la **rotation stricte** lors du `/refresh` : création d'une nouvelle session, révocation de l'ancienne ; si un refresh token déjà révoqué est rejoué, **révoquer toute la famille de sessions** de l'utilisateur (détection de vol de token).
  4. Poser le refresh token uniquement dans un cookie `HttpOnly; Secure; SameSite=Strict; Path=/api/v1/auth`.
- **Critère d'acceptation :** Un refresh token expiré, altéré ou déjà utilisé retourne `401` et déclenche la révocation de session en cas de réutilisation.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~TokenRotationTests`.

#### `MOD-03-T03` — Protection anti-brute-force (rate limiting et verrouillage temporaire)
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-03-T02`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Security/RateLimitingExtensions.cs`, `backend/src/MTSS.Application/Auth/AuthService.cs`.
- **Étapes pas-à-pas :**
  1. Configurer le middleware natif ASP.NET Core `AddRateLimiter` (fenêtre glissante par IP et par compte sur `/api/v1/auth/login` : 10 requêtes/minute → `429 Too Many Requests` avec `Retry-After`).
  2. Incrémenter `users.failed_login_attempts` à chaque échec ; après 5 échecs consécutifs, positionner `locked_until = now + 15 min`.
  3. Réinitialiser le compteur à `0` dès une connexion valide.
  4. Retourner un message d'erreur générique (`Identifiants invalides ou compte temporairement verrouillé`) sans divulguer l'existence du compte.
- **Critère d'acceptation :** 5 mauvais mots de passe consécutifs verrouillent le compte pendant 15 minutes et créent 5 entrées `FAILED_LOGIN` dans `audit_logs`.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~BruteforceTests`.

#### `MOD-03-T04` — Endpoints REST `/api/v1/auth/*` (login, refresh, logout, logout-all, me)
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-03-T03`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Controllers/V1/AuthController.cs`, `backend/src/MTSS.Application/Auth/AuthDtos.cs`.
- **Étapes pas-à-pas :**
  1. `POST /api/v1/auth/login` (`EP-AUTH-01`) : valide les identifiants, vérifie `is_active` et `locked_until`, émet access token + cookie refresh, trace `LOGIN_SUCCESS`.
  2. `POST /api/v1/auth/refresh` (`EP-AUTH-02`) : lit le cookie refresh, applique la rotation et renvoie un nouvel access token.
  3. `POST /api/v1/auth/logout` (`EP-AUTH-03`) : révoque la session courante et efface le cookie.
  4. `POST /api/v1/auth/logout-all` (`EP-AUTH-04`) : révoque toutes les sessions actives de l'utilisateur.
  5. `GET /api/v1/auth/me` (`EP-AUTH-05`) : retourne le profil courant, ses rôles système et ses exercices actifs.
  6. `POST /api/v1/auth/change-password` (`EP-AUTH-06`) : vérifie l'ancien mot de passe, applique la politique, révoque les autres sessions.
- **Critère d'acceptation :** Tous les endpoints sont documentés dans OpenAPI 3.1 et couverts par des tests API positifs et négatifs.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~AuthEndpointsTests`.

#### `MOD-03-T05` — Commande CLI sécurisée de bootstrap du premier compte administrateur
- **Rôle :** Backend / DevOps | **Priorité :** `MUST` | **Charge :** 0,5 JH | **Prérequis :** `MOD-03-T01`.
- **Livrables / Fichiers :** `backend/src/MTSS.Cli/Commands/BootstrapAdminCommand.cs`, `infra/scripts/bootstrap_admin.sh`.
- **Étapes pas-à-pas :**
  1. Créer une commande CLI exécutable dans le conteneur backend (`dotnet MTSS.Cli.dll bootstrap-admin`).
  2. Lire le mot de passe initial de manière sécurisée (invite interactive masquée ou variable d'environnement éphémère) sans jamais le laisser en clair dans les logs.
  3. Refuser d'écraser un administrateur existant sauf option explicite `--force-reset`.
  4. Journaliser l'événement `ADMIN_BOOTSTRAPPED` dans `audit_logs`.
- **Critère d'acceptation :** Sur une base vierge, le script crée un unique compte administrateur opérationnel et refuse une seconde exécution involontaire.
- **Vérification :** Test d'exécution CLI sur base vierge puis relance.

#### `MOD-03-T06` — Client HTTP Frontend avec auto-refresh silencieux et store d'authentification
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-03-T04`, `MOD-01-T03`.
- **Livrables / Fichiers :** `frontend/src/api/client.ts`, `frontend/src/stores/authStore.ts`.
- **Étapes pas-à-pas :**
  1. Stocker l'access token **uniquement en mémoire** (jamais en `localStorage` pour limiter l'impact XSS).
  2. Ajouter un intercepteur HTTP qui, sur réponse `401`, déclenche un unique appel `/api/v1/auth/refresh` (verrou de concurrence pour éviter les rafraîchissements parallèles) puis rejoue la requête initiale.
  3. Rediriger proprement vers `/login` avec nettoyage complet des stores si le refresh échoue.
  4. Gérer l'état de chargement initial au rechargement de page (`bootstrapSession()`).
- **Critère d'acceptation :** L'expiration de l'access token est totalement transparente pour l'utilisateur tant que sa session refresh est valide.
- **Vérification :** Tests unitaires Vitest simulant une réponse `401` suivie d'un refresh `200`.

#### `MOD-03-T07` — Écran de connexion et changement de mot de passe (`SCR-01`)
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-03-T06`.
- **Livrables / Fichiers :** `frontend/src/pages/LoginPage.tsx`, `frontend/src/features/auth/ChangePasswordModal.tsx`.
- **Étapes pas-à-pas :**
  1. Construire le formulaire de connexion accessible (labels explicites, navigation clavier, bouton afficher/masquer mot de passe, état chargement).
  2. Afficher le bandeau d'avertissement / niveau de classification configuré sur l'instance.
  3. Gérer proprement les erreurs (`401`, `429` avec décompte de délai, indisponibilité serveur).
  4. Après connexion réussie, rediriger vers `SCR-02` (tableau de bord) ou directement vers la sélection d'exercice.
  5. Ajouter la modale de changement de mot de passe avec indicateur de conformité en direct.
- **Critère d'acceptation :** Un utilisateur se connecte, rafraîchit la page sans perdre sa session et se déconnecte proprement.
- **Vérification :** Test E2E Playwright `frontend/src/tests/e2e/auth.spec.ts`.

---

### Module `MOD-04` — Utilisateurs, RBAC à deux niveaux et cloisonnement

> **Objectif :** imposer côté serveur un contrôle d'accès granulaire (rôles système + rôles par exercice), empêcher tout accès croisé (anti-IDOR) et tracer toutes les actions sensibles.  
> **Responsable principal :** Backend / Frontend | **Charge totale :** 6,5 JH | **Prérequis :** `MOD-03`.

#### `MOD-04-T01` — Catalogue exhaustif des permissions et matrice RBAC en code
- **Rôle :** Backend / Architecte | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-03-T04`.
- **Livrables / Fichiers :** `backend/src/MTSS.Domain/Security/Permissions.cs`.
- **Étapes pas-à-pas :**
  1. Déclarer sous forme d'`Enum` toutes les permissions atomiques (`users:manage`, `scenarios:write`, `exercises:control`, `msel:trigger`, `tasks:approve`, `audit:read`, etc.).
  2. Mapper les rôles système (`admin`, `instructor`, `user`) et les rôles d'exercice (`excon`, `coordinator`, `participant`, `observer`) à leurs permissions exactes.
  3. Synchroniser ce référentiel avec le script de seeding `MOD-02-T08`.
- **Critère d'acceptation :** Chaque action métier du cahier des charges correspond à une permission typée unique sans chaîne magique dupliquée.
- **Vérification :** Test unitaire vérifiant que toutes les permissions du code existent en BDD après seed.

#### `MOD-04-T02` — Politiques d'autorisation ASP.NET Core RBAC/ABAC et isolation inter-exercices
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-04-T01`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Security/ExercisePermissionHandler.cs`, `backend/src/MTSS.Api/Security/PermissionPolicyProvider.cs`.
- **Étapes pas-à-pas :**
  1. Implémenter `ICurrentUserService` extrayant les claims JWT validés et vérifiant l'état actif du compte.
  2. Implémenter un `IAuthorizationPolicyProvider` + `IAuthorizationHandler` pour les permissions système (`[Authorize(Policy = "Perm:users:manage")]`).
  3. Implémenter `ExercisePermissionHandler` résolvant `exerciseId`, vérifiant l'appartenance active à cet exercice (anti-IDOR), le niveau d'habilitation (`clearance_level >= exercise.classification_level`) et le rôle d'exercice.
  4. Retourner `403 Forbidden` (RFC 7807) et enregistrer une alerte `ACCESS_DENIED` dans `audit_logs` à chaque refus.
- **Critère d'acceptation :** Un participant de l'exercice A ne peut lire ni modifier aucune ressource de l'exercice B même en connaissant son UUID.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~RbacIsolationTests`.

#### `MOD-04-T03` — Service centralisé de journalisation d'audit (`AuditService`)
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-02-T06`.
- **Livrables / Fichiers :** `backend/src/MTSS.Infrastructure/Audit/AuditService.cs`.
- **Étapes pas-à-pas :**
  1. Créer `AuditService.record(actor, action, resource_type, resource_id, before, after, exercise_id, outcome)` capturant IP et `request_id`.
  2. Filtrer/masquer automatiquement les champs sensibles (`password`, `password_hash`, `token`) avant sérialisation JSON.
  3. Garantir que les écritures d'audit participent à la transaction métier (ou sont persistées même en cas de refus `403`/`401`).
- **Critère d'acceptation :** Aucun secret n'apparaît dans `audit_logs` ; toute tentative de modification/suppression d'un log d'audit est interdite par l'API.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~AuditServiceTests`.

#### `MOD-04-T04` — API REST CRUD des comptes utilisateurs et réinitialisation administrateur
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-04-T02`, `MOD-04-T03`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Controllers/V1/UsersController.cs`, `backend/src/MTSS.Application/Users/UserService.cs`, `backend/src/MTSS.Application/Users/UserDtos.cs`.
- **Étapes pas-à-pas :**
  1. `GET /api/v1/users` (pagination, recherche nom/email, filtre actif/rôle).
  2. `POST /api/v1/users` (création compte par admin avec mot de passe temporaire + attribution rôles système + niveau d'habilitation).
  3. `PATCH /api/v1/users/{id}` (modification profil, rôles, activation/désactivation ; interdire à un admin de désactiver le dernier admin actif).
  4. `POST /api/v1/users/{id}/reset-password` (réinitialisation sécurisée + révocation immédiate de toutes les sessions actives du compte).
  5. Tracer chaque opération dans `audit_logs` avec différentiel `before`/`after`.
- **Critère d'acceptation :** La désactivation d'un utilisateur coupe immédiatement ses sessions ; impossible de supprimer/désactiver le dernier administrateur.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~UsersCrudTests`.

#### `MOD-04-T05` — Gardes de routes et masquage conditionnel RBAC côté Frontend
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-03-T06`, `MOD-04-T04`.
- **Livrables / Fichiers :** `frontend/src/components/ProtectedRoute.tsx`, `frontend/src/components/Can.tsx`.
- **Étapes pas-à-pas :**
  1. Créer `ProtectedRoute` vérifiant l'authentification et les permissions système/exercice avant d'afficher une page (écran `403 Accès refusé` dédié).
  2. Créer le composant déclaratif `<Can permission="exercises:control">...</Can>` pour n'afficher que les contrôles autorisés (en complément du contrôle serveur qui reste l'unique autorité).
  3. Synchroniser la liste des permissions de l'exercice courant dès l'entrée dans un exercice.
- **Critère d'acceptation :** Un observateur ne voit aucun bouton de mutation ou de pilotage EXCON dans l'interface.
- **Vérification :** Tests Vitest sur `ProtectedRoute` et `Can`.

#### `MOD-04-T06` — Tableau de bord général d'accueil par profil (`SCR-02`)
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-04-T05`.
- **Livrables / Fichiers :** `frontend/src/pages/DashboardPage.tsx`, `frontend/src/features/admin/UsersManagementTab.tsx`.
- **Étapes pas-à-pas :**
  1. Construire `SCR-02` affichant selon le rôle : mes exercices en cours / à venir, raccourcis rapides (Créer scénario pour instructeur, Rejoindre salle pour participant, Console admin pour administrateur).
  2. Gérer les 4 états : nominal, vide (message guidant l'utilisateur), chargement (squelettes) et erreur réseau.
  3. Créer l'écran de gestion des utilisateurs (liste filtrable, création, activation/désactivation, reset mot de passe).
- **Critère d'acceptation :** L'affichage s'adapte proprement en 1366×768 et 1920×1080 selon les 4 profils de test.
- **Vérification :** Tests Vitest + vérification manuelle multi-profils.

#### `MOD-04-T07` — Matrice automatisée de tests négatifs RBAC (`TEST-SEC-RBAC`)
- **Rôle :** QA / Backend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-04-T04`.
- **Livrables / Fichiers :** `backend/tests/MTSS.IntegrationTests/Security/RbacMatrixTests.cs`.
- **Étapes pas-à-pas :**
  1. Paramétrer une suite xUnit (`[Theory]`) croisant chaque rôle (`anonyme`, `participant`, `observer`, `coordinator`, `instructor/excon`, `admin`) contre les endpoints protégés.
  2. Vérifier systématiquement les statuts attendus (`401` sans token, `403` rôle insuffisant, `403` mauvais exercice, `403` habilitation insuffisante).
  3. Vérifier qu'une trace `ACCESS_DENIED` est écrite dans `audit_logs` pour chaque tentative refusée.
- **Critère d'acceptation :** 100 % des combinaisons interdites retournent `401`/`403` sans aucune fuite de données.
- **Vérification :** `dotnet test backend/MTSS.sln`.

---

### Module `MOD-05` — Organisations, Ordre de Bataille (ORBAT) et gestion des participants

> **Objectif :** modéliser la hiérarchie de commandement et l'ORBAT simulé, gérer les inscriptions d'exercice et contrôler les règles de visibilité inter-organisations.  
> **Responsable principal :** Backend / Frontend | **Charge totale :** 6,0 JH | **Prérequis :** `MOD-04`.

#### `MOD-05-T01` — Service et API CRUD des organisations et unités simulées
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-04-T02`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Controllers/V1/OrganizationsController.cs`, `backend/src/MTSS.Application/Organizations/OrganizationService.cs`, `backend/src/MTSS.Application/Organizations/OrganizationDtos.cs`.
- **Étapes pas-à-pas :**
  1. Implémenter `GET/POST/PATCH/DELETE /api/v1/organizations` (suppression logique si référencée par un exercice historique).
  2. Valider le code unique, l'échelon hiérarchique, le camp/côté (`side`), la couleur hexadécimale, le code symbole et le niveau de classification.
  3. Exposer un endpoint `/api/v1/organizations/tree` renvoyant la hiérarchie complète en arbre JSON prêt pour l'affichage.
- **Critère d'acceptation :** Création, édition et récupération d'une arborescence multi-niveaux fonctionnent en < 100 ms.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~OrganizationsTests`.

#### `MOD-05-T02` — Algorithme anti-cycle et requêtes hiérarchiques ORBAT (CTE récursives)
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-05-T01`.
- **Livrables / Fichiers :** `backend/src/MTSS.Infrastructure/Repositories/OrganizationRepository.cs`.
- **Étapes pas-à-pas :**
  1. Écrire une requête PostgreSQL `WITH RECURSIVE` vérifiant lors d'un rattachement (`parent_id`) que la cible n'est pas un descendant de l'organisation courante (ni elle-même).
  2. Écrire les helpers `get_subordinate_org_ids(org_id)` et `get_command_chain(org_id)` utilisés par les workflows de validation (`MOD-17`) et les règles de visibilité.
  3. Limiter la profondeur maximale (ex. 10 niveaux) pour prévenir toute dégénérescence.
- **Critère d'acceptation :** Toute tentative de boucle (`A → B → C → A`) est rejetée avec `409 Conflict`.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~OrbatCyclesTests`.

#### `MOD-05-T03` — Rattachement des utilisateurs aux organisations (`organization_members`)
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 0,5 JH | **Prérequis :** `MOD-05-T01`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Controllers/V1/OrganizationsController.cs` (sous-routes `/members`).
- **Étapes pas-à-pas :**
  1. Implémenter `POST /api/v1/organizations/{id}/members` et `DELETE /api/v1/organizations/{id}/members/{user_id}`.
  2. Gérer la fonction/poste au sein de l'organisation et l'organisation principale d'un utilisateur.
  3. Tracer les ajouts et retraits dans `audit_logs`.
- **Critère d'acceptation :** Un utilisateur peut être rattaché, listé et retiré sans erreur d'intégrité.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~OrgMembersTests`.

#### `MOD-05-T04` — Inscription, rôles contextuels et retrait des participants d'un exercice
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-05-T03`, `MOD-02-T03`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Controllers/V1/ParticipantsController.cs`, `backend/src/MTSS.Application/Exercises/ParticipantService.cs`.
- **Étapes pas-à-pas :**
  1. Implémenter `GET/POST/PATCH/DELETE /api/v1/exercises/{exercise_id}/participants`.
  2. Lors de l'inscription, assigner l'organisation d'exercice et un ou plusieurs `exercise_roles` (`excon`, `coordinator`, `participant`, `observer`).
  3. Vérifier la compatibilité d'habilitation (`user.clearance_level >= exercise.classification_level`).
  4. En cas de retrait en cours d'exercice, passer `is_active = false` afin de préserver intégralement l'historique des messages, tâches et décisions passés.
- **Critère d'acceptation :** Le retrait d'un participant lui coupe l'accès immédiat (`403`) tout en conservant intactes ses contributions dans l'AAR.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~ParticipantsTests`.

#### `MOD-05-T05` — Moteur de règles de visibilité inter-organisations (brouillard d'information)
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-05-T02`, `MOD-05-T04`.
- **Livrables / Fichiers :** `backend/src/MTSS.Application/Exercises/VisibilityService.cs`.
- **Étapes pas-à-pas :**
  1. Définir les modes de visibilité par exercice : `open` (COP entièrement partagée), `same_side` (unités du même camp), `hierarchy` (organisation + subordonnées), `custom_matrix` (matrice explicite `org_A voit org_B`).
  2. Garantir que les rôles `excon` et `observer` autorisés disposent d'une vue omnisciente (filtrable à volonté).
  3. Créer les filtres SQL réutilisables `filter_visible_entities(query, participant)` et `filter_visible_resources(query, participant)`.
- **Critère d'acceptation :** En mode cloisonné, une organisation A ne reçoit ni par REST ni par SignalR les entités masquées de l'organisation B.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~VisibilityRulesTests`.

#### `MOD-05-T06` — Interface graphique d'édition d'ORBAT et de gestion des participants
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-05-T04`, `MOD-04-T06`.
- **Livrables / Fichiers :** `frontend/src/features/orbat/OrbatTreeEditor.tsx`, `frontend/src/features/exercises/ParticipantsManager.tsx`.
- **Étapes pas-à-pas :**
  1. Construire la vue arborescente interactive de l'ORBAT (déplier/replier, créer sous-unité, modifier couleur/échelon, réattacher un parent avec retour erreur si cycle).
  2. Construire le panneau d'inscription des participants par exercice (ajout individuel ou par organisation, sélection du rôle d'exercice, badge de présence temps réel).
  3. Ajouter l'éditeur visuel des règles de visibilité inter-organisations.
- **Critère d'acceptation :** Un instructeur crée un ORBAT à 3 niveaux et inscrit 5 participants en moins de 2 minutes.
- **Vérification :** Tests composants Vitest + test manuel de bout en bout.

#### `MOD-05-T07` — Tests d'intégration isolation multi-exercices et ORBAT
- **Rôle :** QA / Backend | **Priorité :** `MUST` | **Charge :** 0,5 JH | **Prérequis :** `MOD-05-T05`, `MOD-05-T06`.
- **Livrables / Fichiers :** `backend/tests/MTSS.IntegrationTests/Integration/OrbatAndIsolationTests.cs`.
- **Étapes pas-à-pas :**
  1. Instancier deux exercices simultanés partageant certaines organisations mais avec des participants distincts.
  2. Vérifier l'absence totale de fuite de participants, d'entités ou de règles de visibilité entre les deux exercices.
- **Critère d'acceptation :** 100 % des assertions d'isolation passent.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~OrbatAndIsolationTests`.

---

### Module `MOD-06` — Éditeur de scénarios, versionnement immuable et import/export

> **Objectif :** permettre aux instructeurs de concevoir des scénarios complets, versionnés, validés avant lancement, duplicables et échangeables au format JSON (`SCR-03`, `SCR-04`).  
> **Responsable principal :** Backend / Frontend | **Charge totale :** 7,5 JH | **Prérequis :** `MOD-05`.

#### `MOD-06-T01` — API CRUD des scénarios et gestion des versions (`scenario_versions`)
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-05-T01`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Controllers/V1/ScenariosController.cs`, `backend/src/MTSS.Application/Scenarios/ScenarioService.cs`, `backend/src/MTSS.Application/Scenarios/ScenarioDtos.cs`.
- **Étapes pas-à-pas :**
  1. Implémenter `GET/POST/PATCH/DELETE /api/v1/scenarios` (avec filtres par titre, balises, statut archivé, classification).
  2. Implémenter `POST /api/v1/scenarios/{id}/versions` pour créer une nouvelle version (`v1.0`, `v1.1`, `v2.0`) en clonant la version précédente.
  3. Enforcer la règle d'**immutabilité stricte** : toute tentative de `PATCH`/`PUT` sur une version avec `is_frozen = true` (référencée par un exercice lancé ou terminé) retourne `409 Conflict` et propose de créer une nouvelle version.
- **Critère d'acceptation :** Modifier une version figée est impossible côté serveur ; créer `v1.1` depuis `v1.0` duplique fidèlement tout le paramétrage.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~ScenarioVersioningTests`.

#### `MOD-06-T02` — Configuration complète d'une version de scénario (ORBAT, emprise, entités, ressources, MSEL)
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-06-T01`.
- **Livrables / Fichiers :** `backend/src/MTSS.Application/Scenarios/ScenarioConfigDtos.cs`, `backend/src/MTSS.Application/Scenarios/ScenarioService.cs`.
- **Étapes pas-à-pas :**
  1. Structurer le contrat JSON validé d'une version de scénario : métadonnées pédagogiques, date/heure simulée de départ, durée cible, organisations sélectionnées, emprise géographique (`Polygon` WGS84), fonds/couches associées, entités initiales, dotations ressources et chronique MSEL initiale.
  2. Valider la cohérence des références internes (chaque entité/ressource référence une organisation présente dans le scénario ; coordonnées dans les bornes WGS84 `[-180,180] × [-90,90]`).
  3. Supporter la mise à jour incrémentale par onglet (métadonnées, ORBAT, carte, entités/ressources, MSEL) sans écraser les autres sections.
- **Critère d'acceptation :** Un scénario complet de 20 entités, 15 ressources et 10 injects est enregistré et relu sans perte.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~ScenarioConfigTests`.

#### `MOD-06-T03` — Moteur de validation pré-lancement des scénarios
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-06-T02`.
- **Livrables / Fichiers :** `backend/src/MTSS.Application/Scenarios/ScenarioValidator.cs`.
- **Étapes pas-à-pas :**
  1. Créer un validateur retournant une liste structurée de diagnostics (`errors` bloquants et `warnings` non bloquants) avec codes explicites.
  2. Contrôles bloquants obligatoires : titre et objectifs renseignés, ≥ 1 organisation participante, emprise géographique valide (`ST_IsValid`), entités aux coordonnées cohérentes, ressources `0 <= available <= total`, dates MSEL ≥ `initial_sim_time`, couches SIG accessibles.
  3. Exposer `POST /api/v1/scenarios/{id}/versions/{ver}/validate`.
- **Critère d'acceptation :** Un scénario incomplet échoue la validation avec la liste exacte des champs à corriger.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~ScenarioValidatorTests`.

#### `MOD-06-T04` — Duplication, archivage et import/export JSON normalisé de scénarios
- **Rôle :** Backend | **Priorité :** `SHOULD` | **Charge :** 1,0 JH | **Prérequis :** `MOD-06-T03`.
- **Livrables / Fichiers :** `backend/src/MTSS.Application/Scenarios/ScenarioImportExportService.cs`.
- **Étapes pas-à-pas :**
  1. Implémenter `POST /api/v1/scenarios/{id}/duplicate` et `POST /api/v1/scenarios/{id}/archive`.
  2. Implémenter `GET /api/v1/scenarios/{id}/versions/{ver}/export` produisant un paquet JSON versionné (`schema_version: "1.0"`, checksum SHA-256).
  3. Implémenter `POST /api/v1/scenarios/import` validant strictement le DTO via FluentValidation, régénérant de nouveaux UUID pour éviter toute collision, et journalisant l'import.
- **Critère d'acceptation :** Exporter un scénario puis le réimporter produit un scénario 100 % fonctionnel et validable sans erreur.
- **Vérification :** Test aller-retour `dotnet test backend/MTSS.sln --filter FullyQualifiedName~ScenarioImportExportTests`.

#### `MOD-06-T05` — Écran Catalogue et liste des scénarios (`SCR-03`)
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-06-T01`, `MOD-04-T06`.
- **Livrables / Fichiers :** `frontend/src/pages/ScenariosListPage.tsx`.
- **Étapes pas-à-pas :**
  1. Afficher la liste paginée des scénarios avec recherche, filtre par statut/balise/classification, badge version courante et indicateur de validité.
  2. Ajouter les actions rapides : Nouveau scénario, Éditer, Dupliquer, Exporter JSON, Importer JSON, Archiver, Créer un exercice.
  3. Implémenter les états vide, chargement et erreur.
- **Critère d'acceptation :** Un instructeur filtre, duplique et importe un scénario directement depuis `SCR-03`.
- **Vérification :** Tests Vitest + test d'intégration API.

#### `MOD-06-T06` — Écran Éditeur multi-onglets de scénario (`SCR-04`)
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 1,5 JH | **Prérequis :** `MOD-06-T05`, `MOD-06-T03`.
- **Livrables / Fichiers :** `frontend/src/pages/ScenarioEditorPage.tsx`, `frontend/src/features/scenarios/tabs/*`.
- **Étapes pas-à-pas :**
  1. Créer un éditeur structuré en 6 onglets : `Général`, `ORBAT & Visibilité`, `Zone & Couches SIG`, `Entités & Ressources`, `Chronique MSEL`, `Validation & Versions`.
  2. Détecter les modifications non sauvegardées (alerte avant départ de page) et passer l'éditeur en lecture seule si la version affichée est figée (`is_frozen = true`) avec bouton « Créer nouvelle version ».
  3. Afficher le panneau de diagnostics en direct (erreurs bloquantes cliquables ramenant à l'onglet concerné).
- **Critère d'acceptation :** Un instructeur crée un scénario complet de A à Z et obtient un rapport « Prêt pour instanciation » sans erreur.
- **Vérification :** Test E2E Playwright `scenario_creation.spec.ts`.

#### `MOD-06-T07` — Tests d'intégration complets du cycle de vie des scénarios
- **Rôle :** QA / Backend | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-06-T04`, `MOD-06-T06`.
- **Livrables / Fichiers :** `backend/tests/MTSS.IntegrationTests/Integration/ScenariosE2eTests.cs`.
- **Étapes pas-à-pas :**
  1. Tester le flux complet : création → édition → validation échouée → correction → validation réussie → gel lors d'instanciation → refus modification → création `v1.1` → export/import.
- **Critère d'acceptation :** 100 % des cas nominaux et d'erreur passent en CI.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~ScenariosE2eTests`.

---

### Module `MOD-07` — Instanciation et machine à états du cycle de vie des exercices

> **Objectif :** transformer une version de scénario validée en exercice opérationnel gouverné par une machine à états stricte, et poser le cadre de la Salle d'Exercice (`SCR-05`, `SCR-06`).  
> **Responsable principal :** Backend / Frontend | **Charge totale :** 5,5 JH | **Prérequis :** `MOD-06`.

#### `MOD-07-T01` — Service d'instanciation d'exercice depuis une version figée
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-06-T03`.
- **Livrables / Fichiers :** `backend/src/MTSS.Application/Exercises/ExerciseService.cs`, `backend/src/MTSS.Api/Controllers/V1/ExercisesController.cs`.
- **Étapes pas-à-pas :**
  1. Exposer `POST /api/v1/exercises` prenant `scenario_version_id`, titre, date prévue, `random_seed` (auto-générée si omise) et `visibility_policy`.
  2. Exécuter dans une **transaction atomique unique** : validation du scénario, passage de `scenario_version.is_frozen = true`, création de l'exercice en état `brouillon`, clonage des entités, ressources, couches, canaux par défaut et injects MSEL initiaux dans l'espace isolé de l'exercice.
  3. Inscrire automatiquement le créateur comme `excon` de l'exercice.
- **Critère d'acceptation :** En cas d'échec partiel, la transaction est annulée (*rollback* complet) sans laisser d'exercice orphelin.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~ExerciseInstantiationTests`.

#### `MOD-07-T02` — Machine à états formelle des exercices et verrouillage optimiste
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-07-T01`.
- **Livrables / Fichiers :** `backend/src/MTSS.Domain/Exercises/ExerciseStateMachine.cs`.
- **Étapes pas-à-pas :**
  1. Encoder explicitement la matrice des transitions autorisées :
     - `brouillon → prêt` (si checklist pré-lancement valide : ≥ 1 EXCON, ≥ 1 participant, scénario valide) ;
     - `prêt → en_cours` (démarrage horloge et moteur de simulation) ;
     - `en_cours → suspendu` et `suspendu → en_cours` (gel/reprise horloge) ;
     - `en_cours / suspendu → terminé` (arrêt définitif, snapshot final, déclenchement calcul métriques) ;
     - `terminé → archivé` (passage en lecture seule définitive).
  2. Utiliser `version_lock` (verrouillage optimiste SQL `WHERE version_lock = :expected`) pour éviter deux transitions concurrentes.
  3. Journaliser chaque transition dans `audit_logs` et `simulation_logs`.
- **Critère d'acceptation :** Toute transition non autorisée (ex. `brouillon → en_cours` ou `terminé → en_cours`) renvoie `409 Conflict`.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~ExerciseStateMachineTests`.

#### `MOD-07-T03` — API de checklist pré-lancement et résumé d'état d'exercice
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-07-T02`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Controllers/V1/ExercisesController.cs` (`/readiness`, `/summary`).
- **Étapes pas-à-pas :**
  1. Exposer `GET /api/v1/exercises/{id}/readiness` retournant les contrôles détaillés (scénario valide, participants affectés, rôles couverts, couches SIG prêtes, canaux créés).
  2. Exposer `GET /api/v1/exercises/{id}/summary` (statut, horloge, nombre participants, entités, tâches, événements ouverts).
- **Critère d'acceptation :** La checklist reflète en temps réel chaque prérequis manquant ou validé.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~ExerciseReadinessTests`.

#### `MOD-07-T04` — Écran Préparation et contrôle pré-lancement d'exercice (`SCR-05`)
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-07-T03`, `MOD-05-T06`.
- **Livrables / Fichiers :** `frontend/src/pages/ExercisePrepPage.tsx`.
- **Étapes pas-à-pas :**
  1. Regrouper sur un écran clair : résumé du scénario figé, gestion des participants & rôles (`MOD-05-T06`), réglage de visibilité, checklist de préparation (feux vert/rouge).
  2. Activer le bouton « Marquer Prêt » uniquement quand tous les feux bloquants sont verts, puis le bouton « Lancer l'exercice » (avec modale de confirmation).
- **Critère d'acceptation :** Un instructeur ne peut jamais lancer un exercice incomplet depuis l'IHM.
- **Vérification :** Test Vitest + test manuel.

#### `MOD-07-T05` — Squelette de la Salle d'Exercice unifiée (`SCR-06`)
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-07-T04`.
- **Livrables / Fichiers :** `frontend/src/pages/ExerciseRoomPage.tsx`, `frontend/src/stores/exerciseStore.ts`.
- **Étapes pas-à-pas :**
  1. Créer la mise en page workspace multi-panneaux redimensionnables : barre supérieure (nom exercice, statut, **horloge simulée vs réelle**, vitesse, statut connexion SignalR, bandeau classification), zone centrale (bascule Carte 2D / Carte 3D), panneau latéral à onglets (`MSEL`, `Messagerie & SITREP`, `Décisions & Tâches`, `Ressources`, `EXCON` si autorisé).
  2. Persister les préférences d'agencement des panneaux par utilisateur.
  3. Prévoir des points d'ancrage propres pour brancher les modules `MOD-09`, `MOD-10`, `MOD-14`..`MOD-18`.
- **Critère d'acceptation :** La salle d'exercice est fluide, lisible sur 1366×768 et 1920×1080, et charge le résumé d'exercice au montage.
- **Vérification :** Vérification visuelle multi-résolutions + test Vitest.

#### `MOD-07-T06` — Tests exhaustifs des transitions d'exercice et de concurrence
- **Rôle :** QA / Backend | **Priorité :** `MUST` | **Charge :** 0,5 JH | **Prérequis :** `MOD-07-T02`.
- **Livrables / Fichiers :** `backend/tests/MTSS.IntegrationTests/Integration/ExerciseLifecycleTests.cs`.
- **Étapes pas-à-pas :**
  1. Tester toutes les transitions valides et invalides de la machine à états.
  2. Simuler deux appels simultanés `POST /transition` avec le même `version_lock` et vérifier qu'un seul réussit (`200`) et que le second renvoie `409 Conflict`.
- **Critère d'acceptation :** Aucune transition illégale ni condition de course possible.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~ExerciseLifecycleTests`.

---

## ÉTAPE 3 — ENVIRONNEMENT GÉOGRAPHIQUE HORS LIGNE (SIG 2D & 3D)

---

### Module `MOD-08` — Pipeline SIG hors ligne, tuiles locales et validation spatiale PostGIS

> **Objectif :** garantir un fonctionnement cartographique **100 % autonome sur réseau local (LAN) sans accès Internet**, avec import sécurisé depuis QGIS, tuiles 2D/3D locales et requêtes spatiales PostGIS validées.  
> **Responsable principal :** Ingénieur SIG / Backend / DevOps | **Charge totale :** 7,0 JH | **Prérequis :** `MOD-02`, `MOD-06`.

#### `MOD-08-T01` — Préparation des couches de démonstration dans QGIS et workflow de publication
- **Rôle :** Ingénieur SIG | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-00-T05`.
- **Livrables / Fichiers :** `gis/qgis_projects/mtss_demo.qgz`, `gis/sample_geojson/*.geojson`, `gis/README_QGIS_WORKFLOW.md`.
- **Étapes pas-à-pas :**
  1. Créer dans QGIS un théâtre d'exercice fictif (zones d'intérêt, secteurs d'organisations, corridors logistiques, points d'intérêt, infrastructures génériques) sur une emprise cohérente.
  2. Reprojeter explicitement toutes les couches en **WGS84 (`EPSG:4326`)** et vérifier la validité topologique dans QGIS (*Vérifier la validité*).
  3. Exporter en GeoJSON (RFC 7946) proprement structuré avec propriétés normalisées (`name`, `category`, `code`, `description`).
  4. Documenter la procédure reproductible QGIS → export → import MTSS + attributions de licence.
- **Critère d'acceptation :** Toutes les couches d'exemple passent `ST_IsValid` dans PostGIS et s'affichent sans décalage sur le fond local.
- **Vérification :** Commande CLI `dotnet run --project backend/src/MTSS.Cli -- verify-geojson gis/sample_geojson`.

#### `MOD-08-T02` — Pack de tuiles 2D hors ligne (MBTiles / PMTiles) et service local de tuiles
- **Rôle :** Ingénieur SIG / DevOps | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-01-T05`, `MOD-08-T01`.
- **Livrables / Fichiers :** `infra/docker-compose.yml` (service `tileserver`), `infra/nginx/conf.d/mtss.conf` (route `/tiles/`), `gis/tiles/README.md`.
- **Étapes pas-à-pas :**
  1. Préparer un jeu de tuiles raster/vecteur local au format **MBTiles** ou **PMTiles** couvrant la zone de démonstration (niveaux de zoom 4 à 14, ex. fond Natural Earth + extrait OpenStreetMap autorisé avec attribution ODbL).
  2. Déployer un service léger local dans Docker Compose (ex. `Martin` ou `TileServer-GL Light` ou diffusion statique PMTiles via Nginx avec support HTTP `Range`).
  3. Exposer les tuiles exclusivement via Nginx sous `https://<host>/tiles/{z}/{x}/{y}.png` (ou `.pbf`) avec en-têtes `Cache-Control` optimisés.
  4. Vérifier que le chargement fonctionne lorsque l'accès Internet de la machine est physiquement coupé.
- **Critère d'acceptation :** Les tuiles 2D se chargent en < 100 ms sur LAN sans aucune requête sortante vers Internet.
- **Vérification :** Test `curl -k https://localhost/tiles/...` en mode réseau isolé.

#### `MOD-08-T03` — Pack d'assets 3D autonomes pour CesiumJS (zéro dépendance Cesium ion)
- **Rôle :** Ingénieur SIG / DevOps | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-08-T02`.
- **Livrables / Fichiers :** `gis/cesium_assets/imagery/`, `gis/cesium_assets/models/*.glb`, `infra/nginx/conf.d/mtss.conf` (route `/cesium-assets/`).
- **Étapes pas-à-pas :**
  1. Configurer le bundle statique de CesiumJS (`Workers`, `Assets`, `Widgets`, `ThirdParty`) servi localement par Nginx (jamais via CDN).
  2. Préparer une imagerie globale de base hors ligne (ex. Natural Earth II TMS) + les tuiles locales haute résolution de la zone d'exercice.
  3. Configurer le terrain par défaut sur **ellipsoïde WGS84** + option de terrain local `quantized-mesh` si disponible pour la zone.
  4. Fournir 5 à 8 modèles 3D génériques légers au format **glTF / GLB** (< 500 Ko chacun, libres de droits) pour les catégories d'entités (poste de commandement, véhicule, centre logistique, relais, infrastructure).
- **Critère d'acceptation :** CesiumJS s'initialise sans token Cesium ion et avec zéro erreur réseau `404`/`CORS` en mode déconnecté.
- **Vérification :** Ouverture console DevTools en mode Offline / LAN isolé.

#### `MOD-08-T04` — API d'import, de sanitisation et de validation stricte GeoJSON
- **Rôle :** Backend / SIG | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-02-T04`, `MOD-04-T02`.
- **Livrables / Fichiers :** `backend/src/MTSS.Infrastructure/Gis/GeoJsonValidator.cs`, `backend/src/MTSS.Api/Controllers/V1/MapLayersController.cs`.
- **Étapes pas-à-pas :**
  1. Implémenter `POST /api/v1/scenarios/{id}/versions/{ver}/layers` et `GET/PATCH/DELETE /api/v1/exercises/{id}/layers`.
  2. Contrôler la taille maximale du fichier (ex. 10 Mo par couche), le nombre maximal de features (ex. 5 000) et la conformité RFC 7946.
  3. Valider chaque géométrie avec **NetTopologySuite** (`GeoJsonReader` + `IsValidOp`) puis PostGIS (`ST_IsValid`, bornes `lon ∈ [-180,180]`, `lat ∈ [-90,90]`, rejet NaN/Infinity).
  4. Calculer automatiquement l'enveloppe (`ST_Envelope`) stockée dans `map_layers.bbox` et purger toute balise HTML/JS dans les propriétés textuelles (prévention XSS).
- **Critère d'acceptation :** Un GeoJSON auto-intersectant, hors bornes ou contenant `<script>` dans une propriété est rejeté (`422`) ou assaini avant stockage.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~GeojsonValidationTests`.

#### `MOD-08-T05` — API spatiale des entités, requêtes *bounding box* et contrôle de visibilité
- **Rôle :** Backend / SIG | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-08-T04`, `MOD-05-T05`.
- **Livrables / Fichiers :** `backend/src/MTSS.Infrastructure/Repositories/GisRepository.cs`, `backend/src/MTSS.Api/Controllers/V1/EntitiesController.cs`.
- **Étapes pas-à-pas :**
  1. Implémenter `GET /api/v1/exercises/{id}/entities?bbox=minLon,minLat,maxLon,maxLat&category=...&status=...&org_id=...` utilisant `ST_Intersects(geom, ST_MakeEnvelope(..., 4326))` (index GiST).
  2. Appliquer obligatoirement `filter_visible_entities(query, participant)` avant de renvoyer la `FeatureCollection` GeoJSON.
  3. Implémenter un endpoint d'exposition du catalogue des fonds de carte configurés (`GET /api/v1/gis/basemaps`) incluant URL locale, zoom min/max, attribution et licence.
- **Critère d'acceptation :** Une requête *bbox* sur 500 entités répond en < 50 ms et ne retourne jamais d'entité masquée par les règles de visibilité.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~SpatialQueriesTests`.

#### `MOD-08-T06` — Gestion des métadonnées cartographiques, attributions et licences
- **Rôle :** Backend / SIG | **Priorité :** `MUST` | **Charge :** 0,5 JH | **Prérequis :** `MOD-08-T04`.
- **Livrables / Fichiers :** `backend/src/MTSS.Application/Gis/GisDtos.cs`, `gis/basemaps_config.json`.
- **Étapes pas-à-pas :**
  1. Rendre obligatoires les champs `source_name`, `attribution_text` et `license_code` pour chaque fond de carte et couche importée.
  2. Exposer ces métadonnées dans l'API pour affichage automatique dans le contrôle d'attribution de Leaflet et de CesiumJS.
- **Critère d'acceptation :** Aucun fond de carte ne peut être activé sans chaîne d'attribution renseignée.
- **Vérification :** Test API vérifiant le rejet d'une configuration sans attribution.

#### `MOD-08-T07` — Batterie de tests SIG (coordonnées, géométries corrompues, mode déconnecté)
- **Rôle :** QA / Ingénieur SIG | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-08-T05`.
- **Livrables / Fichiers :** `backend/tests/MTSS.IntegrationTests/Sig/GisIntegrityTests.cs`, jeux de test `tests/fixtures/gis_invalid/*.geojson`.
- **Étapes pas-à-pas :**
  1. Constituer un jeu de 10 fichiers GeoJSON pièges (polygone en nœud papillon, latitude `95.0`, JSON tronqué, fichier > 10 Mo, payload XSS dans `properties.name`).
  2. Vérifier que chaque cas piège renvoie le code d'erreur RFC 7807 attendu sans erreur `500`.
  3. Vérifier la précision des coordonnées aller-retour (écart < `1e-6` degré entre entrée et lecture PostGIS).
- **Critère d'acceptation :** 100 % des tests d'intégrité spatiale passent.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~.Sig.`.

---

### Module `MOD-09` — Visualisation cartographique 2D (COP 2D avec Leaflet)

> **Objectif :** livrer une carte tactique et opérationnelle 2D fluide, interactive, entièrement fonctionnelle hors ligne et synchronisée avec le store applicatif (`SCR-07`).  
> **Responsable principal :** Frontend / SIG | **Charge totale :** 7,5 JH | **Prérequis :** `MOD-07`, `MOD-08`.

#### `MOD-09-T01` — Store cartographique partagé (`mapStore`) et intégration Leaflet TypeScript
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-07-T05`, `MOD-08-T05`.
- **Livrables / Fichiers :** `frontend/src/stores/mapStore.ts`, `frontend/src/features/map2d/LeafletMapView.tsx`.
- **Étapes pas-à-pas :**
  1. Concevoir `mapStore` (Zustand) comme **source unique de vérité partagée entre 2D et 3D** : `activeView` (`2d`/`3d`), `viewport` (`center`, `zoom`, `bounds`), `activeBasemapId`, `visibleLayerIds`, `layerOpacity`, `layerOrder`, `filters` (`category`, `status`, `orgId`, `searchQuery`), `selectedEntityId`.
  2. Intégrer `leaflet` (CSS et icônes bundlés localement — corriger la résolution d'URL des marqueurs par défaut de Vite/Leaflet).
  3. Connecter la carte à l'emprise initiale du scénario (`fitBounds`) et au redimensionnement automatique (`ResizeObserver` lors du redimensionnement des panneaux de `SCR-06`).
- **Critère d'acceptation :** La carte 2D s'affiche plein cadre sans tuiles grises lors des redimensionnements de panneaux.
- **Vérification :** Test manuel multi-résolutions + test Vitest `mapStore.test.ts`.

#### `MOD-09-T02` — Sélecteur de fonds de carte hors ligne et mode dégradé sans tuiles
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-09-T01`, `MOD-08-T02`.
- **Livrables / Fichiers :** `frontend/src/features/map2d/BasemapSwitcher.tsx`.
- **Étapes pas-à-pas :**
  1. Charger la liste des fonds de carte depuis `GET /api/v1/gis/basemaps` et basculer instantanément la `L.TileLayer` active.
  2. Afficher systématiquement l'attribution légale du fond actif.
  3. Écouter l'événement `tileerror` : si le serveur de tuiles est indisponible, afficher un bandeau discret *« Fond de tuiles indisponible — mode vecteurs seuls »* tout en maintenant les couches GeoJSON et entités 100 % utilisables.
- **Critère d'acceptation :** L'arrêt volontaire du conteneur `tileserver` ne plante pas la carte et les entités restent cliquables.
- **Vérification :** Test d'arrêt de `tileserver` en session active.

#### `MOD-09-T03` — Rendu des couches GeoJSON et des entités simulées avec symbologie claire
- **Rôle :** Frontend / SIG | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-09-T01`.
- **Livrables / Fichiers :** `frontend/src/features/map2d/EntityLayer2D.tsx`, `frontend/src/features/map2d/GeoJsonLayers2D.tsx`, `frontend/src/features/map2d/symbology.ts`.
- **Étapes pas-à-pas :**
  1. Définir une bibliothèque d'icônes SVG locales par type d'entité (PC, unité, logistique, relais, infrastructure) teintée par la couleur d'organisation avec badge de statut (disponible, en déplacement, dégradé, indisponible) et indicateur d'orientation (`heading_deg`).
  2. Utiliser le renderer Canvas de Leaflet (`L.canvas()`) pour les couches vectorielles denses afin de maintenir 60 FPS jusqu'à 500+ objets.
  3. Mettre à jour incrémentalement les positions des marqueurs existants sans recréer toute la couche à chaque tick de simulation.
- **Critère d'acceptation :** 300 entités mises à jour chaque seconde ne provoquent aucun scintillement ni chute de fluidité.
- **Vérification :** Benchmark navigateur avec jeu de 300 entités fictives.

#### `MOD-09-T04` — Gestionnaire de couches (visibilité, ordre z-index, opacité) et légende dynamique
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-09-T03`.
- **Livrables / Fichiers :** `frontend/src/features/map2d/LayerControlPanel.tsx`, `frontend/src/features/map2d/MapLegend.tsx`.
- **Étapes pas-à-pas :**
  1. Construire le tiroir Gestionnaire de couches : case à cocher visibilité, curseur d'opacité (`0–100 %`), boutons monter/descendre l'ordre d'empilement (`zIndex` via Leaflet Panes).
  2. Générer automatiquement la légende à partir des couches actives, des organisations présentes et des statuts d'entités (ne reposant pas uniquement sur la couleur : forme + libellé).
- **Critère d'acceptation :** Masquer une couche ou modifier son ordre se répercute immédiatement sur la carte et dans `mapStore`.
- **Vérification :** Test Vitest + test manuel interactif.

#### `MOD-09-T05` — Barre de filtres multicritères, recherche et fiches descriptives détaillées
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-09-T03`.
- **Livrables / Fichiers :** `frontend/src/features/map2d/MapFilterBar.tsx`, `frontend/src/features/map2d/EntityDetailDrawer.tsx`.
- **Étapes pas-à-pas :**
  1. Implémenter les filtres combinables : organisation/camp, catégorie d'entité, statut, champ recherche instantanée (nom/code) avec bouton « Centrer sur l'objet ».
  2. Au clic sur un objet ou une entité, mettre en surbrillance la sélection et ouvrir `EntityDetailDrawer` (coordonnées WGS84, altitude, organisation, statut, ressources rattachées, événements/tâches liés, historique récent).
  3. Assurer l'échappement strict de toutes les chaînes affichées (aucun `dangerouslySetInnerHTML`).
- **Critère d'acceptation :** Le filtrage met à jour instantanément les entités visibles et affiche le compteur `X / Y entités affichées`.
- **Vérification :** Tests Vitest sur les filtres combinés.

#### `MOD-09-T06` — Outils de navigation, mesure distance/surface et affichage coordonnées WGS84
- **Rôle :** Frontend / SIG | **Priorité :** `SHOULD` | **Charge :** 1,0 JH | **Prérequis :** `MOD-09-T01`.
- **Livrables / Fichiers :** `frontend/src/features/map2d/MapToolbar.tsx`, `frontend/src/features/map2d/measureUtils.ts`.
- **Étapes pas-à-pas :**
  1. Ajouter le bandeau bas affichant en continu les coordonnées du curseur (degrés décimaux `EPSG:4326` + DMS optionnel) et l'échelle métrique.
  2. Ajouter les boutons : Zoom +/-, Recentrage sur l'emprise du scénario, Outil de mesure de distance géodésique (formule Haversine/Vincenty en km/m) et mesure de surface (km²/ha).
- **Critère d'acceptation :** La distance mesurée entre deux points connus correspond à la référence PostGIS `ST_DistanceSphere` à ±0,5 % près.
- **Vérification :** Test unitaire `measureUtils.test.ts` comparé à des paires WGS84 de référence.

#### `MOD-09-T07` — Tests automatisés COP 2D et validation de précision géographique (`SCR-07`)
- **Rôle :** QA / Frontend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-09-T02`..`MOD-09-T06`.
- **Livrables / Fichiers :** `frontend/src/tests/e2e/map2d.spec.ts`.
- **Étapes pas-à-pas :**
  1. Écrire un test Playwright ouvrant la salle d'exercice, vérifiant le chargement des tuiles locales, filtrant par organisation, cliquant sur une entité et vérifiant les valeurs affichées dans `EntityDetailDrawer`.
  2. Vérifier l'absence totale d'erreurs console et de requêtes externes hors `localhost`.
- **Critère d'acceptation :** Le test E2E COP 2D passe intégralement en environnement sans Internet.
- **Vérification :** `npx playwright test map2d.spec.ts`.

---

### Module `MOD-10` — Visualisation géographique 3D (CesiumJS) et synchronisation 2D ↔ 3D

> **Objectif :** intégrer un globe 3D CesiumJS 100 % autonome en LAN, synchronisé dans les deux sens avec la COP 2D et doté d'un fallback automatique pour les postes sans accélération GPU (`SCR-08`).  
> **Responsable principal :** Frontend / SIG 3D | **Charge totale :** 8,5 JH | **Prérequis :** `MOD-08`, `MOD-09`.

#### `MOD-10-T01` — Intégration autonome CesiumJS dans Vite + gestion du cycle de vie WebGL
- **Rôle :** Frontend / SIG 3D | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-08-T03`, `MOD-09-T01`.
- **Livrables / Fichiers :** `frontend/vite.config.ts` (`vite-plugin-static-copy` Cesium), `frontend/src/features/map3d/CesiumMapView.tsx`.
- **Étapes pas-à-pas :**
  1. Configurer `CESIUM_BASE_URL` vers les assets locaux copiés dans le build (`dist/cesium/`), sans aucun appel vers `ion.cesium.com` (`Ion.defaultAccessToken = ""`).
  2. Initialiser `Cesium.Viewer` avec widgets superflus désactivés (recherche geocoder cloud, sélecteur Ion, timeline par défaut remplacée par l'horloge MTSS), `requestRenderMode: true` pour économiser le GPU au repos.
  3. Appeler impérativement `viewer.destroy()` au démontage du composant afin d'éviter toute fuite mémoire WebGL lors des bascules 2D/3D répétées.
- **Critère d'acceptation :** 10 bascules successives 2D → 3D → 2D n'entraînent aucune augmentation durable de mémoire GPU ni d'erreur `Too many active WebGL contexts`.
- **Vérification :** Profilage mémoire Chrome DevTools sur 10 bascules consécutives.

#### `MOD-10-T02` — Configuration du globe, de l'imagerie locale, du terrain et des limites de caméra
- **Rôle :** Frontend / SIG 3D | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-10-T01`.
- **Livrables / Fichiers :** `frontend/src/features/map3d/cesiumProviders.ts`.
- **Étapes pas-à-pas :**
  1. Connecter l'`UrlTemplateImageryProvider` au serveur local `/tiles/{z}/{x}/{y}.png` + couche globale de secours Natural Earth servie localement.
  2. Configurer le `TerrainProvider` sur `EllipsoidTerrainProvider` par défaut, avec bascule transparente vers un serveur local `quantized-mesh` si configuré.
  3. Configurer les contraintes de caméra (`minimumZoomDistance`, `maximumZoomDistance`, inclinaison/pitch, raccourcis vue nadir / vue oblique 45° / recentrage emprise).
- **Critère d'acceptation :** Le globe 3D s'affiche immédiatement en mode LAN déconnecté avec l'emprise du scénario correctement cadrée.
- **Vérification :** Inspection visuelle et vérification onglet Réseau (zéro requête externe).

#### `MOD-10-T03` — Rendu 3D des entités, modèles glTF locaux, zones extrudées et trajets
- **Rôle :** Frontend / SIG 3D | **Priorité :** `MUST` | **Charge :** 1,5 JH | **Prérequis :** `MOD-10-T02`.
- **Livrables / Fichiers :** `frontend/src/features/map3d/EntityLayer3D.tsx`, `frontend/src/features/map3d/GeoJsonLayers3D.tsx`.
- **Étapes pas-à-pas :**
  1. Charger les couches GeoJSON actives via `Cesium.GeoJsonDataSource` avec style cohérent (polygones translucides avec bordures, extrusion optionnelle pour zones à volume/plafond).
  2. Afficher les entités simulées en 3D : billboard SVG à haute altitude basculant automatiquement sur modèle **glTF/GLB local** (`distanceDisplayCondition`) à courte distance, avec étiquette nom/statut et orientation 3D.
  3. Afficher les itinéraires / corridors de déplacement en polylignes géodésiques.
  4. Connecter le clic 3D (`ScreenSpaceEventHandler`) à `mapStore.selectedEntityId` pour ouvrir le même `EntityDetailDrawer` qu'en 2D.
- **Critère d'acceptation :** Les entités et couches GeoJSON actives en 2D apparaissent aux mêmes coordonnées exactes en 3D et ouvrent la fiche détaillée au clic.
- **Vérification :** Comparaison des coordonnées affichées et clic sur 5 entités différentes.

#### `MOD-10-T04` — Pont de synchronisation bidirectionnelle 2D ↔ 3D (caméra, filtres, couches, sélection)
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 1,5 JH | **Prérequis :** `MOD-09-T04`, `MOD-10-T03`.
- **Livrables / Fichiers :** `frontend/src/features/map3d/cameraSync.ts`, `frontend/src/features/map2d/MapContainer.tsx`.
- **Étapes pas-à-pas :**
  1. Écrire les fonctions mathématiques réversibles `leafletBoundsToCesiumRectangle()` / `zoomToAltitude()` et `cesiumCameraToLeafletView()`.
  2. Synchroniser via `mapStore` : lors de la bascule 2D → 3D, positionner immédiatement la caméra Cesium sur l'emprise 2D (et inversement 3D → 2D) sans boucle infinie de mise à jour.
  3. Synchroniser automatiquement la visibilité/opacité des couches, les filtres multicritères actifs et l'entité sélectionnée.
  4. Privilégier par défaut le **mode vue unique basculable** (2D ou 3D) afin de limiter l'empreinte GPU sur postes standards.
- **Critère d'acceptation :** Filtrer une organisation et sélectionner une entité en 2D puis basculer en 3D conserve exactement la zone cadrée, les filtres et l'entité sélectionnée.
- **Vérification :** Tests unitaires `cameraSync.test.ts` + scénario manuel bidirectionnel.

#### `MOD-10-T05` — Optimisation des performances 3D (LOD, clustering, throttling)
- **Rôle :** Frontend / SIG 3D | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-10-T03`.
- **Livrables / Fichiers :** `frontend/src/features/map3d/performanceTuning.ts`.
- **Étapes pas-à-pas :**
  1. Activer le clustering d'entités à faible zoom (`dataSource.clustering.enabled = true`) lorsque > 50 entités sont proches.
  2. Limiter la fréquence de redessin sur les flux SignalR/WebSocket (regroupement par lots / *batching* max 2–5 Hz + `scene.requestRender()`).
  3. Proposer un sélecteur de qualité graphique (`Éco` / `Standard` / `Haute`) ajustant `resolutionScale`, ombres et distance d'affichage glTF.
- **Critère d'acceptation :** En mode `Standard` avec 200 entités animées, la vue 3D maintient ≥ 25 FPS sur un poste standard sans GPU dédié haut de gamme.
- **Vérification :** Mesure FPS intégrée (`scene.debugShowFramesPerSecond`) sur poste cible.

#### `MOD-10-T06` — Détection WebGL et fallback automatique vers la COP 2D
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-10-T01`.
- **Livrables / Fichiers :** `frontend/src/features/map3d/webglCheck.ts`.
- **Étapes pas-à-pas :**
  1. Implémenter une sonde légère vérifiant avant montage si WebGL2/WebGL1 est supporté et si le renderer n'est pas bloqué/instable (écoute aussi `webglcontextlost`).
  2. Si WebGL est absent ou perd le contexte de manière irrécupérable, basculer automatiquement sur la vue 2D Leaflet et afficher une notification claire expliquant pourquoi la 3D est désactivée sur ce poste.
- **Critère d'acceptation :** Sur un navigateur avec WebGL désactivé, l'application reste 100 % opérationnelle en 2D sans écran noir ni exception non gérée.
- **Vérification :** Test Chrome lancé avec `--disable-webgl`.

#### `MOD-10-T07` — Protocole de benchmark et tests E2E 3D / bascule 2D ↔ 3D (`SCR-08`)
- **Rôle :** QA / Frontend | **Priorité :** `MUST` | **Charge :** 1,5 JH | **Prérequis :** `MOD-10-T04`..`MOD-10-T06`.
- **Livrables / Fichiers :** `frontend/src/tests/e2e/map3d_sync.spec.ts`, `docs/rapport_benchmark_3d.md`.
- **Étapes pas-à-pas :**
  1. Automatiser un test Playwright vérifiant la bascule 2D → 3D → 2D, la conservation de l'entité sélectionnée et le comportement fallback si WebGL désactivé.
  2. Exécuter le protocole de benchmark sur 2 postes cibles de laboratoire (avec et sans GPU dédié) et consigner temps de chargement, RAM et FPS.
- **Critère d'acceptation :** Les seuils de performance 3D et le fallback sont vérifiés et documentés.
- **Vérification :** `npx playwright test map3d_sync.spec.ts` + revue `docs/rapport_benchmark_3d.md`.

---

## ÉTAPE 4 — MOTEUR DE SIMULATION CONSTRUCTIVE & TEMPS RÉEL

---

### Module `MOD-11` — Noyau du moteur de simulation, horloge simulée et ordonnanceur

> **Objectif :** bâtir le cœur autoritaire de simulation côté serveur (horloge simulée, ordonnanceur événementiel déterministe, isolation par exercice, snapshots et reprise après crash).  
> **Responsable principal :** Ingénieur Simulation / Backend | **Charge totale :** 8,5 JH | **Prérequis :** `MOD-07`.

#### `MOD-11-T01` — Architecture d'exécution découplée (`SimulationHostedService` & `SimulationManager`)
- **Rôle :** Ingénieur Simulation / Architecte | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-07-T02`.
- **Livrables / Fichiers :** `backend/src/MTSS.Simulation/SimulationHostedService.cs`, `backend/src/MTSS.Simulation/SimulationManager.cs`, `backend/src/MTSS.Simulation/ExerciseRuntime.cs`.
- **Étapes pas-à-pas :**
  1. Concevoir `SimulationManager` (singleton thread-safe via `ConcurrentDictionary<Guid, ExerciseRuntime>`) gérant des runtimes isolés par `exercise_id` pilotés par `PeriodicTimer` et `System.Threading.Channels` (aucun état partagé entre exercices).
  2. Utiliser `IServiceScopeFactory` pour isoler les `MtssDbContext` courts par opération de persistance sans jamais partager un `DbContext` entre threads.
  3. Documenter le déploiement MVP en **instance ASP.NET Core unique** (et le point d'extension vers un backplane Redis SignalR + verrou distribué en cas de passage multi-instances).
  4. Brancher l'arrêt propre (`IHostApplicationLifetime.ApplicationStopping` / `StopAsync`) : sauvegarde d'un snapshot cohérent pour chaque exercice actif avant extinction.
- **Critère d'acceptation :** 3 exercices simulés en parallèle ne dégradent pas la latence des endpoints REST (< 100 ms P95).
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~ManagerIsolationTests`.

#### `MOD-11-T02` — Horloge de simulation (`SimulationClock`) et suivi du *tick drift*
- **Rôle :** Ingénieur Simulation | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-11-T01`.
- **Livrables / Fichiers :** `backend/src/MTSS.Simulation/SimulationClock.cs`.
- **Étapes pas-à-pas :**
  1. Implémenter `SimulationClock` maintenant `wall_clock_utc`, `sim_time`, `speed_factor` (`0.5`, `1.0`, `2.0`, `5.0`, `10.0`), `tick_number` et `state` (`STOPPED`/`RUNNING`/`PAUSED`).
  2. Calculer les incréments de temps simulé à partir de `Stopwatch.GetTimestamp()` (horloge monotone haute résolution .NET) pour éliminer toute dérive liée aux sauts d'horloge système (NTP).
  3. Mesurer et exposer la métrique `tick_drift_ms` (écart entre l'intervalle cible et l'intervalle effectif) pour l'observabilité (`MOD-21`).
- **Critère d'acceptation :** À `1x` et `5x` sur 60 secondes, l'écart cumulé entre temps simulé théorique et effectif reste inférieur à 0,2 %.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~ClockTests`.

#### `MOD-11-T03` — Ordonnanceur d'événements discrets C# (`PriorityQueue`) et boucle agents abstraits
- **Rôle :** Ingénieur Simulation | **Priorité :** `MUST` | **Charge :** 1,5 JH | **Prérequis :** `MOD-11-T02`.
- **Livrables / Fichiers :** `backend/src/MTSS.Simulation/DiscreteEventScheduler.cs`, `backend/src/MTSS.Simulation/AgentStepRunner.cs`.
- **Étapes pas-à-pas :**
  1. Implémenter une file prioritaire d'événements discrets (`PriorityQueue<SimEvent, EventOrderKey>`) triée strictement par `(ScheduledSimTime, Priority, InsertionOrder)` garantissant un ordre d'exécution **100 % déterministe**.
  2. Implémenter `AgentStepRunner` exécutant à pas fixes les comportements autonomes des entités/agents abstraits C# (consommation périodique de ressources, avancement d'entités sur itinéraire) avec performances natives compilées.
  3. Permettre l'insertion dynamique, le report ou l'annulation d'événements en cours d'exécution (utilisé par les commandes EXCON et MSEL).
- **Critère d'acceptation :** À séquence d'entrées identique, deux exécutions produisent les événements dans le même ordre exact au milliseconde près.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~SchedulerDeterminismTests`.

#### `MOD-11-T04` — Générateur pseudo-aléatoire déterministe (`random_seed`) et registre de séquence (`event_seq`)
- **Rôle :** Ingénieur Simulation | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-11-T03`.
- **Livrables / Fichiers :** `backend/src/MTSS.Simulation/DeterministicRng.cs`, `backend/src/MTSS.Simulation/SimulationEventBus.cs`.
- **Étapes pas-à-pas :**
  1. Créer un générateur déterministe sérialisable (ex. `Xoshiro256StarStar` ou PRNG seedé avec état interne exportable) propre à chaque `ExerciseRuntime` (interdiction absolue d'utiliser `Random.Shared`).
  2. Sérialiser l'état interne du PRNG dans chaque snapshot afin que la reprise après crash produise exactement la même suite aléatoire.
  3. Attribuer un numéro de séquence strictement croissant `event_seq` (`1, 2, 3...`) à chaque événement métier/simulation de l'exercice avant persistance dans `simulation_logs`.
- **Critère d'acceptation :** Une reprise depuis snapshot suivie de 50 ticks produit un état bit-à-bit identique à une exécution continue sans crash.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~RngReproducibilityTests`.

#### `MOD-11-T05` — API de pilotage autoritaire de la simulation (start, pause, resume, speed, stop)
- **Rôle :** Backend / Simulation | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-11-T04`, `MOD-07-T02`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Controllers/V1/SimulationController.cs`, `backend/src/MTSS.Application/Simulation/SimulationDtos.cs`.
- **Étapes pas-à-pas :**
  1. Exposer les endpoints protégés `exercises:control` : `POST /api/v1/exercises/{id}/simulation/start`, `/pause`, `/resume`, `/stop`, `PATCH /speed`, `GET /state`.
  2. Synchroniser chaque commande avec la machine à états de l'exercice (`MOD-07-T02`) et refuser toute mutation provenant d'un rôle non autorisé (`403`).
  3. Journaliser chaque commande dans `audit_logs` et `simulation_logs`.
- **Critère d'acceptation :** Seul l'instructeur/EXCON peut modifier l'horloge ; les participants ne disposent que de `GET /state`.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~SimulationControlTests`.

#### `MOD-11-T06` — Snapshots périodiques, journal événementiel et reprise automatique après crash
- **Rôle :** Ingénieur Simulation / Backend | **Priorité :** `MUST` | **Charge :** 1,5 JH | **Prérequis :** `MOD-11-T04`.
- **Livrables / Fichiers :** `backend/src/MTSS.Simulation/SnapshotService.cs`, `backend/src/MTSS.Simulation/CrashRecoveryService.cs`.
- **Étapes pas-à-pas :**
  1. Écrire un sérialiseur d'état complet (horloge, état PRNG, entités, ressources, file d'événements planifiés) avec calcul `SHA-256`, persisté dans `simulation_snapshots` à intervalle configurable (ex. toutes les 60 s réelles ou tous les 100 événements, et systématiquement à chaque pause/arrêt).
  2. Au démarrage de `SimulationHostedService`, détecter les exercices restés en statut `en_cours` (crash brutal), charger le dernier snapshot valide, rejouer les entrées `simulation_logs` postérieures (`event_seq > snapshot.event_seq`) et placer l'exercice en état sécurisé `suspendu` avec alerte EXCON prête à reprendre.
- **Critère d'acceptation :** Après un `docker kill` brutal du backend pendant un exercice actif, le redémarrage restaure 100 % de l'état validé sans corruption.
- **Vérification :** Test d'intégration de reprise après interruption simulée `CrashRecoveryTests.cs` (`dotnet test --filter CrashRecoveryTests`).

#### `MOD-11-T07` — Suite de tests de déterminisme, concurrence et endurance du noyau
- **Rôle :** QA / Ingénieur Simulation | **Priorité :** `MUST` | **Charge :** 1,5 JH | **Prérequis :** `MOD-11-T06`.
- **Livrables / Fichiers :** `backend/tests/MTSS.UnitTests/Simulation/DeterminismSuiteTests.cs`.
- **Étapes pas-à-pas :**
  1. Exécuter 2 fois le même scénario accéléré à `10x` sur 200 ticks avec la même `random_seed` et comparer les hash `SHA-256` des snapshots finaux.
  2. Tester les changements rapides de vitesse (`1x → 10x → pause → 0.5x → stop`).
  3. Vérifier l'annulation propre des `CancellationTokenSource` et `PeriodicTimer` (0 tâche orpheline ni fuite mémoire) après arrêt de 10 exercices successifs.
- **Critère d'acceptation :** Les deux exécutions produisent un checksum final strictement identique et 0 tâche orpheline.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~.Simulation.`.

---

### Module `MOD-12` — Modèles d'entités, ressources, règles de transition et contrat de plugins V2+

> **Objectif :** implémenter la dynamique métier du monde simulé (entités, déplacements, ressources, incidents, effets des décisions) et livrer l'interface de plugins prête pour les extensions opérationnelles/tactiques V2+.  
> **Responsable principal :** Ingénieur Simulation / Backend | **Charge totale :** 8,5 JH | **Prérequis :** `MOD-11`, `MOD-08`.

#### `MOD-12-T01` — Automate d'états des entités simulées et mutations validées
- **Rôle :** Ingénieur Simulation | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-11-T03`.
- **Livrables / Fichiers :** `backend/src/MTSS.Simulation/EntityStateMachine.cs`.
- **Étapes pas-à-pas :**
  1. Définir la table des transitions d'états autorisées (`disponible`, `en_déplacement`, `en_mission`, `en_soutien`, `dégradé`, `indisponible`, `maintenance`).
  2. Valider que toute mutation d'attribut ou de statut passe par une commande typée journalisée (`ENTITY_STATE_CHANGED`).
  3. Propager les changements d'état vers la base PostgreSQL et le bus d'événements temps réel (`MOD-13`).
- **Critère d'acceptation :** Une transition invalide est rejetée proprement et toute transition valide génère une trace horodatée.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~EntityFsmTests`.

#### `MOD-12-T02` — Modèle cinématique abstrait de déplacements géographiques (WGS84 / PostGIS)
- **Rôle :** Ingénieur Simulation / SIG | **Priorité :** `MUST` | **Charge :** 1,5 JH | **Prérequis :** `MOD-12-T01`, `MOD-08-T05`.
- **Livrables / Fichiers :** `backend/src/MTSS.Simulation/GeodesicMovementEngine.cs`.
- **Étapes pas-à-pas :**
  1. Implémenter l'interpolation géodésique le long d'une suite de waypoints (`LineString` WGS84) en fonction de `speed_kmh`, du pas de temps simulé et des modificateurs de terrain/météo.
  2. Calculer et mettre à jour `geom`, `heading_deg` et `eta_sim_time` à chaque tick, avec déclenchement de l'événement `ENTITY_ARRIVED` à destination.
  3. Contrôler les bornes géographiques de la zone d'exercice (alerte si sortie d'emprise).
- **Critère d'acceptation :** Une entité se déplaçant à 60 km/h sur 30 km arrive exactement en 30 minutes de temps simulé (tolérance < 1 tick).
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~MovementTests`.

#### `MOD-12-T03` — Modèle de ressources et capacités opérationnelles/logistiques
- **Rôle :** Ingénieur Simulation | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-12-T01`.
- **Livrables / Fichiers :** `backend/src/MTSS.Simulation/ResourceSimulationEngine.cs`, `backend/src/MTSS.Api/Controllers/V1/ResourcesController.cs`.
- **Étapes pas-à-pas :**
  1. Gérer la réservation, la consommation (ponctuelle ou continue par heure simulée), la libération et le réapprovisionnement temporisé des ressources.
  2. Émettre automatiquement un événement `RESOURCE_LOW_ALERT` lorsque `quantity_available <= alert_threshold` et `RESOURCE_DEPLETED` à `0`.
  3. Exposer les endpoints REST de consultation et d'ajustement autorisé (EXCON / validation de décision) des ressources par exercice et organisation.
- **Critère d'acceptation :** Les invariants `0 <= quantity_available <= quantity_total` ne sont jamais violés même sous demandes concurrentes.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~ResourcesTests`.

#### `MOD-12-T04` — Moteur de règles d'incidents et modificateurs environnementaux (météo, pannes, délais)
- **Rôle :** Ingénieur Simulation | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-12-T02`, `MOD-12-T03`.
- **Livrables / Fichiers :** `backend/src/MTSS.Simulation/EnvironmentRulesEngine.cs`.
- **Étapes pas-à-pas :**
  1. Implémenter les modificateurs globaux et par zone géographique (ex. tempête réduisant la vitesse de transit de 40 % dans un polygone PostGIS, panne de communication ajoutant une latence ou marquant une entité `dégradé`).
  2. Permettre aux injects MSEL (`MOD-14`) d'activer ou lever ces effets sur l'état de simulation avec durée limitée ou levée manuelle.
- **Critère d'acceptation :** Déclencher un inject « Alerte météo » sur une zone ralentit immédiatement et mesurablement les entités qui la traversent.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~EnvironmentRulesTests`.

#### `MOD-12-T05` — Passerelle d'application des décisions et ordres approuvés sur le monde simulé
- **Rôle :** Backend / Simulation | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-12-T03`, `MOD-12-T02`.
- **Livrables / Fichiers :** `backend/src/MTSS.Simulation/SimulationCommandBridge.cs`.
- **Étapes pas-à-pas :**
  1. Définir des effets simulés standards exécutables lorsqu'une décision/un ordre (`MOD-17`) est approuvé : réaffectation d'une ressource, ordre de déplacement d'une entité vers un point, changement de posture/statut, déclenchement d'un réapprovisionnement.
  2. Garantir l'atomicité et la traçabilité (`decision_id` référencé dans `simulation_logs`).
- **Critère d'acceptation :** L'approbation d'une décision de transfert logistique met à jour les stocks et lance le déplacement de l'unité associée.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~DecisionToSimulationTests`.

#### `MOD-12-T06` — Conception et implémentation du contrat de plugins V2+ (`ISimulationPlugin`)
- **Rôle :** Architecte / Ingénieur Simulation | **Priorité :** `MUST` | **Charge :** 1,5 JH | **Prérequis :** `MOD-12-T01`..`MOD-12-T05`.
- **Livrables / Fichiers :** `backend/src/MTSS.Domain/Simulation/ISimulationPlugin.cs`, `backend/src/MTSS.Simulation/Plugins/SimulationPluginRegistry.cs`, `backend/src/MTSS.Simulation/Plugins/NoOpSamplePlugin.cs`, `docs/guide_plugins_simulation_v2.md`.
- **Étapes pas-à-pas :**
  1. Définir l'interface C# versionnée `ISimulationPlugin` (`ApiVersion = "1.0"`) exposant les hooks déterministes : `OnExerciseInit()`, `OnTick()`, `OnEvent()`, `OnCommand()`, `SerializeState()`, `DeserializeState()`.
  2. Implémenter `SimulationPluginRegistry` (enregistré via DI `IEnumerable<ISimulationPlugin>`) permettant d'activer/désactiver des plugins par scénario avec isolation des exceptions (zéro corruption de la boucle cœur).
  3. Rédiger `docs/guide_plugins_simulation_v2.md` précisant comment brancher proprement en V2+ des modules de simulation spécialisés (arbitrage constructif d'engagements simulés, modélisation de zones de détection/portée, coordination simulée des appuis/feux, analyse COA) dans le respect strict du périmètre d'entraînement.
  4. Livrer un plugin de démonstration complet testant tous les hooks et la sérialisation snapshot.
- **Critère d'acceptation :** Le plugin d'exemple s'enregistre, exécute ses hooks sur chaque tick et survit à une sauvegarde/restauration de snapshot.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~PluginContractTests`.

#### `MOD-12-T07` — Tests de cohérence métier et d'endurance du monde simulé
- **Rôle :** QA / Ingénieur Simulation | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-12-T06`.
- **Livrables / Fichiers :** `backend/tests/MTSS.UnitTests/Simulation/WorldConsistencyTests.cs`.
- **Étapes pas-à-pas :**
  1. Simuler un scénario complet de 4 heures simulées (accéléré à `10x`) avec déplacements, consommation, alertes météo, approbations de décisions et plugin actif.
  2. Vérifier tous les invariants (ressources bornées, coordonnées valides, séquence `event_seq` sans trou, logs complets).
- **Critère d'acceptation :** Zéro violation d'invariant et 0 exception sur l'ensemble du scénario simulé.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~WorldConsistencyTests`.

---

### Module `MOD-13` — Couche temps réel SignalR / WebSocket, séquencement et resynchronisation

> **Objectif :** diffuser en temps réel via **ASP.NET Core SignalR** (transport WebSocket forcé), de manière fiable, ordonnée, sécurisée et cloisonnée, tous les événements d'exercice aux 5–50 clients connectés, avec reprise transparente après coupure réseau.  
> **Responsable principal :** Backend / Frontend | **Charge totale :** 8,0 JH | **Prérequis :** `MOD-03`, `MOD-11`.

#### `MOD-13-T01` — Authentification SignalR par ticket éphémère à usage unique
- **Rôle :** Backend / Sécurité | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-03-T04`, `MOD-04-T02`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Hubs/RealtimeTicketService.cs`, `backend/src/MTSS.Api/Controllers/V1/RealtimeAuthController.cs`.
- **Étapes pas-à-pas :**
  1. Exposer `POST /api/v1/exercises/{id}/realtime-ticket` (authentifié JWT + vérification appartenance à l'exercice et niveau d'habilitation).
  2. Générer un ticket aléatoire cryptographique (`IMemoryCache` ou store distribué) avec TTL strict de **30 secondes**, lié à `(userId, exerciseId, organizationId, exerciseRole)` et **consommé à la première connexion** (usage unique).
  3. Configurer `JwtBearerEvents.OnMessageReceived` (ou `AuthenticationHandler` dédié `/hubs/v1`) validant le ticket sans jamais exposer de JWT durable dans les logs d'URL.
- **Critère d'acceptation :** Aucun JWT durable ne transite dans l'URL WebSocket ; un ticket expiré ou rejoué échoue immédiatement.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~RealtimeTicketTests`.

#### `MOD-13-T02` — Hub SignalR fortement typé (`ExerciseHub`) cloisonné par groupes
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-13-T01`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Hubs/ExerciseHub.cs`, `backend/src/MTSS.Api/Hubs/IExerciseHubClient.cs`.
- **Étapes pas-à-pas :**
  1. Exposer le Hub `MapHub<ExerciseHub>("/hubs/v1/exercises")` avec contrat client fortement typé (`Hub<IExerciseHubClient>`) et transport WebSocket privilégié.
  2. Dans `OnConnectedAsync`, affecter automatiquement la connexion aux groupes SignalR isolés : `exercise:{id}`, `org:{exerciseId}:{orgId}`, `excon:{id}` (si EXCON/Observateur) et `user:{userId}`.
  3. Fournir un service `IRealtimeBroadcaster` encapsulant `IHubContext<ExerciseHub, IExerciseHubClient>` pour diffuser de manière ciblée dans le strict respect de `VisibilityService`.
  4. Configurer les limites SignalR (`MaximumReceiveMessageSize`, timeouts) pour isoler les clients lents.
- **Critère d'acceptation :** Un message destiné à l'organisation A ou au groupe EXCON n'est jamais reçu par un participant de l'organisation B.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~ExerciseHubIsolationTests`.

#### `MOD-13-T03` — Protocole d'enveloppe JSON versionné et diffusion séquencée (`event_seq`)
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-13-T02`, `MOD-11-T04`.
- **Livrables / Fichiers :** `backend/src/MTSS.Application/Realtime/RealtimeEnvelope.cs`, `backend/src/MTSS.Api/Hubs/SignalRRealtimeDispatcher.cs`.
- **Étapes pas-à-pas :**
  1. Normaliser l'enveloppe JSON : `protocolVersion: "1.0"`, `eventId` (UUID), `eventSeq` (long monotone par exercice), `exerciseId`, `eventType`, `serverTs`, `simTime`, `actorId`, `payload`.
  2. Cataloguer tous les types d'événements (`SIM_TICK`, `SIM_STATE_CHANGED`, `ENTITY_UPDATED`, `RESOURCE_UPDATED`, `MSEL_TRIGGERED`, `MSEL_UPDATED`, `MSG_CREATED`, `REPORT_SUBMITTED`, `TASK_UPDATED`, `DECISION_UPDATED`, `PRESENCE_UPDATED`).
  3. Brancher le bus du moteur de simulation (`MOD-11`) sur `SignalRRealtimeDispatcher`.
- **Critère d'acceptation :** Tous les clients reçoivent les événements dans un ordre strictement croissant d'`eventSeq`.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~SignalROrderingTests`.

#### `MOD-13-T04` — Keep-Alive SignalR, présence temps réel et détection des décrochages
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-13-T02`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Hubs/PresenceTracker.cs`.
- **Étapes pas-à-pas :**
  1. Configurer `KeepAliveInterval = 15s` et `ClientTimeoutInterval = 35s` sur SignalR + méthode Hub `Ping()` pour mesurer le RTT applicatif.
  2. Dans `OnConnectedAsync` / `OnDisconnectedAsync`, maintenir le registre multi-onglets par participant, mettre à jour `participants.last_seen_at` et diffuser `PRESENCE_UPDATED` (`online`, `idle`, `offline`, RTT) au groupe `excon:{id}`.
- **Critère d'acceptation :** La coupure réseau d'un poste participant est signalée à l'instructeur en moins de 45 secondes.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~PresenceTrackerTests`.

#### `MOD-13-T05` — Endpoint REST de resynchronisation différentielle (`after_seq`) et fallback snapshot
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-13-T03`, `MOD-11-T06`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Controllers/V1/SyncController.cs`.
- **Étapes pas-à-pas :**
  1. Exposer `GET /api/v1/exercises/{id}/sync?afterSeq=N&limit=500`.
  2. Filtrer les événements manqués selon les droits et la visibilité du participant appelant.
  3. Si l'écart (`currentSeq - N`) dépasse un seuil configurable (ex. 500 événements), retourner `{ "mode": "full_snapshot", "snapshot": ..., "currentSeq": ... }` afin d'éviter un rattrapage trop lourd.
- **Critère d'acceptation :** Un client déconnecté pendant 2 minutes rattrape 100 % des événements manqués sans trou ni doublon.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~SyncResyncTests`.

#### `MOD-13-T06` — Client SignalR TypeScript résilient (`@microsoft/signalr`, tampon et déduplication)
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 1,5 JH | **Prérequis :** `MOD-13-T05`, `MOD-03-T06`.
- **Livrables / Fichiers :** `frontend/src/api/signalrClient.ts`, `frontend/src/stores/realtimeStore.ts`.
- **Étapes pas-à-pas :**
  1. Configurer `HubConnectionBuilder` (`@microsoft/signalr`) avec `accessTokenFactory` demandant un ticket frais (`POST /realtime-ticket`) à chaque connexion/reconnexion et `withAutomaticReconnect` (*backoff exponentiel avec jitter* : 1 s, 2 s, 4 s, 8 s, max 30 s).
  2. Afficher un indicateur visuel clair d'état (`Connecté` / `Reconnexion...` / `Hors ligne`).
  3. Sur événement `onreconnected`, appeler automatiquement `/sync?afterSeq=lastSeq`, mettre en tampon les événements SignalR entrants pendant le rattrapage, puis appliquer dans l'ordre en dédupliquant par `eventSeq` / `eventId`.
  4. Dispatcher chaque type d'événement vers les stores correspondants (`mapStore`, `exerciseStore`, `mselStore`, `chatStore`, `taskStore`).
- **Critère d'acceptation :** Couper le réseau d'un onglet pendant 20 secondes puis le rétablir resynchronise la carte, l'horloge et les messages sans rafraîchir la page.
- **Vérification :** Tests Vitest + test manuel Chrome DevTools Offline/Online.

#### `MOD-13-T07` — Tests multi-utilisateurs concurrents SignalR (10 à 50 connexions simulées)
- **Rôle :** QA / Backend | **Priorité :** `MUST` | **Charge :** 1,5 JH | **Prérequis :** `MOD-13-T06`.
- **Livrables / Fichiers :** `backend/tests/MTSS.IntegrationTests/Realtime/SignalRMultiUserTests.cs`.
- **Étapes pas-à-pas :**
  1. Lancer 50 clients `Microsoft.AspNetCore.SignalR.Client` simultanés répartis sur 4 organisations dans un exercice actif.
  2. Mesurer la latence P50/P95 de diffusion d'un événement du serveur jusqu'au 50e client.
  3. Déconnecter brutalement 15 clients, émettre 50 événements, reconnecter les 15 clients via `/sync` et vérifier que les 50 clients convergent vers exactement le même `lastEventSeq` et état final.
- **Critère d'acceptation :** Latence P95 < 250 ms à 50 clients et 0 événement perdu après reconnexion.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~SignalRMultiUserTests`.

---

## ÉTAPE 5 — ANIMATION D'EXERCICE, COMMUNICATIONS & COORDINATION

---

### Module `MOD-14` — Gestion des événements et injects pédagogiques (MSEL)

> **Objectif :** piloter toute la chronique d'événements et d'injects d'un exercice (catalogue réutilisable, déclenchement programmé/manuel, suivi SLA, liaison simulation et écran `SCR-09`).  
> **Responsable principal :** Backend / Frontend | **Charge totale :** 7,5 JH | **Prérequis :** `MOD-11`, `MOD-13`.

#### `MOD-14-T01` — Catalogue réutilisable de modèles d'injects (`event_templates`)
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-02-T05`, `MOD-04-T02`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Controllers/V1/EventTemplatesController.cs`, `backend/src/MTSS.Application/Msel/MselDtos.cs`.
- **Étapes pas-à-pas :**
  1. Implémenter le CRUD `/api/v1/event-templates` catégorisé (`technique`, `logistique`, `météo`, `communication`, `coordination`, `tactique_simulé`).
  2. Définir la structure d'un modèle : titre, gravité, description pédagogique, SLA par défaut (en minutes simulées), effet optionnel sur le moteur de simulation (`MOD-12-T04`).
  3. Pré-charger au minimum 10 modèles types dans le script de *seeding* (panne réseau, rupture logistique, alerte météo, demande de renfort, incident d'infrastructure, etc.).
- **Critère d'acceptation :** Un instructeur crée, filtre et réutilise un modèle d'inject dans plusieurs scénarios.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~EventTemplatesTests`.

#### `MOD-14-T02` — API de gestion de la chronique MSEL (manuel, programmé, import/export CSV-JSON)
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-14-T01`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Controllers/V1/EventsController.cs`, `backend/src/MTSS.Application/Msel/MselService.cs`.
- **Étapes pas-à-pas :**
  1. Implémenter `GET/POST/PATCH /api/v1/exercises/{id}/events` (création depuis modèle ou ad hoc, définition `trigger_type`, `scheduled_sim_time`, destinataires ciblés).
  2. Implémenter `POST /api/v1/exercises/{id}/events/import` (CSV ou JSON avec validation complète de chaque ligne) et `GET .../events/export`.
  3. Implémenter `POST /api/v1/exercises/{id}/events/{event_id}/trigger-now` (déclenchement immédiat en direct par EXCON) et `/cancel` (annulation tracée).
- **Critère d'acceptation :** Un fichier MSEL de 30 lignes CSV s'importe proprement avec rapport d'erreurs ligne par ligne si mal formé.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~MselCrudImportTests`.

#### `MOD-14-T03` — Couplage MSEL ↔ Ordonnanceur de simulation ↔ SignalR
- **Rôle :** Backend / Simulation | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-14-T02`, `MOD-11-T03`, `MOD-13-T03`.
- **Livrables / Fichiers :** `backend/src/MTSS.Simulation/MselSchedulerRunner.cs`.
- **Étapes pas-à-pas :**
  1. Au démarrage/reprise de l'exercice, charger dans l'ordonnanceur (`MOD-11-T03`) tous les injects en statut `planifié` dont `scheduled_sim_time` est défini.
  2. À l'échéance de l'horloge simulée, basculer automatiquement le statut à `déclenché`, enregistrer `triggered_sim_time`, appliquer l'éventuel effet environnemental/ressource (`MOD-12-T04`), puis diffuser `MSEL_TRIGGERED` **uniquement aux destinataires autorisés** + EXCON via SignalR.
  3. Sur modification ou annulation d'un inject déjà diffusé, émettre une notification rectificative `MSEL_UPDATED` traçant la révision.
- **Critère d'acceptation :** Un inject programmé à `T+15 min` simulées se déclenche automatiquement à `T+15 min` (y compris à vitesse `5x`) et apparaît chez les seuls destinataires ciblés en < 250 ms.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~MselAutoTriggerTests`.

#### `MOD-14-T04` — Cycle de vie de traitement, accusés de réception et suivi SLA
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-14-T03`.
- **Livrables / Fichiers :** `backend/src/MTSS.Application/Msel/MselSlaService.cs`, `backend/src/MTSS.Api/Controllers/V1/EventsController.cs` (`/ack`, `/respond`, `/close`).
- **Étapes pas-à-pas :**
  1. Implémenter la machine à états par destinataire et au niveau global : `planifié → déclenché → accusé_réception → en_traitement → clôturé / annulé`.
  2. Exposer `POST /api/v1/exercises/{id}/events/{event_id}/ack` (enregistre `acknowledged_at` réel et `acknowledged_sim_time` simulé) et `/responses` (saisie réponse + liens vers décisions/tâches/SITREP).
  3. Calculer automatiquement le statut SLA (`dans_les_délais`, `à_risque > 75 %`, `en_retard`) et émettre `MSEL_SLA_BREACHED` vers EXCON lors d'un dépassement.
- **Critère d'acceptation :** Le temps exact de réaction (en temps simulé et temps réel) est calculé et persisté dès l'accusé de réception.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~MselWorkflowSlaTests`.

#### `MOD-14-T05` — Store MSEL Frontend et système de notifications visuelles/sonores
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-13-T06`, `MOD-14-T04`.
- **Livrables / Fichiers :** `frontend/src/stores/mselStore.ts`, `frontend/src/features/msel/InjectToastAlert.tsx`.
- **Étapes pas-à-pas :**
  1. Maintenir la liste des injects reçus, le compteur d'injects non acquittés et le tri par gravité/urgence SLA.
  2. Afficher une notification toast persistante pour les injects `urgent` avec son local optionnel (fichier `.wav`/Web Audio généré localement, activable/désactivable par l'utilisateur).
  3. Permettre de centrer la carte 2D/3D directement sur les coordonnées d'un inject géolocalisé.
- **Critère d'acceptation :** Un inject urgent reçu en temps réel incrémente immédiatement le badge non-lu et propose un bouton direct « Accuser réception ».
- **Vérification :** Test Vitest `mselStore.test.ts`.

#### `MOD-14-T06` — Panneau de gestion des événements et injects MSEL (`SCR-09`)
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 1,5 JH | **Prérequis :** `MOD-14-T05`.
- **Livrables / Fichiers :** `frontend/src/features/msel/MselPanel.tsx`, `frontend/src/features/msel/CreateInjectModal.tsx`.
- **Étapes pas-à-pas :**
  1. Vue Participant : liste filtrable (statut, gravité, SLA), détail complet de l'inject, bouton « Accuser réception », saisie de réponse et raccourcis « Créer une tâche » / « Soumettre une décision » / « Rédiger un SITREP » pré-liés à l'inject.
  2. Vue EXCON/Instructeur : chronique complète (y compris injects futurs `planifié`), boutons Déclencher maintenant / Reporter / Corriger / Annuler, formulaire d'inject ad hoc depuis modèle ou vierge, bouton Import CSV/JSON.
  3. Affichage de l'historique complet des révisions et auteurs.
- **Critère d'acceptation :** Le participant ne voit jamais les injects `planifié` futurs ; l'instructeur voit toute la chronique et suit les accusés de réception par destinataire en direct.
- **Vérification :** Test E2E Playwright `msel_flow.spec.ts`.

#### `MOD-14-T07` — Tests d'intégration MSEL multi-rôles et confidentialité des injects futurs
- **Rôle :** QA / Backend | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-14-T06`.
- **Livrables / Fichiers :** `backend/tests/MTSS.IntegrationTests/Integration/MselE2eTests.cs`.
- **Étapes pas-à-pas :**
  1. Vérifier qu'un participant appelant `GET /events` ne reçoit aucun inject `planifié` ni aucun inject ciblant exclusivement une autre organisation.
  2. Vérifier le cycle complet programmation → déclenchement auto → AR → réponse → clôture → audit.
- **Critère d'acceptation :** 0 fuite d'inject futur ou hors cible ; 100 % des transitions tracées.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~MselE2eTests`.

---

### Module `MOD-15` — Messagerie temps réel multi-canaux

> **Objectif :** fournir une messagerie d'exercice structurée, cloisonnée par canaux, ordonnée de manière déterministe, recherchable et résiliente aux déconnexions (`SCR-10` partie 1).  
> **Responsable principal :** Backend / Frontend | **Charge totale :** 6,0 JH | **Prérequis :** `MOD-05`, `MOD-13`.

#### `MOD-15-T01` — Service de gestion des canaux cloisonnés par exercice
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-05-T04`, `MOD-02-T05`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Controllers/V1/ChannelsController.cs`, `backend/src/MTSS.Application/Comms/ChannelService.cs`.
- **Étapes pas-à-pas :**
  1. À l'instanciation de l'exercice, créer automatiquement : `Général` (tous participants), 1 canal privé par organisation participante, et 1 canal réservé `EXCON / Direction d'exercice`.
  2. Permettre la création de canaux bilatéraux inter-organisations selon les permissions RBAC.
  3. Valider l'accès membre sur chaque lecture/écriture de canal (`403` si hors canal ou hors exercice).
- **Critère d'acceptation :** Aucun participant ne peut lire ni poster dans le canal d'une autre organisation ou le canal EXCON.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~ChannelAccessTests`.

#### `MOD-15-T02` — Envoi, persistance idempotente et diffusion temps réel des messages
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-15-T01`, `MOD-13-T03`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Controllers/V1/MessagesController.cs`, `backend/src/MTSS.Application/Comms/MessageService.cs`.
- **Étapes pas-à-pas :**
  1. Exposer `POST /api/v1/exercises/{id}/channels/{cid}/messages` acceptant `client_msg_id` (UUID généré côté client), `body`, `priority` (`normal`/`important`/`urgent`), `mentions`, `reply_to_id`.
  2. Garantir l'**idempotence** : si le même `client_msg_id` est renvoyé après une reconnexion réseau, retourner le message existant sans créer de doublon.
  3. Attribuer `event_seq`, enregistrer `server_ts` et `sim_time`, puis diffuser `MSG_CREATED` aux seuls membres du canal via `IRealtimeBroadcaster (SignalR)`.
  4. Interdire la modification ou suppression silencieuse d'un message envoyé (intégrité de la trace pédagogique).
- **Critère d'acceptation :** Un double envoi avec le même `client_msg_id` produit exactement 1 message en BDD et 1 diffusion SignalR.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~MessagesIdempotencyTests`.

#### `MOD-15-T03` — Accusés de réception, suivi des non-lus et mentions
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-15-T02`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Controllers/V1/MessagesController.cs` (`/read`, `/ack`).
- **Étapes pas-à-pas :**
  1. Implémenter le curseur de lecture par `(channel_id, user_id)` pour calculer précisément les badges de messages non lus.
  2. Implémenter l'accusé de réception explicite horodaté (heure réelle + heure simulée) sur les messages `important`/`urgent`.
  3. Diffuser `MSG_ACKNOWLEDGED` à l'auteur et au canal.
- **Critère d'acceptation :** Les compteurs de non-lus se mettent à jour en temps réel et survivent au rechargement de page.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~MessageAcksTests`.

#### `MOD-15-T04` — Recherche plein texte PostgreSQL (`tsvector`) et filtres multicritères
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-15-T02`, `MOD-02-T07`.
- **Livrables / Fichiers :** `backend/src/MTSS.Infrastructure/Repositories/MessageRepository.cs`.
- **Étapes pas-à-pas :**
  1. Alimenter `messages.search_vector` via trigger ou colonne générée `to_tsvector('french', body)`.
  2. Exposer `GET /api/v1/exercises/{id}/messages/search?q=...&channel_id=...&author_id=...&priority=...&from_sim=...&to_sim=...` restreint strictement aux canaux accessibles par l'appelant.
  3. Retourner les résultats paginés par curseur (`before_seq`) avec extraits surlignés.
- **Critère d'acceptation :** Une recherche plein texte français (ex. *« ravitaillement »* trouvant *« ravitailler »*) répond en < 100 ms sur 10 000 messages.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~MessageSearchTests`.

#### `MOD-15-T05` — Interface Messagerie temps réel multi-canaux (`SCR-10` — volet Messagerie)
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 1,5 JH | **Prérequis :** `MOD-15-T03`, `MOD-13-T06`.
- **Livrables / Fichiers :** `frontend/src/stores/chatStore.ts`, `frontend/src/features/chat/MessagingPanel.tsx`.
- **Étapes pas-à-pas :**
  1. Construire la vue 2 colonnes : liste des canaux avec badges non-lus / urgence + fil de discussion virtualisé (scroll infini vers le haut pour l'historique).
  2. Afficher pour chaque message : auteur, organisation, horodatage simulé + réel, badge priorité, statut d'envoi (`en_cours`, `envoyé`, `échec -> réessayer`), bouton « Accuser réception ».
  3. Ajouter la barre de recherche et filtres (canal, priorité, auteur) et la file d'attente locale des messages saisis hors ligne (renvoyés automatiquement à la reconnexion avec leur `client_msg_id`).
- **Critère d'acceptation :** Deux utilisateurs dans deux navigateurs échangent instantanément avec indicateurs d'AR et reprise fluide après coupure réseau.
- **Vérification :** Test E2E Playwright multi-contextes `chat_realtime.spec.ts`.

#### `MOD-15-T06` — Tests de reconnexion et de récupération sans perte ni doublon
- **Rôle :** QA / Backend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-15-T05`.
- **Livrables / Fichiers :** `backend/tests/MTSS.IntegrationTests/Integration/ChatResilienceTests.cs`.
- **Étapes pas-à-pas :**
  1. Déconnecter le client B, envoyer 25 messages depuis le client A, reconnecter le client B et vérifier l'ordre exact et la complétude des 25 messages.
  2. Rejouer 3 fois la même requête `POST /messages` avec le même `client_msg_id` et vérifier l'absence de doublon.
- **Critère d'acceptation :** 100 % des messages récupérés dans l'ordre exact, 0 doublon.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~ChatResilienceTests`.

---

### Module `MOD-16` — Comptes rendus structurés (SITREP) et pièces jointes sécurisées

> **Objectif :** distinguer formellement le chat libre des comptes rendus structurés validés (SITREP, demandes de ressources, rapports d'incident) avec gestion sécurisée optionnelle des pièces jointes (`SCR-10` partie 2).  
> **Responsable principal :** Backend / Frontend | **Charge totale :** 6,0 JH | **Prérequis :** `MOD-14`, `MOD-15`.

#### `MOD-16-T01` — Définition des schémas JSON validés par type de compte rendu
- **Rôle :** Backend / Métier | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-02-T05`.
- **Livrables / Fichiers :** `backend/src/MTSS.Application/Reports/ReportDtos.cs`.
- **Étapes pas-à-pas :**
  1. Définir 3 DTOs C# polymorphes stricts (`[JsonPolymorphic]` / `report_type`) accompagnés de leurs validateurs **FluentValidation** :
     - **`SITREP` :** situation générale, état des unités/organisations, état des ressources clés, obstacles/risques, besoins immédiats, prochaine échéance ;
     - **`RESOURCE_REQUEST` :** catégorie ressource, quantité demandée, urgence, localisation WGS84, justification ;
     - **`INCIDENT_REPORT` :** type d'incident, gravité, localisation, impact estimé, mesures conservatoires prises, lien `related_event_id`.
  2. Définir une fonction de calcul automatique du **taux de complétude** (champs obligatoires + recommandés renseignés), réutilisée par le moteur d'évaluation (`MOD-19`).
- **Critère d'acceptation :** Un compte rendu incomplet échoue avec détails champ par champ (`422`) ; un compte rendu valide produit un score de complétude déterministe.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~ReportSchemasTests`.

#### `MOD-16-T02` — API CRUD, soumission, accusé de réception et liaison MSEL des comptes rendus
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-16-T01`, `MOD-13-T03`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Controllers/V1/ReportsController.cs`, `backend/src/MTSS.Application/Reports/ReportService.cs`.
- **Étapes pas-à-pas :**
  1. Exposer `GET/POST /api/v1/exercises/{id}/reports`, `PATCH` (autorisé uniquement en état `brouillon`), `POST .../submit` (passage immuable en `soumis` + horodatage simulé/réel + diffusion `REPORT_SUBMITTED`), `POST .../ack` (accusé réception destinataire/EXCON).
  2. Filtrer la visibilité selon l'organisation destinataire et les droits EXCON/Observateur.
- **Critère d'acceptation :** Un SITREP soumis devient immuable et notifie instantanément les destinataires et EXCON.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~ReportsWorkflowTests`.

#### `MOD-16-T03` — Service de pièces jointes sécurisées (`SHOULD`)
- **Rôle :** Backend / Sécurité | **Priorité :** `SHOULD` | **Charge :** 1,25 JH | **Prérequis :** `MOD-16-T02`.
- **Livrables / Fichiers :** `backend/src/MTSS.Infrastructure/Storage/AttachmentService.cs`, `backend/src/MTSS.Api/Controllers/V1/AttachmentsController.cs`.
- **Étapes pas-à-pas :**
  1. Contrôler strictement la liste blanche MIME + **vérification des octets magiques** (*magic bytes*) : uniquement `application/pdf`, `image/png`, `image/jpeg`, `text/csv`, `application/geo+json` ; rejeter tout exécutable, script ou archive non autorisée.
  2. Imposer une taille maximale stricte (ex. 10 Mo par fichier, quota par exercice).
  3. Enregistrer les fichiers **hors racine web** dans un volume dédié sous nom `UUID` sans extension exécutable, avec calcul `SHA-256`.
  4. Servir le téléchargement uniquement via endpoint authentifié RBAC avec en-têtes `Content-Disposition: attachment` et `X-Content-Type-Options: nosniff`.
- **Critère d'acceptation :** Un fichier `.exe` ou `.html` renommé en `.pdf` est rejeté (`415 Unsupported Media Type`) ; un utilisateur hors exercice reçoit `403`.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~AttachmentsSecurityTests`.

#### `MOD-16-T04` — Formulaires dynamiques SITREP / Demandes / Incidents côté Frontend
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-16-T02`.
- **Livrables / Fichiers :** `frontend/src/features/reports/ReportFormModal.tsx`, `frontend/src/features/reports/ReportTypeForms.tsx`.
- **Étapes pas-à-pas :**
  1. Construire les formulaires typés avec validation en temps réel, sauvegarde en brouillon, sélecteur de point sur la carte pour la localisation et lien optionnel vers un inject MSEL.
  2. Afficher une jauge visuelle de complétude avant soumission et demander confirmation avant envoi définitif.
  3. Intégrer le sélecteur de pièce jointe avec affichage de progression et messages d'erreur clairs.
- **Critère d'acceptation :** Un participant rédige et soumet un SITREP complet en moins de 90 secondes avec retour immédiat.
- **Vérification :** Tests Vitest sur les 3 formulaires.

#### `MOD-16-T05` — Tableau consolidé des comptes rendus reçus et filtrage (`SCR-10` — volet SITREP)
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-16-T04`.
- **Livrables / Fichiers :** `frontend/src/features/reports/ReportsListPanel.tsx`, `frontend/src/features/reports/ReportDetailView.tsx`.
- **Étapes pas-à-pas :**
  1. Afficher la liste filtrable par type (`SITREP`, `RESOURCE_REQUEST`, `INCIDENT_REPORT`), organisation émettrice, statut (`brouillon`, `soumis`, `accusé`), période simulée.
  2. Permettre d'ouvrir un compte rendu en vue imprimable propre, d'accuser réception et de créer directement une décision ou tâche liée.
- **Critère d'acceptation :** Tous les SITREP soumis apparaissent en temps réel dans la vue consolidée sans rechargement.
- **Vérification :** Test E2E Playwright `reports_flow.spec.ts`.

#### `MOD-16-T06` — Tests de sécurité uploads et intégration SITREP
- **Rôle :** QA / Sécurité | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-16-T03`, `MOD-16-T05`.
- **Livrables / Fichiers :** `backend/tests/MTSS.IntegrationTests/Integration/SitrepAndUploadsTests.cs`.
- **Étapes pas-à-pas :**
  1. Tester l'envoi de fichiers falsifiés (*polyglot*/mauvais magic bytes), traversée de chemin (`../../etc/passwd` dans le nom original), fichier trop gros, et téléchargement inter-exercices.
- **Critère d'acceptation :** 100 % des vecteurs d'attaque upload sont bloqués.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~SitrepAndUploadsTests`.

---

### Module `MOD-17` — Décisions, ordres, modes d'action (COA) et tâches de coordination

> **Objectif :** structurer le cycle décisionnel complet d'un exercice — de l'analyse d'options (COA) et la validation hiérarchique jusqu'à l'exécution tracée des ordres et tâches de coordination (`SCR-11`).  
> **Responsable principal :** Backend / Frontend | **Charge totale :** 7,5 JH | **Prérequis :** `MOD-12`, `MOD-14`.

#### `MOD-17-T01` — API CRUD des tâches/missions et gestion des statuts avec motifs
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-02-T06`, `MOD-04-T02`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Controllers/V1/TasksController.cs`, `backend/src/MTSS.Application/Coordination/TaskService.cs`, `backend/src/MTSS.Application/Coordination/CoordinationDtos.cs`.
- **Étapes pas-à-pas :**
  1. Implémenter `GET/POST/PATCH /api/v1/exercises/{id}/tasks` (catégories : `opérationnelle`, `tactique`, `logistique`, `administrative`, `incident` ; priorité ; échéance `due_sim_time` ; organisation et/ou participant assigné).
  2. Appliquer le cycle de vie (`à_faire`, `en_cours`, `bloqué`, `terminé`, `annulé`) en rendant `status_reason` **strictement obligatoire** pour `bloqué` et `annulé`.
  3. Diffuser `TASK_UPDATED` via SignalR et tracer chaque transition dans l'historique.
- **Critère d'acceptation :** Impossible de passer une tâche à `bloqué` sans motif ; le retard par rapport à `due_sim_time` est calculé dynamiquement.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~TasksCrudTests`.

#### `MOD-17-T02` — Gestion des dépendances entre tâches et détection anti-cycle (DAG)
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-17-T01`.
- **Livrables / Fichiers :** `backend/src/MTSS.Application/Coordination/TaskDependencyValidator.cs`.
- **Étapes pas-à-pas :**
  1. Exposer `POST/DELETE /api/v1/exercises/{id}/tasks/{tid}/dependencies`.
  2. Vérifier avant insertion qu'aucun cycle n'est introduit dans le graphe orienté des tâches (parcours en profondeur / CTE récursive) et que les deux tâches appartiennent au même exercice.
  3. Interdire (ou avertir selon règle configurée) le passage à `terminé` d'une tâche dont un prérequis n'est pas encore `terminé`.
- **Critère d'acceptation :** Une dépendance circulaire (`T1 → T2 → T1`) retourne `409 Conflict`.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~TaskDagTests`.

#### `MOD-17-T03` — API Décisions, Modes d'Action (COA) et circuit de validation hiérarchique
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,5 JH | **Prérequis :** `MOD-17-T01`, `MOD-12-T05`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Controllers/V1/DecisionsController.cs`, `backend/src/MTSS.Application/Coordination/DecisionService.cs`.
- **Étapes pas-à-pas :**
  1. Implémenter `GET/POST/PATCH /api/v1/exercises/{id}/decisions` incluant contexte, options/COA comparées (`options_json`), option recommandée, impact estimé sur les ressources et liens `related_event_id` / `related_report_id`.
  2. Implémenter la machine à états de validation : `brouillon → soumise → en_revue → approuvée / rejetée / révision_demandée` (accessible aux rôles `coordinator` supérieur ou `excon` selon l'ORBAT).
  3. Lors du passage à `approuvée`, invoquer optionnellement `command_bridge` (`MOD-12-T05`) pour appliquer les effets sur les entités/ressources simulées et proposer la génération des tâches d'exécution liées.
- **Critère d'acceptation :** L'approbation d'une décision trace le valideur, l'horodatage simulé/réel et déclenche l'effet simulé associé de façon atomique.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~DecisionsWorkflowTests`.

#### `MOD-17-T04` — Commentaires horodatés et fil d'historique de traçabilité croisée
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-17-T03`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Controllers/V1/TasksController.cs` (`/comments`), `backend/src/MTSS.Api/Controllers/V1/DecisionsController.cs` (`/trace`).
- **Étapes pas-à-pas :**
  1. Exposer les commentaires horodatés (heure réelle + simulée) sur les tâches et les décisions.
  2. Exposer un endpoint de graphe de traçabilité `GET /api/v1/exercises/{id}/decisions/{did}/trace` reliant l'événement MSEL déclencheur → SITREP → Décision → Tâches induites → Mouvements de ressources.
- **Critère d'acceptation :** On remonte intégralement la chaîne causale d'une décision en un seul appel API.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~DecisionTraceTests`.

#### `MOD-17-T05` — Interface Kanban / Liste des tâches et suivi des dépendances (`SCR-11` volet Tâches)
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 1,5 JH | **Prérequis :** `MOD-17-T02`, `MOD-13-T06`.
- **Livrables / Fichiers :** `frontend/src/stores/taskStore.ts`, `frontend/src/features/tasks/TasksBoard.tsx`, `frontend/src/features/tasks/TaskDetailModal.tsx`.
- **Étapes pas-à-pas :**
  1. Créer la double vue basculable **Kanban par statut** (`À faire`, `En cours`, `Bloqué`, `Terminé`) et **Liste tabulaire filtrable** (organisation, catégorie, assigné, en retard).
  2. Ouvrir automatiquement une modale de saisie de motif lors du passage en `Bloqué` ou `Annulé`.
  3. Afficher clairement les badges de dépendances bloquantes et les commentaires horodatés dans la fiche détail.
- **Critère d'acceptation :** Les changements de statut se propagent en temps réel sur tous les écrans connectés.
- **Vérification :** Test Vitest + test manuel multi-onglets.

#### `MOD-17-T06` — Interface Décisions / COA et file d'approbation (`SCR-11` volet Décisions)
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-17-T03`, `MOD-17-T05`.
- **Livrables / Fichiers :** `frontend/src/features/decisions/DecisionListPanel.tsx`, `frontend/src/features/decisions/DecisionFormModal.tsx`, `frontend/src/features/decisions/ApprovalDrawer.tsx`.
- **Étapes pas-à-pas :**
  1. Permettre la rédaction structurée d'une proposition/décision avec tableau comparatif d'options (COA) et sélection des ressources impactées.
  2. Fournir aux coordinateurs/EXCON une file « En attente de validation » avec actions `Approuver`, `Demander révision` ou `Rejeter` (commentaire obligatoire en cas de rejet/révision).
  3. Afficher la frise visuelle de traçabilité croisée (`MSEL → SITREP → Décision → Tâches`).
- **Critère d'acceptation :** Le workflow complet proposition → validation → création de tâches → mise à jour ressources fonctionne bout en bout.
- **Vérification :** Test E2E Playwright `decisions_tasks.spec.ts`.

#### `MOD-17-T07` — Tests d'intégration de la chaîne complète MSEL → Décision → Tâche → Simulation
- **Rôle :** QA / Backend | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-17-T06`.
- **Livrables / Fichiers :** `backend/tests/MTSS.IntegrationTests/Integration/CoordinationChainTests.cs`.
- **Étapes pas-à-pas :**
  1. Exécuter un scénario automatisé déclenchant un inject MSEL, soumettant un SITREP lié, créant une décision, la validant et vérifiant l'impact effectif dans la simulation et l'historique.
- **Critère d'acceptation :** Chaîne complète validée sans rupture de traçabilité.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~CoordinationChainTests`.

---

### Module `MOD-18` — Pupitre et tableau de bord de contrôle instructeur (EXCON)

> **Objectif :** doter le directeur d'exercice (EXCON / White Cell) d'un centre de commande omniscient, sécurisé par double confirmation sur les actions critiques et entièrement tracé (`SCR-12`).  
> **Responsable principal :** Backend / Frontend | **Charge totale :** 6,5 JH | **Prérequis :** `MOD-14`..`MOD-17`.

#### `MOD-18-T01` — API agrégée de supervision EXCON (état live, alertes, SLA, présence)
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-14-T04`, `MOD-13-T04`, `MOD-17-T03`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Controllers/V1/ExconController.cs`, `backend/src/MTSS.Application/Excon/ExconService.cs`.
- **Étapes pas-à-pas :**
  1. Exposer `GET /api/v1/exercises/{id}/excon/overview` (protégé `exercises:control`) retournant en une seule requête optimisée : état de l'horloge + *tick drift*, présence et latence de chaque participant, injects à venir/en retard SLA, tâches bloquées/en retard, décisions en attente, ressources sous seuil d'alerte.
  2. Exposer le flux consolidé de tous les canaux de messagerie en lecture omnisciente pour EXCON.
- **Critère d'acceptation :** L'appel `/excon/overview` répond en < 150 ms et est strictement interdit (`403`) aux participants.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~ExconOverviewTests`.

#### `MOD-18-T02` — API de prise de notes d'observation horodatées en direct (carnet EXCON)
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-18-T01`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Controllers/V1/ExconController.cs` (`/notes`), modèle/table ou sous-structure `instructor_notes`.
- **Étapes pas-à-pas :**
  1. Permettre à l'instructeur et aux observateurs autorisés de saisir rapidement des notes privées horodatées (`sim_time` + `server_ts`), étiquetées par catégorie (`point_fort`, `point_à_améliorer`, `anomalie_procédure`, `remarque`) et liées optionnellement à une organisation ou un événement.
  2. Rendre ces notes automatiquement disponibles dans l'interface d'évaluation et de replay (`MOD-19`, `MOD-20`) tout en les gardant strictement invisibles des participants pendant l'exercice.
- **Critère d'acceptation :** Les notes saisies en direct sont classées chronologiquement et strictement invisibles aux participants.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~ExconNotesTests`.

#### `MOD-18-T03` — Barre de commande de pilotage avec modales de double confirmation
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-11-T05`, `MOD-18-T01`.
- **Livrables / Fichiers :** `frontend/src/features/excon/SimulationControlBar.tsx`, `frontend/src/components/DangerConfirmModal.tsx`.
- **Étapes pas-à-pas :**
  1. Créer les commandes en direct : `Démarrer`, `Suspendre`, `Reprendre`, sélecteur de vitesse (`0.5x`, `1x`, `2x`, `5x`, `10x`), `Terminer l'exercice`.
  2. Exiger une **double confirmation explicite** (modale avec saisie du mot `TERMINER` ou du code d'exercice) pour toute action irréversible (arrêt définitif, annulation d'un inject diffusé, réinitialisation).
  3. Désactiver les boutons pendant la requête (protection anti-double-clic) et afficher un retour immédiat en cas d'erreur de concurrence (`409`).
- **Critère d'acceptation :** Un clic accidentel sur « Terminer l'exercice » ne peut jamais arrêter la session sans validation explicite dans la modale.
- **Vérification :** Tests Vitest sur `DangerConfirmModal` et `SimulationControlBar`.

#### `MOD-18-T04` — Moniteur temps réel des participants, alertes SLA et tension ressources
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-18-T01`, `MOD-13-T06`.
- **Livrables / Fichiers :** `frontend/src/features/excon/ParticipantsMonitor.tsx`, `frontend/src/features/excon/LiveAlertsWidget.tsx`.
- **Étapes pas-à-pas :**
  1. Afficher le tableau temps réel des participants groupés par organisation : pastille en ligne / inactif / déconnecté, dernier heartbeat, latence RTT, alerte visuelle si un rôle critique décroche.
  2. Afficher un centre d'alertes trié par criticité : injects en dépassement SLA, ressources en seuil critique, tâches bloquées, décisions en attente depuis trop longtemps.
- **Critère d'acceptation :** La déconnexion d'un participant ou le dépassement SLA d'un inject apparaît automatiquement dans le moniteur sans rafraîchir.
- **Vérification :** Test manuel multi-fenêtres (EXCON + 2 participants).

#### `MOD-18-T05` — Assemblage complet du pupitre instructeur (`SCR-12`) et journal des commandes
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-18-T02`..`MOD-18-T04`.
- **Livrables / Fichiers :** `frontend/src/pages/ExconDashboardPage.tsx`, `frontend/src/features/excon/ExconNotesPanel.tsx`, `frontend/src/features/excon/CommandLogPanel.tsx`.
- **Étapes pas-à-pas :**
  1. Assembler `SCR-12` (accessible en plein écran ou onglet dédié dans `SCR-06`) : barre de pilotage, moniteur participants, file rapide MSEL (déclencher/injecter en 2 clics), alertes live, vue omnisciente des flux, carnet de notes EXCON et journal des commandes de contrôle exécutées.
  2. Vérifier la lisibilité sur écran Full HD (1920×1080) et portable (1366×768).
- **Critère d'acceptation :** L'instructeur anime intégralement une session de 30 minutes depuis `SCR-12` sans quitter l'écran.
- **Vérification :** Revue ergonomique + test E2E.

#### `MOD-18-T06` — Test E2E complet d'animation d'un exercice en direct (EXCON + Participants)
- **Rôle :** QA | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-18-T05`.
- **Livrables / Fichiers :** `frontend/src/tests/e2e/excon_live_exercise.spec.ts`.
- **Étapes pas-à-pas :**
  1. Automatiser 2 contextes navigateur Playwright en parallèle (1 EXCON, 1 Participant) : lancement exercice → changement vitesse `2x` → déclenchement inject → AR participant → soumission SITREP → pause → saisie note EXCON → clôture exercice avec double confirmation.
- **Critère d'acceptation :** Le scénario multi-utilisateurs passe intégralement et toutes les commandes EXCON figurent dans `audit_logs`.
- **Vérification :** `npx playwright test excon_live_exercise.spec.ts`.

---

## ÉTAPE 6 — ÉVALUATION, RELECTURE CHRONOLOGIQUE & RAPPORTS (RETEX / AAR)

---

### Module `MOD-19` — Moteur d'évaluation transparente et indicateurs de performance (AAR)

> **Objectif :** calculer de manière **100 % transparente, explicable et auditable** les indicateurs quantitatifs d'un exercice, strictement séparés des appréciations qualitatives de l'instructeur (`SCR-13` volet Analyse).  
> **Responsable principal :** Backend / Frontend | **Charge totale :** 6,5 JH | **Prérequis :** `MOD-18`.

#### `MOD-19-T01` — Spécification et implémentation du référentiel d'indicateurs objectifs
- **Rôle :** Backend / Métier | **Priorité :** `MUST` | **Charge :** 1,5 JH | **Prérequis :** `MOD-14-T04`, `MOD-16-T01`, `MOD-17-T03`.
- **Livrables / Fichiers :** `backend/src/MTSS.Application/Reporting/AarMetricsEngine.cs`, `docs/referentiel_indicateurs_aar.md`.
- **Étapes pas-à-pas :**
  1. Implémenter le calcul pur et versionné (`formula_version = "1.0"`) de chaque indicateur objectif avec **formule, unité, numérateur/dénominateur et limites d'interprétation exposés en JSON** :
     - `MSEL_AVG_ACK_TIME` : temps simulé moyen entre déclenchement et accusé de réception ;
     - `MSEL_SLA_COMPLIANCE_RATE` : % d'injects traités dans le SLA ;
     - `SITREP_COMPLETENESS_AVG` : taux moyen de complétude des comptes rendus soumis ;
     - `TASK_COMPLETION_RATE` et `TASK_ON_TIME_RATE` : % tâches terminées et respectant `due_sim_time` ;
     - `DECISION_CYCLE_TIME` : délai moyen soumission → validation ;
     - `COORDINATION_EXCHANGE_INDEX` : volume et répartition des échanges inter-organisations ;
     - `RESOURCE_ALERT_EXPOSURE` : temps cumulé sous seuil critique.
  2. Persister les résultats détaillés dans `evaluation_metrics` dès la clôture de l'exercice (et recalculable sur demande EXCON).
  3. Interdire tout score composite opaque : si un indicateur de synthèse pondéré est affiché, afficher explicitement chaque pondération configurable et chaque composante.
- **Critère d'acceptation :** Chaque métrique calculée renvoie sa valeur exacte, sa formule textuelle et les données brutes justificatives.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~MetricsEngineTests` vérifiant les calculs à la main sur un jeu de référence.

#### `MOD-19-T02` — API d'évaluation qualitative instructeur et grilles critériées
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-19-T01`, `MOD-18-T02`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Controllers/V1/EvaluationsController.cs`, `backend/src/MTSS.Application/Reporting/EvaluationDtos.cs`.
- **Étapes pas-à-pas :**
  1. Exposer `GET/PUT /api/v1/exercises/{id}/evaluation` permettant à l'instructeur/évaluateur de remplir une grille qualitative structurée (ex. qualité de coordination, clarté des ordres, gestion du stress temporel, points forts, axes d'amélioration) et d'importer ses notes EXCON (`MOD-18-T02`).
  2. Maintenir dans le schéma JSON deux blocs **strictement distincts** : `objective_metrics` (calculé par le système) et `qualitative_assessment` (saisi par l'évaluateur).
  3. Ajouter `POST .../evaluation/finalize` verrouillant l'évaluation validée (avec traçabilité auteur + date).
- **Critère d'acceptation :** L'évaluation qualitative est sauvegardée sans jamais altérer les métriques objectives.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~EvaluationsTests`.

#### `MOD-19-T03` — API de comparaison multi-exercices (progression pédagogique)
- **Rôle :** Backend | **Priorité :** `SHOULD` | **Charge :** 0,75 JH | **Prérequis :** `MOD-19-T01`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Controllers/V1/EvaluationsController.cs` (`/compare`).
- **Étapes pas-à-pas :**
  1. Exposer `GET /api/v1/evaluations/compare?exercise_ids=id1,id2,id3` (filtré sur les exercices autorisés à l'appelant).
  2. Retourner les séries alignées par `metric_code`, l'écart entre sessions et un avertissement automatique si les exercices comparés n'utilisent pas la même version de scénario (rigueur méthodologique).
- **Critère d'acceptation :** La comparaison de 3 sessions du même scénario retourne les deltas exacts en < 150 ms.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~EvaluationCompareTests`.

#### `MOD-19-T04` — Tableaux de bord analytiques et visualisations transparentes (`SCR-13` volet Métriques)
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 1,5 JH | **Prérequis :** `MOD-19-T02`.
- **Livrables / Fichiers :** `frontend/src/pages/EvaluationPage.tsx`, `frontend/src/features/aar/MetricsDashboard.tsx`.
- **Étapes pas-à-pas :**
  1. Afficher les cartes KPI objectives avec infobulle « Voir la formule et les limites » affichant numérateur, dénominateur et pondération.
  2. Intégrer des graphiques locaux (ex. Recharts ou ECharts bundlé localement, sans CDN) : délais de réponse MSEL dans le temps, avancement tâches par organisation, matrice des échanges inter-organisations.
  3. Séparer visuellement par un onglet/bloc dédié la section **Métriques objectives** de la section **Appréciation qualitative de l'instructeur**.
- **Critère d'acceptation :** Chaque chiffre affiché sur `SCR-13` est accompagné de sa formule et de sa ventilation par organisation.
- **Vérification :** Tests Vitest + revue visuelle.

#### `MOD-19-T05` — Éditeur d'évaluation qualitative et vue de comparaison multi-exercices
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-19-T04`, `MOD-19-T03`.
- **Livrables / Fichiers :** `frontend/src/features/aar/QualitativeForm.tsx`, `frontend/src/features/aar/ExerciseComparisonView.tsx`.
- **Étapes pas-à-pas :**
  1. Construire le formulaire de grille qualitative avec panneau latéral affichant les notes prises en direct pendant l'exercice (clic pour insérer dans le bilan).
  2. Construire le tableau/graphique comparatif permettant de sélectionner 2 à 5 exercices terminés.
- **Critère d'acceptation :** Un instructeur finalise son évaluation et compare 2 sessions sans erreur.
- **Vérification :** Test manuel complet + Vitest.

#### `MOD-19-T06` — Tests de non-régression mathématique et d'intégrité des évaluations
- **Rôle :** QA / Backend | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-19-T02`.
- **Livrables / Fichiers :** `backend/tests/MTSS.IntegrationTests/Integration/AarMetricsAccuracyTests.cs`.
- **Étapes pas-à-pas :**
  1. Injecter un jeu de données d'exercice déterministe (4 injects, 3 SITREP, 5 tâches, 2 décisions) aux valeurs connues à l'avance et vérifier chaque métrique à `1e-4` près (y compris les cas limites : division par zéro quand 0 inject ou 0 tâche).
- **Critère d'acceptation :** Aucun `NaN`, `Infinity` ni division par zéro sur un exercice vide ou partiel.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~AarMetricsAccuracyTests`.

---

### Module `MOD-20` — Relecture chronologique (Replay / AAR) et exports PDF / CSV / JSON

> **Objectif :** permettre de rejouer un exercice terminé comme un film synchronisé (carte 2D/3D + événements + décisions + messages clés) et produire des rapports PDF professionnels ainsi que des exports CSV/JSON anonymisables (`SCR-13` Replay, `SCR-14`).  
> **Responsable principal :** Backend / Frontend | **Charge totale :** 7,0 JH | **Prérequis :** `MOD-10`, `MOD-19`.

#### `MOD-20-T01` — Moteur backend de reconstruction d'état à tout instant `t` (`ReplayEngine`)
- **Rôle :** Backend / Simulation | **Priorité :** `MUST` | **Charge :** 1,5 JH | **Prérequis :** `MOD-11-T06`.
- **Livrables / Fichiers :** `backend/src/MTSS.Simulation/ReplayEngine.cs`, `backend/src/MTSS.Api/Controllers/V1/ReplayController.cs`.
- **Étapes pas-à-pas :**
  1. Exposer `GET /api/v1/exercises/{id}/replay/timeline` retournant les bornes temporelles (`start_sim_time`, `end_sim_time`), la liste des marqueurs clés (injects MSEL, décisions approuvées, SITREP, changements d'état, notes EXCON) et les index de snapshots.
  2. Exposer `GET /api/v1/exercises/{id}/replay/state?at_seq=N` (ou `?at_sim_time=...`) chargeant le snapshot immédiatement antérieur puis appliquant en mémoire les événements `simulation_logs` jusqu'au point demandé.
  3. Exposer `GET /api/v1/exercises/{id}/replay/events?from_seq=A&to_seq=B` pour le streaming fluide de lecture côté client.
- **Critère d'acceptation :** Reconstruire l'état à n'importe quel instant d'un exercice de 2 000 événements répond en < 300 ms et correspond exactement à l'état enregistré en direct.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~ReplayEngineTests`.

#### `MOD-20-T02` — Lecteur chronologique interactif synchronisé (`SCR-13` volet Replay)
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 1,5 JH | **Prérequis :** `MOD-20-T01`, `MOD-10-T04`.
- **Livrables / Fichiers :** `frontend/src/features/aar/ReplayPlayer.tsx`, `frontend/src/features/aar/TimelineScrubber.tsx`.
- **Étapes pas-à-pas :**
  1. Construire la barre de lecture chronologique : boutons Lecture / Pause / Pas-à-pas (`-1`/`+1` événement), vitesse (`1x`, `2x`, `5x`, `10x`), curseur temporel (*scrubber*) annoté de marqueurs colorés par type d'événement.
  2. Alimenter les mêmes composants `LeafletMapView` / `CesiumMapView` en mode **lecture seule Replay** afin de voir les entités se déplacer et changer d'état synchronisées avec le fil d'événements, les décisions et les notes EXCON.
- **Critère d'acceptation :** Déplacer le curseur sur un marqueur MSEL affiche instantanément la position exacte des entités et les messages de cet instant.
- **Vérification :** Test manuel complet + test Vitest sur le contrôleur de lecture.

#### `MOD-20-T03` — Générateur de rapports de synthèse PDF C# autonome (PdfSharp / MigraDoc ou QuestPDF)
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,5 JH | **Prérequis :** `MOD-19-T02`.
- **Livrables / Fichiers :** `backend/src/MTSS.Infrastructure/Reporting/AarPdfGenerator.cs`, `backend/src/MTSS.Infrastructure/Reporting/Fonts/`.
- **Étapes pas-à-pas :**
  1. Concevoir un document PDF natif A4 (en-tête avec bandeau classification, pied de page `Page X / Y`, polices embarquées localement sans Internet) avec **PdfSharp / MigraDoc** (MIT) ou **QuestPDF** (après vérification de licence en `MOD-00-T05`).
  2. Structurer le rapport : page de garde, résumé de l'exercice et participants/ORBAT, tableau des indicateurs objectifs (avec formules), chronologie synthétique des injects MSEL et décisions clés, appréciation qualitative de l'instructeur et recommandations.
  3. Exposer `POST /api/v1/exercises/{id}/exports/pdf` (génération asynchrone ou synchrone bornée, avec traçabilité dans `audit_logs`).
- **Critère d'acceptation :** Le PDF généré s'ouvre sans erreur, respecte la pagination A4 sans tableau coupé brutalement et fonctionne 100 % hors ligne.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~PdfExportTests` vérifiant la signature `%PDF-` et le texte extrait.

#### `MOD-20-T04` — Service d'export CSV et JSON avec option d'anonymisation recherche
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-19-T01`.
- **Livrables / Fichiers :** `backend/src/MTSS.Infrastructure/Reporting/DataExporterService.cs`, `backend/src/MTSS.Api/Controllers/V1/ExportsController.cs`.
- **Étapes pas-à-pas :**
  1. Exposer `GET /api/v1/exercises/{id}/exports/csv?dataset=events|tasks|decisions|messages|metrics&anonymize=true|false` et l'export JSON consolidé.
  2. Implémenter l'**anonymisation cohérente** (`anonymize=true`) : remplacement déterministe des noms/emails par des pseudonymes stables au sein de l'export (`PARTICIPANT_01`, `EXCON_01`) tout en conservant les organisations et les horodatages pour l'analyse scientifique.
  3. Protéger les cellules CSV contre l'**injection de formules tableur** (neutralisation des préfixes `=`, `+`, `-`, `@`).
- **Critère d'acceptation :** En mode `anonymize=true`, aucun nom ni email réel d'utilisateur n'apparaît dans les fichiers CSV/JSON exportés.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~ExportsAnonymizationTests`.

#### `MOD-20-T05` — Écran Rapports et Exports (`SCR-14`)
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-20-T03`, `MOD-20-T04`.
- **Livrables / Fichiers :** `frontend/src/pages/ReportsExportPage.tsx`.
- **Étapes pas-à-pas :**
  1. Permettre de sélectionner l'exercice terminé, choisir les sections à inclure dans le PDF, activer/désactiver la case « Anonymiser les identités (recherche) » et lancer le téléchargement PDF, CSV ou JSON.
  2. Afficher l'historique des exports générés (auteur, date, format) et des états clairs de génération/erreur.
- **Critère d'acceptation :** Un instructeur télécharge le rapport PDF et les CSV anonymisés en 3 clics depuis `SCR-14`.
- **Vérification :** Test E2E Playwright `exports.spec.ts`.

#### `MOD-20-T06` — Tests d'intégrité Replay + Exports (PDF, CSV, anonymisation)
- **Rôle :** QA / Backend | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-20-T05`.
- **Livrables / Fichiers :** `backend/tests/MTSS.IntegrationTests/Integration/ReplayAndExportsTests.cs`.
- **Étapes pas-à-pas :**
  1. Vérifier sur un exercice terminé complet que l'état rejoué à `event_seq = max` est identique au snapshot final, que le PDF est valide et non vide, et que l'export CSV résiste aux caractères accentués UTF-8 (BOM optionnel pour Excel) et aux formules injectées.
- **Critère d'acceptation :** 100 % des tests de bout en bout AAR passent.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~ReplayAndExportsTests`.

---

## ÉTAPE 7 — ADMINISTRATION, OBSERVABILITÉ, SÉCURITÉ & QUALITÉ

---

### Module `MOD-21` — Console d'administration, audit, observabilité et sauvegardes

> **Objectif :** rendre la plateforme exploitable, supervisable et sauvegardable sereinement par un administrateur SI de laboratoire (`SCR-15`).  
> **Responsable principal :** Backend / DevOps / Frontend | **Charge totale :** 6,5 JH | **Prérequis :** `MOD-04`, `MOD-18`.

#### `MOD-21-T01` — API de paramétrage global de l'instance et gestion du bandeau de classification
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-04-T02`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Controllers/V1/AdminSettingsController.cs`, `backend/src/MTSS.Domain/Entities/SystemSetting.cs`.
- **Étapes pas-à-pas :**
  1. Créer la table/service `system_settings` (clé typée, valeur JSONB, modifiée par, date) couvrant : libellé et couleur du bandeau de classification/exercice, durée de session, taille max upload/GeoJSON, activation pièces jointes, intervalle de snapshots.
  2. Exposer `GET /api/v1/settings/public` (bandeau de classification visible dès `SCR-01`) et `GET/PATCH /api/v1/admin/settings` (réservé `admin`, tracé dans `audit_logs`).
- **Critère d'acceptation :** Modifier le libellé du bandeau depuis l'admin met à jour tous les écrans dès le chargement suivant et laisse une trace `before`/`after` dans `audit_logs`.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~AdminSettingsTests`.

#### `MOD-21-T02` — Sondes de santé complètes (`/health/live`, `/health/ready`) et métriques système
- **Rôle :** Backend / DevOps | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-01-T02`, `MOD-11-T02`, `MOD-13-T02`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Controllers/V1/AdminHealthController.cs`, `backend/src/MTSS.Infrastructure/Observability/SystemMetricsCollector.cs`.
- **Étapes pas-à-pas :**
  1. Enrichir `/api/v1/admin/system/status` (réservé `admin`) vérifiant individuellement : PostgreSQL + version PostGIS + dernière migration EF Core (`__EFMigrationsHistory`), serveur de tuiles local, espace disque volume sauvegardes/uploads, CPU/RAM processus (`Process.GetCurrentProcess()` / `GC.GetGCMemoryInfo()`), nombre d'exercices actifs, connexions SignalR actives et `tick_drift_ms` moyen.
  2. Exposer la version exacte du build applicatif (`APP_VERSION`, commit Git SHA, date de build).
- **Critère d'acceptation :** L'état dégradé d'un service (ex. `tileserver` arrêté ou disque > 85 %) remonte en statut `degraded` en < 500 ms.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~AdminHealthTests`.

#### `MOD-21-T03` — Centralisation des journaux JSON et API de consultation/export de l'audit
- **Rôle :** Backend | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-04-T03`.
- **Livrables / Fichiers :** `backend/src/MTSS.Api/Controllers/V1/AdminAuditController.cs`, `infra/docker-compose.yml` (rotation logs Docker `json-file` `max-size`/`max-file`).
- **Étapes pas-à-pas :**
  1. Configurer la rotation automatique des logs Docker pour éviter toute saturation disque du serveur Ubuntu.
  2. Exposer `GET /api/v1/admin/audit-logs` paginé et filtrable par période, acteur, exercice, type d'action, résultat (`SUCCESS`/`DENIED`/`ERROR`) et `request_id`.
  3. Exposer `GET /api/v1/admin/audit-logs/export` (CSV/JSON) traçant lui-même l'export effectué.
- **Critère d'acceptation :** L'administrateur retrouve en < 1 seconde toutes les actions d'un utilisateur ou liées à un `request_id` donné.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~AdminAuditTests`.

#### `MOD-21-T04` — Scripts automatisés de sauvegarde (`pg_dump` + médias) et politique de rétention
- **Rôle :** DevOps | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-01-T05`, `MOD-02-T01`.
- **Livrables / Fichiers :** `infra/scripts/backup.sh`, `infra/scripts/retention_prune.sh`.
- **Étapes pas-à-pas :**
  1. Rédiger `backup.sh` : dump logique cohérent PostgreSQL (`pg_dump -Fc --no-owner`) + archive tar compressée des volumes `mtss_uploads` et configurations, génération d'un manifeste `SHA-256` et vérification d'intégrité immédiate.
  2. Implémenter la rotation configurable (ex. 7 sauvegardes quotidiennes + 4 hebdomadaires + 3 mensuelles) et un code retour explicite pour alerte en cas d'échec.
  3. Journaliser la date, la taille et le statut de la dernière sauvegarde pour affichage dans la console admin (`SCR-15`).
- **Critère d'acceptation :** L'exécution de `backup.sh` produit une archive horodatée vérifiée par `SHA-256` en moins de 60 secondes sur la base de test.
- **Vérification :** Exécution réelle de `backup.sh` + vérification `sha256sum -c`.

#### `MOD-21-T05` — Script et procédure outillée de test de restauration isolée
- **Rôle :** DevOps | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-21-T04`.
- **Livrables / Fichiers :** `infra/scripts/restore.sh`, `infra/scripts/verify_backup_restore.sh`.
- **Étapes pas-à-pas :**
  1. Rédiger `restore.sh` avec confirmation explicite, arrêt propre du backend avant restauration, vérification `SHA-256`, `pg_restore --clean --if-exists`, restauration médias, vérification table `__EFMigrationsHistory` et redémarrage contrôlé.
  2. Rédiger `verify_backup_restore.sh` démarrant un conteneur PostgreSQL/PostGIS **temporaire isolé**, y restaurant la dernière sauvegarde, vérifiant le comptage des tables critiques et détruisant le conteneur temporaire (zéro impact sur l'instance active).
- **Critère d'acceptation :** Le test de restauration isolée vérifie automatiquement l'exploitabilité de la dernière sauvegarde avec code retour `0`.
- **Vérification :** Exécution complète de `verify_backup_restore.sh` (mesure du RTO réel).

#### `MOD-21-T06` — Console d'administration, santé, audit et sauvegardes (`SCR-15`)
- **Rôle :** Frontend | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-21-T01`..`MOD-21-T04`, `MOD-04-T06`.
- **Livrables / Fichiers :** `frontend/src/pages/AdminConsolePage.tsx`, `frontend/src/features/admin/*`.
- **Étapes pas-à-pas :**
  1. Regrouper dans `SCR-15` (réservé `admin`) 5 onglets clairs : `Utilisateurs`, `Paramètres généraux`, `Santé & Ressources`, `Journal d'audit`, `Sauvegardes & Versions`.
  2. Afficher des voyants de santé clairs (vert/orange/rouge), les métriques live (`CPU`, `RAM`, `Disque`, `WS`, `tick_drift_ms`) et le statut de la dernière sauvegarde.
  3. Permettre le filtrage multi-critères et l'export CSV/JSON du journal d'audit.
- **Critère d'acceptation :** L'administrateur supervise l'état complet de l'instance et audite les actions sensibles depuis `SCR-15`.
- **Vérification :** Test E2E Playwright `admin_console.spec.ts`.

#### `MOD-21-T07` — Tests d'exploitation (sauvegarde, corruption simulée, restauration, purge)
- **Rôle :** QA / DevOps | **Priorité :** `MUST` | **Charge :** 0,5 JH | **Prérequis :** `MOD-21-T05`, `MOD-21-T06`.
- **Livrables / Fichiers :** `tests/ops/test_backup_restore_cycle.md` (rapport d'exécution horodaté).
- **Étapes pas-à-pas :**
  1. Créer un exercice avec messages et entités, lancer `backup.sh`, supprimer volontairement les données de test, lancer `restore.sh` et vérifier la récupération à 100 %.
  2. Vérifier que `restore.sh` refuse une archive au checksum `SHA-256` volontairement altéré.
- **Critère d'acceptation :** RPO/RTO mesurés conformes aux objectifs de la Partie D et 100 % des données restaurées.
- **Vérification :** Rapport horodaté signé.

---

### Module `MOD-22` — Stratégie de tests complets, charge, sécurité OWASP et recette UAT

> **Objectif :** valider rigoureusement la plateforme sur tous les plans (fonctionnel, E2E, performance 50 utilisateurs, sécurité OWASP/STRIDE, licences, résilience et recette métier VSR) avant tout déploiement final.  
> **Responsable principal :** Responsable QA / Sécurité / Équipe complète | **Charge totale :** 10,0 JH | **Prérequis :** `MOD-00`..`MOD-21`.

#### `MOD-22-T01` — Consolidation de la couverture de tests unitaires et d'intégration (Backend & Frontend)
- **Rôle :** QA / Backend / Frontend | **Priorité :** `MUST` | **Charge :** 1,25 JH | **Prérequis :** `MOD-20`, `MOD-21`.
- **Livrables / Fichiers :** Rapports Cobertura/HTML Backend (`coverlet` + `ReportGenerator`) et Frontend (`vitest --coverage`).
- **Étapes pas-à-pas :**
  1. Mesurer la couverture globale et combler les manques sur les modules critiques (`Auth`, `RBAC`, `ExerciseStateMachine`, `Simulation`, `Msel`, `MetricsEngine`, `signalrClient`).
  2. Viser un seuil cible ≥ 80 % sur les services métiers backend et 100 % de réussite sans test *flaky*.
- **Critère d'acceptation :** 100 % des tests unitaires et d'intégration passent en CI avec couverture cible atteinte.
- **Vérification :** `dotnet test backend/MTSS.sln --collect:"XPlat Code Coverage"` + `npm run test -- --coverage`.

#### `MOD-22-T02` — Suite E2E Playwright des parcours critiques (`UC-01` à `UC-15`)
- **Rôle :** QA / Frontend | **Priorité :** `MUST` | **Charge :** 1,5 JH | **Prérequis :** `MOD-22-T01`.
- **Livrables / Fichiers :** `frontend/src/tests/e2e/full_journey.spec.ts`.
- **Étapes pas-à-pas :**
  1. Automatiser le scénario bout en bout complet : création ORBAT → création et validation scénario → instanciation exercice → inscription participants → lancement → bascule 2D/3D → déclenchement inject MSEL → AR → messagerie → SITREP → décision + approbation → tâches → clôture → évaluation qualitative → replay → export PDF/CSV.
  2. Exécuter sur Chromium et Firefox en résolutions `1920×1080` et `1366×768`.
- **Critère d'acceptation :** Le parcours complet passe de bout en bout sans erreur console ni erreur réseau `5xx`.
- **Vérification :** `npx playwright test --project=chromium --project=firefox`.

#### `MOD-22-T03` — Campagne de tests de charge et de performance (10 / 25 / 50 utilisateurs simultanés)
- **Rôle :** QA / Backend / DevOps | **Priorité :** `MUST` | **Charge :** 1,5 JH | **Prérequis :** `MOD-13-T07`, `MOD-21-T02`.
- **Livrables / Fichiers :** `tests/load/k6_mtss_load.js` (HTTP + WebSocket/SignalR), `docs/rapport_tests_charge.md`.
- **Étapes pas-à-pas :**
  1. Modéliser un profil réaliste par utilisateur : 1 connexion SignalR/WebSocket permanente + polling/lectures API + envoi messages + mises à jour tâches + chargement tuiles/entités pendant une simulation active à vitesse `2x`.
  2. Exécuter 3 paliers progressifs de 15 minutes chacun : **10**, **25**, puis **50 utilisateurs simultanés** (+ palier de marge à 75 si matériel suffisant).
  3. Relever : latence API P50/P95/P99, latence diffusion WS P95, `tick_drift_ms`, taux d'erreur, CPU/RAM serveur et connexions PostgreSQL.
  4. Optimiser tout goulot identifié (requêtes N+1, index manquants, pool DB) et re-mesurer.
- **Critère d'acceptation :** À 50 utilisateurs simultanés : 0 % d'erreurs `5xx`, API P95 < 300 ms, WS P95 < 250 ms, CPU < 80 %.
- **Vérification :** Publication de `docs/rapport_tests_charge.md`.

#### `MOD-22-T04` — Audit de sécurité applicative (OWASP Top 10 / STRIDE / headers / cloisonnement)
- **Rôle :** Sécurité / Backend | **Priorité :** `MUST` | **Charge :** 1,5 JH | **Prérequis :** `MOD-21-T06`.
- **Livrables / Fichiers :** `docs/rapport_audit_securite.md`, `backend/tests/MTSS.IntegrationTests/Security/OwaspSuiteTests.cs`.
- **Étapes pas-à-pas :**
  1. Vérifier systématiquement : protection SQLi (requêtes paramétrées 100 %), XSS stocké/réfléchi (messages, GeoJSON, SITREP, noms), CSRF (`SameSite=Strict` + headers), IDOR/BOLA sur tous les UUID, SSRF, brute-force, upload malveillant.
  2. Auditer la configuration Nginx (TLS 1.2/1.3, CSP, `X-Frame-Options`, `X-Content-Type-Options`, CORS strict sans `*` avec credentials).
  3. Vérifier l'absence de secrets codés en dur, de stacktraces en réponse HTTP et de fuite de données entre niveaux de classification / exercices.
  4. Consigner chaque constat, sa criticité et sa remédiation dans `docs/rapport_audit_securite.md` (en précisant qu'il s'agit d'une revue interne et non d'une homologation formelle indépendante).
- **Critère d'acceptation :** 0 vulnérabilité critique ou haute ouverte avant recette.
- **Vérification :** `dotnet test backend/MTSS.sln --filter FullyQualifiedName~.Security.` + revue du rapport.

#### `MOD-22-T05` — Audit SBOM, vulnérabilités de dépendances et conformité licences
- **Rôle :** DevOps / Sécurité | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-22-T04`.
- **Livrables / Fichiers :** `docs/sbom_et_licences_v1.0.md`.
- **Étapes pas-à-pas :**
  1. Exécuter `dotnet list backend/MTSS.sln package --vulnerable --include-transitive`, `npm audit` (Frontend) et un scan des images Docker (ex. `trivy` si disponible).
  2. Mettre à jour les paquets NuGet/npm affectés par des CVE critiques/hautes et régénérer les lockfiles (`packages.lock.json`, `package-lock.json`).
  3. Mettre à jour le registre final des licences logicielles et cartographiques (SBOM complet v1.0).
- **Critère d'acceptation :** 0 CVE critique non traitée/justifiée ; toutes les licences sont recensées et compatibles.
- **Vérification :** Exécution propre de `dotnet list package --vulnerable` et `npm audit --audit-level=high`.

#### `MOD-22-T06` — Tests de résilience et de fonctionnement 100 % hors ligne (mode LAN isolé)
- **Rôle :** QA / DevOps | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-21-T05`, `MOD-10-T06`.
- **Livrables / Fichiers :** `docs/rapport_tests_resilience_offline.md`.
- **Étapes pas-à-pas :**
  1. Couper totalement l'accès Internet de la machine hôte (et des postes clients de test).
  2. Démarrer toute la stack et exécuter un exercice complet (cartes 2D, 3D CesiumJS, MSEL, messagerie, SITREP, PDF) : vérifier zéro appel externe bloquant.
  3. Simuler un crash brutal du backend (`docker kill`) en plein exercice, redémarrer et vérifier la reprise intégrale via snapshot.
  4. Simuler une perte réseau de 30 s sur un poste client puis rétablissement et vérifier la resynchronisation.
- **Critère d'acceptation :** 100 % des scénarios hors ligne et de reprise après panne réussissent sans perte de données.
- **Vérification :** Rapport horodaté signé.

#### `MOD-22-T07` — Matrice de traçabilité finale et exécution des 5 scénarios de recette UAT
- **Rôle :** QA / Commanditaire / Instructeurs | **Priorité :** `MUST` | **Charge :** 1,5 JH | **Prérequis :** `MOD-22-T02`..`MOD-22-T06`.
- **Livrables / Fichiers :** `docs/matrice_tracabilite_v1.0.md`, `docs/cahier_recette_uat.md`.
- **Étapes pas-à-pas :**
  1. Consolider la matrice complète `REQ-F / REQ-NF → MOD-XX-TYY → TEST-xxx → Statut (PASS/FAIL)`.
  2. Conduire en conditions réelles (salle LAN avec 5 à 10 testeurs) les 5 scénarios UAT :
     - `UAT-01` : Administration, RBAC, isolation inter-exercices et sécurité ;
     - `UAT-02` : Conception ORBAT + scénario versionné + validation pré-lancement ;
     - `UAT-03` : COP 2D/3D hors ligne + bascule + fallback WebGL ;
     - `UAT-04` : Conduite d'un exercice complet multi-organisations (EXCON + MSEL + SITREP + COA/Décisions/Tâches) ;
     - `UAT-05` : Clôture, évaluation transparente, replay chronologique et export PDF/CSV anonymisé.
  3. Enregistrer chaque anomalie avec sévérité (`Bloquante`, `Majeure`, `Mineure`, `Cosmétique`).
- **Critère d'acceptation :** 100 % des exigences `MUST` sont tracées et validées par les utilisateurs pilotes.
- **Vérification :** Cahier de recette UAT complété et visé.

#### `MOD-22-T08` — Correction des anomalies de recette et signature du Procès-Verbal de Recette (VSR)
- **Rôle :** Équipe complète / Commanditaire | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-22-T07`.
- **Livrables / Fichiers :** `docs/PV_Recette_MTSS_v1.0.md` (ou `.pdf`), tag Git `v1.0.0-rc1`.
- **Étapes pas-à-pas :**
  1. Corriger 100 % des anomalies `Bloquantes` et toutes les `Majeures` dépassant le seuil de recette, avec test de non-régression automatisé pour chaque correctif.
  2. Documenter les anomalies `Mineures`/`Cosmétiques` résiduelles éventuelles dans le backlog V1.1.
  3. Faire signer le Procès-Verbal de Recette (VSR) autorisant le déploiement laboratoire (`J7 Go/No-Go`).
- **Critère d'acceptation :** **0 anomalie bloquante**, 0 anomalie majeure non contournée, CI 100 % verte, PV signé.
- **Vérification :** PV de recette archivé + tag Git créé.

---

## ÉTAPE 8 — DÉPLOIEMENT LAN HORS LIGNE, DOCUMENTATION & CLÔTURE

---

### Module `MOD-23` — Packaging LAN hors ligne, déploiement laboratoire, documentation et transfert

> **Objectif :** installer MTSS v1.0 sur le serveur Ubuntu Server LTS du laboratoire (y compris en réseau totalement isolé), remettre toute la documentation d'exploitation/utilisateur, former les équipes et clôturer proprement le projet.  
> **Responsable principal :** DevOps / Chef de projet / Équipe | **Charge totale :** 7,5 JH | **Prérequis :** `MOD-22`.

#### `MOD-23-T01` — Préparation et durcissement du serveur Ubuntu Server LTS (LAN)
- **Rôle :** DevOps / Admin SI | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-22-T08`.
- **Livrables / Fichiers :** `infra/scripts/setup_ubuntu_host.sh`, `docs/checklist_serveur_ubuntu.md`.
- **Étapes pas-à-pas :**
  1. Installer/vérifier Ubuntu Server 22.04 ou 24.04 LTS avec partitionnement dédié pour `/var/lib/docker` et `/srv/mtss/backups`.
  2. Configurer la synchronisation horaire (`chrony` sur serveur NTP interne LAN), le pare-feu `UFW` (autoriser uniquement `443/tcp` et `SSH` depuis poste d'administration), `fail2ban` SSH et un compte système dédié `mtss-ops`.
  3. Installer Docker Engine et le plugin Docker Compose (en ligne ou depuis paquets `.deb` hors ligne).
  4. Installer le certificat TLS interne (PKI de l'établissement ou CA interne de confiance déployée sur les postes clients).
- **Critère d'acceptation :** Le serveur passe la checklist de durcissement et expose uniquement les ports autorisés.
- **Vérification :** `ufw status verbose` + `docker compose version` + `chronyc tracking`.

#### `MOD-23-T02` — Construction du kit de déploiement 100 % hors ligne (`offline_bundle`)
- **Rôle :** DevOps | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-22-T08`.
- **Livrables / Fichiers :** `infra/scripts/build_offline_bundle.sh`, `infra/scripts/install_offline_bundle.sh`, archive `mtss-v1.0.0-offline.tar.gz` + `SHA256SUMS`.
- **Étapes pas-à-pas :**
  1. Exporter toutes les images Docker taguées `v1.0.0` (`backend`, `frontend`, `postgis`, `nginx`, `tileserver`) via `docker save` dans des archives compressées.
  2. Empaqueter les fichiers `docker-compose.yml`, `nginx/`, scripts d'exploitation, packs de tuiles 2D MBTiles/PMTiles, assets 3D CesiumJS locaux et script de *seeding* fictif.
  3. Générer le fichier `SHA256SUMS` permettant de vérifier l'intégrité du support amovible avant installation sur le LAN isolé.
  4. Rédiger `install_offline_bundle.sh` automatisant `sha256sum -c`, `docker load`, copie des volumes et contrôle pré-démarrage.
- **Critère d'acceptation :** Le kit s'installe intégralement sur une machine Ubuntu vierge **sans carte réseau reliée à Internet**.
- **Vérification :** Test d'installation à blanc sur VM Ubuntu isolée.

#### `MOD-23-T03` — Déploiement laboratoire LAN, migrations, bootstrap admin et *smoke tests*
- **Rôle :** DevOps / Admin SI | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-23-T01`, `MOD-23-T02`.
- **Livrables / Fichiers :** Instance MTSS v1.0 active sur le LAN, rapport de mise en service `docs/rapport_mise_en_service.md`.
- **Étapes pas-à-pas :**
  1. Transférer et vérifier `mtss-v1.0.0-offline.tar.gz`, créer le `.env` de laboratoire avec secrets forts générés localement (`chmod 600 .env`).
  2. Démarrer les services (`docker compose up -d`), appliquer les migrations EF Core (script SQL idempotent ou `dotnet ef database update`), exécuter `bootstrap_admin.sh` (`MTSS.Cli`) et charger optionnellement le jeu de démonstration fictif.
  3. Exécuter une série de *smoke tests* depuis 3 postes clients du LAN (connexion HTTPS sans alerte certificat si CA installée, affichage 2D/3D hors ligne, SignalR/WebSocket actif, création/lancement rapide d'un exercice test).
- **Critère d'acceptation :** Tous les conteneurs sont `healthy` et les 3 postes clients LAN accèdent à MTSS sans aucune erreur.
- **Vérification :** Rapport `docs/rapport_mise_en_service.md` complété.

#### `MOD-23-T04` — Mise en place des sauvegardes planifiées et test PRA réel en laboratoire
- **Rôle :** DevOps / Admin SI | **Priorité :** `MUST` | **Charge :** 0,75 JH | **Prérequis :** `MOD-23-T03`, `MOD-21-T05`.
- **Livrables / Fichiers :** Unité `systemd` timer (ou `cron`) de sauvegarde quotidienne + rapport PRA laboratoire.
- **Étapes pas-à-pas :**
  1. Activer l'exécution automatique quotidienne de `backup.sh` (avec copie vers un partage NAS/disque externe dédié si disponible).
  2. Planifier l'exécution hebdomadaire automatique de `verify_backup_restore.sh`.
  3. Exécuter en présence de l'administrateur SI un exercice réel de restauration complète et chronométrer le RTO effectif.
- **Critère d'acceptation :** Une sauvegarde automatique tourne sans intervention manuelle et la restauration complète réussit dans le RTO cible.
- **Vérification :** Logs du timer `systemd` + procès-verbal du test PRA.

#### `MOD-23-T05` — Rédaction finale des guides (Installation/Exploitation, Administrateur, Utilisateur)
- **Rôle :** Équipe technique / Chef de projet | **Priorité :** `MUST` | **Charge :** 1,75 JH | **Prérequis :** `MOD-23-T03`.
- **Livrables / Fichiers :**
  - `docs/Guide_Installation_et_Exploitation_MTSS.md` (incluant runbooks démarrage, arrêt propre, mise à jour/rollback, restauration, dépannage niveau 1 sur 8 pannes types) ;
  - `docs/Guide_Administrateur_MTSS.md` (comptes, RBAC, classification, audit, sauvegardes, mise à jour tuiles SIG) ;
  - `docs/Guide_Utilisateur_Instructeur_Participant_MTSS.md` (pas-à-pas illustré de préparation, animation EXCON, COP 2D/3D, MSEL, SITREP, décisions, RETEX/AAR).
- **Étapes pas-à-pas :**
  1. Rédiger chaque guide en français clair et structuré, aligné à 100 % sur l'interface livrée v1.0.
  2. Faire relire et exécuter les procédures par une personne n'ayant pas développé le module (test de compréhensibilité).
  3. Exporter les versions finales en PDF/DOCX prêtes pour distribution hors ligne.
- **Critère d'acceptation :** Un administrateur tiers redémarre et sauvegarde la plateforme en suivant uniquement le guide d'exploitation.
- **Vérification :** Relecture croisée + test des commandes documentées.

#### `MOD-23-T06` — Sessions de formation et transfert de compétences (Admin SI & Instructeurs)
- **Rôle :** Chef de projet / Lead Dev | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-23-T05`.
- **Livrables / Fichiers :** Support de formation `docs/Support_Formation_MTSS.md`, feuille d'émargement / attestation de transfert.
- **Étapes pas-à-pas :**
  1. Conduire un atelier pratique de 2 h avec les administrateurs SI (exploitation Docker, sauvegardes/restauration, ajout de tuiles SIG, gestion utilisateurs/audit).
  2. Conduire un atelier pratique de 3 h avec les instructeurs/évaluateurs (conception scénario, ORBAT, animation EXCON, MSEL, évaluation & replay).
  3. Recueillir les retours terrain pour alimenter la roadmap V1.1 / V2.0.
- **Critère d'acceptation :** Les administrateurs et instructeurs pilotent en autonomie complète un mini-exercice de démonstration.
- **Vérification :** Validation de l'atelier pratique par le commanditaire.

#### `MOD-23-T07` — Clôture officielle v1.0, tag de release et dossier de transition V2+
- **Rôle :** Chef de projet / Architecte | **Priorité :** `MUST` | **Charge :** 1,0 JH | **Prérequis :** `MOD-23-T04`..`MOD-23-T06`.
- **Livrables / Fichiers :** Tag Git signé `v1.0.0`, `docs/Rapport_Final_Cloture_MTSS_v1.0.md`, `docs/Feuille_de_Route_V2.md`.
- **Étapes pas-à-pas :**
  1. Vérifier la complétude de tous les livrables de la Partie O du cahier des charges.
  2. Publier le tag définitif `v1.0.0` et archiver le kit hors ligne + code + documentation sur le dépôt institutionnel.
  3. Rédiger `docs/Feuille_de_Route_V2.md` priorisant les évolutions post-MVP prêtes à brancher sur les interfaces livrées :
     - **Plugins de simulation V2+** (`ISimulationPlugin` livrée en `MOD-12-T06`) : modules d'arbitrage constructif d'engagements simulés, modélisation portées/détections, coordination simulée des appuis/feux, analyse avancée COA ;
     - **Interopérabilité & symbologie :** NATO APP-6D / MIL-STD-2525D, import/export MSDL/C-BML, passerelle DIS/HLA ;
     - **Sécurité & homologation institutionnelle :** déploiement en réseau classifié *air-gap*, chiffrement renforcé, ABAC multi-niveaux et audit d'homologation indépendant.
  4. Obtenir la signature du procès-verbal de clôture finale (`J8`).
- **Critère d'acceptation :** Tous les livrables sont archivés, le système tourne en autonomie sur le LAN et la clôture v1.0 est prononcée.
- **Vérification :** Signature du PV de clôture par le commanditaire.

---

## 2. Jalons de gouvernance (Go / No-Go) de bout en bout

| Jalon | Fin de module(s) | Critère impératif de franchissement (Go / No-Go) |
| --- | --- | --- |
| **`J0` Kickoff** | `MOD-00` | Décisions `DEC-xx` signées, ADR validés, registre licences vérifié, dépôt Git configuré. |
| **`J1` Socle** | `MOD-01`, `MOD-02` | `docker compose up` 100 % `healthy`, CI locale verte, migrations PostGIS + seeding idempotent validés. |
| **`J2` Cœur Métier** | `MOD-03`..`MOD-07` | Auth Argon2id/JWT + matrice RBAC 100 % verte, ORBAT anti-cycle, scénario versionné validé et exercice instanciable. |
| **`J3` COP 2D/3D** | `MOD-08`..`MOD-10` | Cartes 2D (Leaflet) et 3D (CesiumJS) synchronisées 100 % hors ligne + fallback WebGL prouvé. |
| **`J4` Simu + RT** | `MOD-11`..`MOD-13` | Déterminisme prouvé (`random_seed`), reprise après `docker kill`, 50 connexions SignalR concurrentes avec resynchro sans perte. |
| **`J5` Exercice Live** | `MOD-14`..`MOD-18` | Exercice complet jouable en direct (EXCON + MSEL + Chat + SITREP + COA/Décisions/Tâches). |
| **`J6` RETEX / AAR** | `MOD-19`, `MOD-20` | Indicateurs transparents vérifiés à la main, replay synchronisé fonctionnel, exports PDF/CSV anonymisables valides. |
| **`J7` Recette VSR** | `MOD-21`, `MOD-22` | 50 utilisateurs charge OK, 0 vulnérabilité critique/haute, 0 anomalie bloquante, 5 scénarios UAT signés. |
| **`J8` Livraison** | `MOD-23` | Déploiement labo LAN hors ligne validé, PRA testé, guides livrés, équipes formées, PV clôture v1.0 signé. |

---

## 3. Les 20 premières tâches à exécuter dans l'ordre exact (Semaines 1 à 3)

1. **`MOD-00-T01`** — Valider les décisions `DEC-xx` (framework React/Vue, PDF, niveaux de classification, calendrier).
2. **`MOD-00-T02`** — Initialiser Git, `.gitignore`, `.editorconfig`, `pre-commit` et conventions de commits.
3. **`MOD-00-T03`** — Créer l'arborescence monorepo (`backend/`, `frontend/`, `gis/`, `infra/`, `tests/`, `docs/`).
4. **`MOD-00-T04`** — Rédiger et valider les 6 ADR fondateurs (monolithe, simulation, SIG hors ligne, auth, WS, sécurité).
5. **`MOD-00-T05`** — Vérifier officiellement toutes les licences open-source et données cartographiques.
6. **`MOD-00-T06`** — Initialiser le registre des risques et importer les 163 tâches dans le suivi de projet.
7. **`MOD-01-T01`** — Initialiser la solution `.NET 8 LTS` (`MTSS.sln`), verrouillage NuGet centralisé et analyseurs Roslyn.
8. **`MOD-01-T02`** — Créer le squelette ASP.NET Core Web API (`IOptions`, Serilog JSON, `ProblemDetails` RFC 7807, `/health/*`).
9. **`MOD-01-T03`** — Initialiser le squelette Frontend React + TypeScript + Vite + `@microsoft/signalr` (zéro CDN externe).
10. **`MOD-01-T04`** — Écrire les Dockerfiles multi-stage non-root (`.NET 8` & Node/Nginx).
11. **`MOD-01-T05`** — Configurer `docker-compose.yml` (PostGIS, ASP.NET Core, Frontend, Nginx, réseaux isolés, volumes).
12. **`MOD-01-T06`** — Configurer Nginx (HTTPS LAN, certificats dev, proxy SignalR WebSocket, en-têtes sécurité).
13. **`MOD-01-T07`** — Mettre en place le pipeline CI automatisé (`dotnet build/test` + Vitest) + script `run_ci_local.sh`.
14. **`MOD-02-T01`** — Configurer `MtssDbContext` (EF Core 8 + Npgsql + NetTopologySuite), migrations EF et extension PostGIS.
15. **`MOD-02-T02`** — Migrer les tables Identité, RBAC et Sessions (`users`, `roles`, `permissions`, `user_sessions`).
16. **`MOD-02-T03`** — Migrer les tables Organisations/ORBAT, Scénarios, Versions et Exercices.
17. **`MOD-02-T04`** — Migrer les tables SIG (`map_layers`, `entities`, `resources`) et Simulation (`snapshots`, `logs`).
18. **`MOD-02-T05`** — Migrer les tables MSEL, Canaux, Messagerie, SITREP et Pièces jointes.
19. **`MOD-02-T06` & `T07`** — Migrer Décisions/Tâches/Évaluations/Audit et appliquer tous les index GiST/GIN/composites.
20. **`MOD-02-T08`** — Écrire et valider le script de *seeding* fictif idempotent (`J1` franchi → démarrage immédiat de `MOD-03`).
