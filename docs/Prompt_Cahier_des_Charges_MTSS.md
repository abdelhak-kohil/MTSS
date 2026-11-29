# Master Prompt — Cahier des Charges Complet du MTSS (v2.0)

## Système de simulation et d'entraînement à la planification opérationnelle et à la coordination

> **Objet du fichier :** ce document est un *Master Prompt* prêt à être copié dans un assistant IA (ou remis à une équipe d'ingénierie) afin de produire un **Cahier des Charges Fonctionnel et Technique (CCTP / SRS)** complet, cohérent, rigoureux et directement exploitable pour concevoir, développer, tester et déployer le prototype **MTSS**.

---

## Mode d'emploi rapide

1. **Personnaliser les variables (optionnel) :** ajuster le bloc *Variables de personnalisation* ci-dessous si votre contexte diffère des valeurs par défaut (organisme, taille d'équipe, calendrier, budget, stack).
2. **Choisir le mode d'exécution :**
   - **Mode par lots (fortement recommandé) :** copier tout le contenu à partir de `# PROMPT À UTILISER` ; l'assistant générera le cahier des charges en **7 lots successifs** sans perte de détail ni troncature. Répondre simplement `CONTINUER` après chaque lot.
   - **Mode mono-session :** uniquement sur des modèles disposant d'une très grande capacité de sortie, en changeant la variable `Mode de génération` sur `Complet en une passe`.
3. **Export PDF / DOCX :** le format Markdown produit (GitHub-Flavored Markdown + Mermaid) est directement compatible avec Pandoc, Typora, Obsidian ou MkDocs.

---

# PROMPT À UTILISER

## 0. Variables de personnalisation (contexte d'exécution)

> *Utilise les valeurs par défaut ci-dessous sauf modification explicite par l'utilisateur avant exécution.*

| Variable | Valeur par défaut |
| --- | --- |
| **Organisme commanditaire** | Établissement académique / laboratoire de recherche (à compléter en page de garde) |
| **Nom du projet** | **MTSS** — *Military Training Simulation System* (Système de simulation et d'entraînement à la planification opérationnelle et à la coordination) |
| **Version cible** | Prototype académique v1.0 (MVP) + trajectoire d'évolution v2.0+ documentée |
| **Équipe de référence (hypothèse)** | 3 à 5 personnes (Chef de projet/PO, Backend/Simulation, Frontend/SIG 2D-3D, DevOps/QA — profils cumulables) |
| **Horizon cible MVP** | 12 à 16 semaines (sprints de 2 semaines) |
| **Mode de déploiement initial** | Réseau local (LAN) isolé ou à connectivité intermittente (mode hors ligne supporté) |
| **Langue de rédaction et de l'IHM** | Français professionnel (terminologie technique cohérente, acronymes anglais standards explicités) |
| **Mode de génération** | **Incrémental en 7 lots** (voir Section 7 — ne jamais résumer ni omettre de sections) |

---

## Rôle, posture et niveau d'exigence

Agis simultanément comme :

- **Consultant senior en ingénierie des systèmes et ingénierie des exigences** (bonnes pratiques inspirées d'ISO/IEC/IEEE 29148 et ISO/IEC 25010) ;
- **Architecte logiciel de systèmes web distribués et temps réel** (C4 Model) ;
- **Ingénieur en modélisation et simulation (M&S)** (événements discrets et systèmes multi-agents) ;
- **Spécialiste SIG / WebGIS 2D et 3D** (environnement connecté et hors ligne) ;
- **Architecte sécurité applicative** (référentiels OWASP Top 10 / ASVS) ;
- **Chef de projet informatique et responsable QA / recette**.

Rédige un **Cahier des Charges Fonctionnel et Technique complet (CCTP / SRS)**, rédigé en **français administratif et technique irréprochable**, directement exploitable par une équipe de réalisation (chef de projet, développeur backend, développeur frontend, ingénieur simulation, ingénieur SIG, DevOps et responsable QA) pour savoir **exactement** quoi concevoir, coder, configurer, sécuriser, tester et livrer.

**Exigence de précision absolue :**

- Ne te limite jamais à des généralités ni à des résumés marketing.
- Décompose chaque module et chaque phase en **tâches atomiques, ordonnées, chiffrées et vérifiables**.
- Bannis toute formulation vague (« développer le module », « gérer les erreurs », « assurer la sécurité ») sans spécification concrète des entrées, opérations, règles de gestion, résultats attendus, critères d'acceptation mesurables et tests associés.
- Bannis tout raccourci paresseux (`...`, `etc.`, `à définir ultérieurement`, tableaux tronqués). Si une valeur ne peut être arrêtée sans mesure terrain ou décision du commanditaire, formule une **valeur cible provisoire** étiquetée `[HYP-xx]` ou `[DEC-xx]`.

---

## 1. Contexte, vision et cadrage du périmètre

### 1.1 Présentation générale

**Nom du projet :** MTSS — *Military Training Simulation System*  
**Désignation française :** Système de simulation et d'entraînement à la planification opérationnelle et à la coordination.

Le MTSS est un **prototype académique de simulation d'exercices assistés par ordinateur (CAX / CPX)** destiné à la formation, à la recherche méthodologique et à l'évaluation de la coordination inter-organisations. Il permet :

- à un **instructeur / directeur d'exercice (EXCON)** de concevoir, paramétrer, lancer, superviser et animer un exercice simulé ;
- à **plusieurs participants** rattachés à des organisations ou unités simulées (fictives ou issues d'un ordre de bataille d'exercice) de se connecter simultanément à une session partagée ;
- de consulter une **situation commune de référence (COP — *Common Operational Picture*)** en 2D et en 3D ;
- de recevoir et traiter des **événements / injects pédagogiques (MSEL — *Master Scenario Events List*)** ;
- d'échanger via une **messagerie structurée** et de soumettre des **comptes rendus normalisés (SITREP)** ;
- de piloter des **décisions, ordres/tâches de planification et de coordination** ainsi que l'engagement des **ressources et moyens opérationnels simulés** ;
- d'analyser les performances et de conduire un **retour d'expérience (RETEX / AAR — *After Action Review*)** objectif et rejouable.

### 1.2 Domaines fonctionnels prioritaires (Socle MVP)

Le système doit couvrir prioritairement les domaines suivants :

- Planification opérationnelle et tactique, coordination inter-organisations et suivi décisionnel ;
- Conception, versionnement et pilotage d'exercices et de scénarios d'entraînement (fictifs, publics ou doctrinaux) ;
- Gestion des ressources, moyens opérationnels simulés, capacités et flux logistiques ;
- Gestion de la chronique d'événements, incidents et injects pédagogiques (MSEL) ;
- Communication multi-canaux, comptes rendus structurés (SITREP) et traçabilité ;
- Visualisation géographique partagée 2D et 3D (COP), y compris en réseau local hors ligne ;
- Simulation constructive déterministe contrôlée par le serveur (horloge simulée, entités, états, transitions) ;
- Évaluation transparente (indicateurs objectifs + grille qualitative) et relecture chronologique (AAR).

### 1.3 Périmètre du MVP vs Modules opérationnels simulés et trajectoire d'évolution (V2+)

Afin de garantir une cohérence absolue sur l'ensemble du cahier des charges, distinguer impérativement deux horizons alignés sur une même architecture extensible :

1. **Périmètre du socle v1.0 (MVP d'entraînement et de coordination) :**
   - Outil académique et institutionnel de **simulation d'exercices (CAX / CPX)** centré en v1.0 sur la planification, la chaîne de commandement simulée (ORBAT), la gestion de moyens et ressources, les injects MSEL, la COP 2D/3D, la messagerie/SITREP et le RETEX/AAR.
   - **Jeux de données du développement et de la démonstration v1.0 :** le développement, la recette et les démonstrations reposent par défaut sur des **entités, organisations, ressources et scénarios fictifs** ou issus de **jeux de données publics autorisés** (OpenStreetMap, Natural Earth, jeux synthétiques). Le système reste un simulateur d'entraînement autonome, déconnecté de tout équipement réel de conduite de tir ou système d'armes réel.

2. **Modules opérationnels simulés et évolutions ultérieures (V2+ — architecture extensible) :**
   - L'architecture du MTSS doit être conçue dès la v1.0 de manière **modulaire et extensible (interfaces de plugins / adaptateurs découplés)** afin de permettre l'ajout ultérieur, dans un cadre d'entraînement institutionnel gouverné, de **modules opérationnels et tactiques simulés**, incluant :
     - la modélisation et l'arbitrage constructif d'engagements simulés en exercice (calculs d'engagement abstraits, zones de portée/détection, règles d'attrition et d'arbitrage doctrinal) ;
     - la simulation pédagogique de la coordination des appuis et des feux (procédures simulées de demande, de déconfliction et de conduite d'appuis en poste de commandement) ;
     - l'entraînement au processus doctrinal de planification tactique, d'analyse comparative de modes d'action (COA) et de cycle de ciblage interarmées (procédures d'état-major simulées) ;
     - la symbologie tactique standardisée (NATO APP-6D / MIL-STD-2525D), la simulation logistique multi-échelons, le couplage environnemental/météo enrichi et les passerelles d'interopérabilité M&S (MSDL, C-BML, DIS, HLA).
   - *Limite structurelle :* l'ensemble de ces extensions demeure strictement dans le domaine de la **simulation d'entraînement** (aucune interface de contrôle, de commande ou de guidage d'armes réelles).
   - **Prise en charge future de données sensibles, classifiées ou issues d'opérations réelles :** le modèle de données (Partie F) et l'architecture de sécurité (Partie L) doivent intégrer dès la conception le **marquage de classification** paramétrable ainsi que la spécification complète des prérequis obligatoires avant tout déploiement institutionnel sur données sensibles ou classifiées (réseau isolé *air-gap*, chiffrement au repos et en transit, contrôle d'accès renforcé RBAC/ABAC par niveau d'habilitation, cloisonnement physique des environnements, journalisation infalsifiable et **homologation de sécurité formelle**).

---

## 2. Paramètres techniques et hypothèses de référence

Prends les paramètres ci-dessous comme base de conception. Pour chaque choix technologique, **évalue brièvement son adéquation, ses limites connues, sa licence open-source, ses dépendances critiques (notamment en mode LAN hors ligne) et propose au moins une alternative crédible**. Ne suppose pas que tous les composants optionnels doivent être déployés dès le MVP.

| Catégorie | Élément de référence | Précisions / points à évaluer |
| --- | --- | --- |
| **Nature du projet** | Prototype académique (CAX / CPX) | Évolutif vers une plateforme institutionnelle de formation |
| **Architecture cible** | Application web client-serveur (monolithe modulaire) | Éviter les microservices non justifiés pour 5–50 utilisateurs |
| **Charge cible** | 5 à 50 utilisateurs simultanés (1 à 3 exercices actifs) | Préciser la marge de montée en charge (ex. 100 utilisateurs) |
| **Déploiement initial** | Réseau local (LAN), fonctionnel sans accès Internet | Stratégie complète de fonctionnement hors ligne exigée |
| **Backend** | **ASP.NET Core (.NET 8 LTS, C#)** + FluentValidation + EF Core 8 + Npgsql | Préciser la séparation entre API HTTP/SignalR et services d'arrière-plan (`BackgroundService`) |
| **Frontend** | **React 18 + TypeScript + Vite** + HTML5/CSS3 (éviter Blazor pour la carte 2D/3D) | Justifier le choix de React/TS face à Vue/Blazor pour l'interop Leaflet + CesiumJS |
| **Cartographie 2D** | Leaflet (avec couches GeoJSON + tuiles locales MBTiles / PMTiles) | Gérer attribution, licences et serveur de tuiles hors ligne |
| **Visualisation 3D** | CesiumJS (avec imagerie/terrain locaux ou ellipsoïde WGS84 + glTF) | Éviter la dépendance bloquante à Cesium ion en LAN ; prévoir un fallback WebGL |
| **Moteur de simulation** | Moteur natif **C# (.NET 8)** événementiel discret & agents (`BackgroundService` + `PeriodicTimer` + `System.Threading.Channels`) | Évaluer les bénéfices de performance/multithreading natif C# et documenter la passerelle optionnelle vers un sidecar Python/Mesa si besoin de recherche spécifique |
| **Base de données** | PostgreSQL 16+ + PostGIS 3.4+ (via **EF Core 8 + Npgsql + NetTopologySuite**) | SRID standardisé (EPSG:4326 stockage / EPSG:3857 affichage), indexation GiST, EF Migrations |
| **Temps réel** | **ASP.NET Core SignalR** sur WebSocket (protocole JSON versionné et séquencé) | Groupes par exercice/organisation, reconnexion `@microsoft/signalr`, heartbeat et rattrapage via `event_seq` |
| **Cache / Backplane** | Redis **uniquement si justifié** (ex. backplane SignalR en déploiement multi-instances) | Privilégier une instance monolithique unique + PostgreSQL pour le MVP (5–50 utilisateurs) |
| **Conteneurisation** | Docker + Docker Compose (images officielles `mcr.microsoft.com/dotnet/aspnet:8.0`) | Pas de Kubernetes en MVP sauf justification documentée ; déploiement natif Linux/Windows également possible |
| **Reverse proxy & TLS** | Nginx (terminaison TLS locale / PKI interne + proxy HTTP/SignalR WebSocket) | Configuration dédiée aux timeouts et upgrades WebSocket pour SignalR |
| **Système serveur** | Ubuntu Server LTS (22.04 ou 24.04 LTS) — *ou Windows Server si requis par l'institution* | Durcissement système de base (pare-feu UFW, utilisateurs non-root) |
| **Préparation SIG** | QGIS (préparation et validation des couches GeoJSON / GeoPackage) | Workflow documenté QGIS → validation NetTopologySuite → import MTSS |
| **Rapports & exports** | Génération PDF C# (ex. **PdfSharp / MigraDoc** MIT ou **QuestPDF** selon licence vérifiée) + exports CSV/JSON | Rendu reproductible hors ligne sans navigateur headless ni dépendance cloud ; vérifier strictement les licences |
| **Qualité & tests** | **xUnit**, `WebApplicationFactory`, **Testcontainers (PostGIS)**, Vitest, Playwright (E2E), k6/Locust, Roslyn Analyzers / `dotnet format` | Pipeline CI simple exécutable en local (y compris avec cache NuGet hors ligne) |
| **Gestion de versions** | Git (workflow de branches clair, ex. GitHub Flow ou GitFlow simplifié) | Convention de commits et revue de code |
| **Données de démo** | Jeu de données 100 % fictif et non sensible (fourni via script de *seeding*) | Scénario pédagogique complet prêt à l'emploi pour la recette |

---

## 3. Objectifs du document, codification et anti-redondance

### 3.1 Finalités du cahier des charges

Le document final doit constituer la **référence contractuelle et technique unique** pour :

1. Cadrer précisément le périmètre (MVP, exclusions, trajectoire V2+) ;
2. Définir les parties prenantes, profils utilisateurs, cas d'utilisation et droits (RBAC) ;
3. Spécifier de façon exhaustive les exigences fonctionnelles et règles de gestion des 12 modules ;
4. Définir des exigences non fonctionnelles chiffrées, vérifiables et testables ;
5. Spécifier l'architecture logique, applicative, temps réel, simulation et physique ;
6. Concevoir le modèle de données relationnel/spatial (ERD, dictionnaire, DDL SQL, migrations) ;
7. Définir les contrats d'interface API REST et le protocole temps réel **SignalR / WebSocket** ;
8. Spécifier l'ergonomie, les 15 écrans clés, les états limites et l'accessibilité ;
9. Planifier la réalisation phase par phase (WBS, chemin critique, sprints MVP) ;
10. Établir la stratégie de tests, la matrice de traçabilité et les critères de recette ;
11. Spécifier le déploiement LAN/hors ligne, l'exploitation, la sécurité, les coûts, les risques et les livrables.

### 3.2 Conventions de codification obligatoires

Applique strictement cette nomenclature sur l'ensemble du document afin d'assurer une **traçabilité intégrale sans rupture** :

| Artefact | Format d'identifiant | Exemple |
| --- | --- | --- |
| Exigence fonctionnelle | `REQ-F-Mxx-yyy` | `REQ-F-M01-001` |
| Exigence non fonctionnelle | `REQ-NF-<DOM>-yyy` | `REQ-NF-PERF-001` |
| Règle de gestion | `RG-Mxx-yy` | `RG-M03-04` |
| Cas d'utilisation | `UC-xx` | `UC-05` |
| Module fonctionnel | `Mxx` | `M01` à `M12` |
| Tâche de réalisation | `Mxx-Tyy` (ou `Pxx-Tyy` pour les phases transverses P0, P1, P12, P13) | `M04-T03`, `P01-T02` |
| Endpoint API REST | `EP-<DOM>-yy` | `EP-AUTH-01` |
| Événement temps réel (SignalR / WS) | `WS-<TYPE>-yy` | `WS-SIM-01` |
| Écran d'interface | `SCR-xx` | `SCR-06` |
| Cas de test | `TEST-<NIV>-yyy` (`U`, `API`, `INT`, `WS`, `E2E`, `SIG`, `PERF`, `SEC`, `OPS`, `UAT`) | `TEST-SEC-004` |
| Risque projet | `RISK-xx` | `RISK-03` |
| Hypothèse à confirmer | `HYP-xx` | `HYP-02` |
| Décision commanditaire | `DEC-xx` | `DEC-01` |

Utilise systématiquement la priorisation **MoSCoW** : `MUST` (obligatoire MVP), `SHOULD` (important MVP si capacité), `COULD` (optionnel / confort), `WON'T` (explicitement hors MVP / reporté V2+).

### 3.3 Principe de source unique de vérité (anti-redondance)

Pour éviter un document enflé et contradictoire :

- Chaque tableau canonique est défini **une seule fois** dans sa partie dédiée (ex. Matrice RBAC complète en Partie B, Dictionnaire de données en Partie F, Contrat API en Partie G, Registre des risques en Partie N).
- Les autres parties et la **Partie P (Annexes)** référencent les identifiants sans recopier intégralement des tableaux déjà fournis, sauf pour les annexes autonomes dédiées (glossaire, catalogue MSEL type, exemples JSON complets, matrice de traçabilité consolidée, licences et sources officielles).

---

## 4. Structure obligatoire du cahier des charges final

Rédige le cahier des charges en respectant **exactement** cette structure (Parties A à P).

### Partie A — Cadre général

1. **Page de garde** : titre complet, acronyme, version (`v1.0-DRAFT`), date, statut, organisme commanditaire (`[À compléter]`), auteurs/rôles.
2. **Historique des versions et tableau de validation** (rédaction, relecture, approbation).
3. **Table des matières complète** (hiérarchisée jusqu'au niveau 3).
4. **Résumé exécutif** (1 page max : enjeu, solution, périmètre MVP, architecture, calendrier, ordre de grandeur budgétaire).
5. **Contexte et justification** (besoins pédagogiques et de recherche en simulation de coordination).
6. **Problématique** (limites des exercices papier/tableur, besoin d'une COP partagée, traçabilité et RETEX objectif).
7. **Objectifs généraux et objectifs spécifiques (SMART)**.
8. **Résultats attendus et indicateurs de succès du projet**.
9. **Définitions, acronymes et glossaire de cadrage** (CAX, CPX, COP, EXCON, MSEL, SITREP, AAR/RETEX, RBAC, SIG, SRID, etc.).
10. **Références, normes et cadres méthodologiques** (ISO/IEC/IEEE 29148, ISO/IEC 25010, OWASP ASVS, WCAG 2.1, OGC/RFC 7946 — en rappelant qu'ils servent de guides méthodologiques et non de certification).

---

### Partie B — Périmètre, parties prenantes et analyse des besoins

1. **Périmètre fonctionnel global**.
2. **Périmètre technique et environnements cibles** (développement, recette, laboratoire LAN).
3. **Périmètre inclus dans le MVP (`MUST` / `SHOULD`)**.
4. **Éléments explicitement exclus du MVP (`WON'T`)** (alignés avec la Section 1.3).
5. **Trajectoire d'évolutions possibles hors MVP (V2+)**.
6. **Hypothèses structurantes** (tableau `HYP-01`..`HYP-xx`).
7. **Contraintes** (techniques, organisationnelles, réseau/hors ligne, juridiques/licences, sécurité, budgétaires).
8. **Dépendances externes et prérequis** (matériel labo, jeux de données SIG, validation commanditaire).
9. **Parties prenantes** (commanditaire, équipe pédagogique, chercheurs, administrateur SI, équipe de développement, participants).
10. **Profils utilisateurs et responsabilités** :
    - Distinguer explicitement les **rôles système globaux** (`Administrateur`, `Instructeur`, `Utilisateur standard`) des **rôles contextuels par exercice** (`Directeur d'exercice / EXCON`, `Coordinateur d'organisation`, `Participant`, `Observateur / Évaluateur`).
11. **Cas d'utilisation principaux (`UC-01` à `UC-15` minimum)** :
    - Pour chaque `UC-xx`, fournir impérativement : identifiant, acteur principal, acteurs secondaires, objectif, déclencheur, préconditions, scénario nominal numéroté, scénarios alternatifs/variantes, scénarios d'erreur/exception, postconditions et critères de validation.
12. **Parcours utilisateurs détaillés de bout en bout** (au minimum : préparation & lancement par l'instructeur ; participation en salle d'exercice ; gestion d'incident MSEL + décision + compte rendu ; clôture & RETEX).
13. **Matrice canonique des rôles et permissions (RBAC)** : tableau croisé `Ressource × Action (CRUD + actions métier)` par rôle système et par rôle d'exercice, incluant les règles d'isolation entre exercices et organisations.

---

### Partie C — Exigences fonctionnelles détaillées par module (M01 à M12)

Pour **chacun des 12 modules** ci-dessous, respecter obligatoirement le gabarit suivant :

1. **Objectif et périmètre du module** (inclus / exclus) ;
2. **Acteurs autorisés et règles d'habilitation** (renvoi à la matrice RBAC) ;
3. **Exigences fonctionnelles détaillées** (tableau `REQ-F-Mxx-yyy`, intitulé, description précise, priorité MoSCoW, critère d'acceptation mesurable) ;
4. **Règles de gestion (`RG-Mxx-yy`) et machine à états** (diagramme Mermaid `stateDiagram-v2` si pertinent) ;
5. **Écrans et composants d'interface associés** (renvoi `SCR-xx`) ;
6. **Données manipulées** (entités/tables et validations clés) ;
7. **Dépendances amont et aval avec les autres modules** ;
8. **Cas d'erreur, cas limites et comportements attendus** ;
9. **Plan de tâches du module** (tableau structuré `Mxx-Tyy` conforme au Modèle 2 de la Section 5) ;
10. **Tests fonctionnels associés (`TEST-xxx`) et livrables du module**.

#### Module M01 — Authentification, utilisateurs et habilitations
Couvrir au minimum :
1. Définition et séparation des rôles système et des rôles par exercice ;
2. Parcours de connexion, déconnexion et rafraîchissement de session ;
3. Hachage robuste des mots de passe (Argon2id recommandé, ou bcrypt), politique de complexité et protection anti-brute-force (rate limiting / verrouillage temporaire) ;
4. Gestion sécurisée des sessions/tokens (JWT courte durée + refresh token rotatif en cookie `HttpOnly`/`Secure`/`SameSite`, révocation explicite) ;
5. Contrôle d'accès RBAC/ABAC strict côté serveur (politiques d'autorisation ASP.NET Core `IAuthorizationHandler`) sur chaque contrôleur HTTP et Hub SignalR ;
6. Cycle de vie des comptes (création, modification, activation/désactivation, réinitialisation sécurisée du mot de passe par l'administrateur, bootstrap sécurisé du premier administrateur) ;
7. Journalisation d'audit des connexions réussies/échouées et des changements d'habilitation ;
8. Tests positifs et négatifs d'authentification et d'autorisation (matrice de non-régression RBAC).

#### Module M02 — Gestion des organisations, ordre de bataille (ORBAT) et participants
Couvrir au minimum :
1. CRUD des organisations et unités simulées (nom, code, échelon, type, couleur/symbole, description) ;
2. Structure hiérarchique de commandement et ordre de bataille (ORBAT) simulé (relations parent/enfant, rattachement organique ou opérationnel d'exercice, contrôle anti-cycle) ;
3. Rattachement des utilisateurs aux organisations ;
4. Inscription des participants à une instance d'exercice ;
5. Attribution et modification des rôles propres à l'exercice ;
6. Gestion des invitations/affectations et retraits (sans perte de l'historique des actions passées) ;
7. Suivi des listes de participants et statut de présence temps réel (connecté, inactif, déconnecté) ;
8. Cloisonnement strict des données entre exercices, gestion des niveaux de confidentialité/classification configurables et paramétrage des règles de visibilité inter-organisations (brouillard d'information / visibilité sélective par camp ou organisation).

#### Module M03 — Gestion des scénarios et exercices
Couvrir au minimum :
1. Création d'un scénario (titre, résumé, objectifs pédagogiques, durée cible, fuseau/date simulée initiale, balises) ;
2. Versionnement des scénarios (`v1.0`, `v1.1`...) avec **immutabilité obligatoire** d'une version dès qu'un exercice actif ou terminé la référence ;
3. Définition des organisations participantes et règles de visibilité initiales ;
4. Configuration de l'emprise et de l'environnement géographique fictif (couches, fond de carte, zone d'intérêt) ;
5. Définition des entités initiales et dotations en ressources génériques ;
6. Préparation de la chronique initiale d'événements/injects (MSEL) ;
7. Moteur de validation de cohérence pré-lancement (contrôles bloquants empêchant le démarrage d'un scénario incomplet : au moins 1 organisation, 1 instructeur, emprise valide, ressources cohérentes) ;
8. Duplication, archivage et import/export JSON d'un scénario ;
9. Instanciation d'un exercice à partir d'une version figée de scénario ;
10. Cycle de vie complet de l'exercice : `brouillon` → `prêt` → `en_cours` ↔ `suspendu` → `terminé` → `archivé`, avec table exhaustive des transitions autorisées, acteurs habilités et effets de bord.

#### Module M04 — Environnement géographique 2D (COP 2D)
Couvrir au minimum :
1. Sélection et bascule entre fonds cartographiques autorisés (en ligne optionnel et **local hors ligne obligatoire** via serveur de tuiles MBTiles/PMTiles) ;
2. Gestion transparente des sources de données, métadonnées et attributions légales ;
3. Chargement, validation (syntaxe RFC 7946, validité géométrique PostGIS `ST_IsValid`, quota de taille) et affichage de couches GeoJSON importées (y compris depuis QGIS) ;
4. Affichage des zones fictives, points d'intérêt, corridors logistiques, infrastructures génériques et entités simulées avec symbologie claire et non ambiguë ;
5. Gestionnaire de couches : visibilité, ordre d'empilement (z-index), opacité et légende dynamique ;
6. Fiches descriptives interactives (popup/panneau latéral) des objets sélectionnés ;
7. Filtrage multicritères (catégorie, organisation, statut, fenêtre temporelle) et recherche par nom/identifiant ;
8. Contrôles de navigation (emprise initiale du scénario, zoom, mesure de distance/surface, affichage des coordonnées WGS84 / EPSG:4326) ;
9. Gestion gracieuse de l'indisponibilité d'un serveur de tuiles ou d'une couche corrompue (mode dégradé sans plantage) ;
10. Contrôles d'intégrité spatiale (bornes longitude/latitude, cohérence SRID entre Leaflet et PostGIS).

#### Module M05 — Environnement géographique 3D (COP 3D)
Couvrir au minimum :
1. Intégration de CesiumJS dans le frontend TypeScript (cycle de vie mémoire et contexte WebGL maîtrisés) ;
2. Configuration du globe, de la caméra (limites d'altitude, inclinaison, raccourcis de recentrage) et de l'éclairage ;
3. Chargement de jeux de données de démonstration autorisés et **mode 100 % autonome en LAN** (imagerie locale TMS/WMTS ou Natural Earth, terrain local quantized-mesh ou ellipsoïde WGS84 par défaut, modèles 3D glTF/GLB locaux — aucune dépendance bloquante à Cesium ion) ;
4. Affichage des entités génériques, zones extrudées, trajets et statuts en 3D ;
5. Fiches contextuelles synchronisées avec le panneau de détails ;
6. **Synchronisation bidirectionnelle 2D ↔ 3D** : emprise/caméra, couche active, filtres appliqués et entité sélectionnée ;
7. Bascule fluide 2D / 3D (et mode vue unique optimisée pour économiser le GPU) ;
8. Optimisation du rendu (clustering/LOD, limitation de la fréquence de mise à jour des positions, déchargement propre des ressources GPU) ;
9. Détection des postes sans WebGL ou sans accélération matérielle suffisante avec bascule automatique et message explicite vers la vue 2D ;
10. Protocole de tests de performance (FPS, mémoire navigateur, temps de chargement) sur postes standards de laboratoire.

#### Module M06 — Moteur de simulation constructive modulaire
*Rappel de cadrage : le socle v1.0 couvre la simulation constructive de base (horloge, entités, déplacements, ressources, logistique, incidents, conditions environnementales et coordination) et expose une architecture de plugins prête à accueillir en V2+ des modules de simulation tactique et opérationnelle (arbitrage d'engagements simulés, coordination simulée des appuis/feux, modélisation des portées et détections), strictement en contexte d'entraînement et sans interface avec des systèmes d'armes réels.*

Couvrir au minimum :
1. **Horloge de simulation** : distinction stricte entre heure réelle (`wall_clock_utc`) et heure simulée (`sim_time`), gestion de la vitesse (`0.5x`, `1x`, `2x`, `5x`, `10x`), pause, reprise et arrêt ;
2. Modèle d'état global de l'exercice et isolation totale entre exercices concurrents ;
3. Typologie des entités simulées (postes de commandement, unités de manœuvre et de soutien, centres logistiques, moyens/capteurs génériques, infrastructures) avec positions, capacités et attributs dynamiques ;
4. Automates d'états et transitions autorisées des entités (ex. `disponible`, `en_déplacement`, `en_mission`, `en_soutien`, `dégradé`, `indisponible`, `maintenance`) ;
5. Modèle de ressources et capacités opérationnelles simulées (consommables, véhicules, moyens de soutien, capacités de communication, effectifs) avec niveaux, seuils d'alerte et délais de réapprovisionnement ;
6. Catalogue de règles de transition et d'événements abstraits (dégradation météo, indisponibilité temporaire, délai administratif/opérationnel, panne réseau simulée) ;
7. Ordonnanceur d'événements discrets (et agents abstraits C# si pertinents), exécuté via `BackgroundService` / `PeriodicTimer` et `System.Threading.Channels`, clairement découplé du pipeline HTTP ASP.NET Core ;
8. Pilotage en direct : démarrage, pause, reprise, changement de vitesse, arrêt propre ;
9. **Autorité stricte du serveur** sur l'état partagé (aucune mutation directe d'état par le client) ;
10. Journal événementiel séquencé (`event_seq`) et **snapshots périodiques** en base PostgreSQL permettant la reprise après crash serveur et la relecture (M11) ;
11. **Déterminisme et reproductibilité** via graine pseudo-aléatoire enregistrée (`random_seed`), tests de déterminisme et de cohérence d'état ;
12. Définition explicite d'une **interface d'extension (contrat de plugin interne versionné)** permettant de brancher en V2+ des modules d'arbitrage constructif et de simulation tactique (calculs d'engagement simulés, coordination des appuis simulés, analyse de modes d'action) sans modifier le noyau v1.0.

#### Module M07 — Gestion des événements et injects pédagogiques (MSEL)
Couvrir au minimum :
1. Catalogue réutilisable de modèles d'événements (*event templates*) catégorisés (technique, logistique, météo/environnement, communication, coordination/administratif) ;
2. Création d'un inject manuel en direct par l'instructeur (EXCON) ;
3. Programmation d'une chronique MSEL (déclenchement sur horloge simulée ou condition simple, import/export CSV ou JSON) ;
4. Ciblage précis des destinataires (tous les participants, organisations spécifiques, rôles ou utilisateurs précis) ;
5. Diffusion temps réel avec notification visuelle et sonore optionnelle ;
6. Cycle de vie et suivi de traitement (`planifié` → `déclenché` → `accusé_réception` → `en_traitement` → `clôturé` / `annulé`), incluant suivi des délais de prise en compte (SLA) ;
7. Enregistrement des réponses et liaison vers les décisions/tâches/comptes rendus déclenchés ;
8. Correction ou annulation d'un inject selon les droits, avec notification rectificative si déjà diffusé ;
9. Historique complet et immuable (auteur, horodatage réel et simulé, modifications).

*Exemples d'injects de démonstration à spécifier :* panne informatique simulée, rupture d'approvisionnement logistique, coupure d'un relais de communication, alerte météorologique dégradant les délais de transit, demande urgente de renfort administratif/logistique inter-organisations.

#### Module M08 — Communication et comptes rendus structurés (SITREP)
Couvrir au minimum :
1. Création automatique et manuelle de canaux cloisonnés par exercice (général, par organisation, bilatéral inter-organisations, canal privé EXCON/Instructeurs) ;
2. Messagerie instantanée temps réel avec ordre déterministe (`event_seq`), indicateurs d'envoi et de lecture ;
3. Mentions, niveaux de priorité (`normal`, `important`, `urgent`) et notifications ciblées ;
4. **Comptes rendus structurés (SITREP, demande de ressource, rapport d'incident)** basés sur des formulaires typés validés par schéma JSON (distincts du fil de chat libre) ;
5. Mécanisme d'accusé de réception horodaté (heure réelle + heure simulée) ;
6. Recherche plein texte et filtrage (canal, auteur, organisation, type, priorité, période) ;
7. Conservation immuable des horodatages, auteurs et statuts ;
8. Gestion optionnelle des pièces jointes (`SHOULD` — liste blanche MIME ex. PDF/PNG/CSV, taille max, stockage hors racine web, renommage UUID, sans exécution) ;
9. Contrôle strict des droits d'accès par canal et cloisonnement multi-exercices ;
10. Tests de déconnexion/reconnexion SignalR/WebSocket avec **récupération sans perte ni doublon** des messages manqués (`last_event_seq` + `client_msg_id` idempotent).

#### Module M09 — Tableau de bord et contrôle instructeur (EXCON)
Couvrir au minimum :
1. Synthèse en temps réel de l'exercice (statut, horloge réelle/simulée, vitesse, alertes actives) ;
2. Moniteur de présence des participants (connectés, latence/dernier heartbeat, organisation, déconnexions anormales) ;
3. File des événements MSEL (à venir, en attente d'accusé de réception, en retard par rapport au SLA) ;
4. Indicateurs live d'activité et de progression (tâches ouvertes/bloquées, décisions en attente, tension sur les ressources) ;
5. Commandes de pilotage : lancer, suspendre, reprendre, modifier la vitesse d'horloge, terminer l'exercice ;
6. Déclenchement rapide d'un inject planifié (avance/report) ou création d'un inject ad hoc ;
7. Consultation temps réel des journaux d'exercice et du flux multi-canaux (vue omnisciente EXCON) ;
8. Prise de notes horodatées d'observation par l'instructeur/évaluateur en direct (réutilisées en M11) ;
9. Confirmation explicite (modale avec saisie de confirmation) pour toute action critique ou irréversible (arrêt définitif, annulation d'inject, réinitialisation) ;
10. Journalisation complète et immuable de toutes les commandes de contrôle (qui, quoi, quand, état avant/après).

#### Module M10 — Décisions, ordres, tâches et coordination
Couvrir au minimum :
1. Création de tâches, missions et ordres de coordination (titre, objectif, catégorie opérationnelle/tactique/logistique/administrative/incident, priorité, échéance en temps simulé) ;
2. Affectation à une organisation et/ou un participant responsable ;
3. Suivi du cycle de vie (`à_faire`, `en_cours`, `bloqué`, `terminé`, `annulé`) avec motif obligatoire en cas de blocage ou d'annulation ;
4. Gestion des dépendances entre tâches (prérequis avec détection anti-cycle) ;
5. Soumission de décisions, propositions de modes d'action (COA) ou demandes d'emploi de moyens (contexte, options envisagées, impact estimé sur les ressources, liaison à un événement MSEL ou un SITREP) ;
6. Circuit de validation hiérarchique configurable (`brouillon` → `soumise` → `en_revue` → `approuvée` / `rejetée` / `révision_demandée`) ;
7. Fil de commentaires horodatés sur les tâches et décisions ;
8. Vue consolidée d'avancement (tableau Kanban / liste filtrable + indicateurs de retard par organisation) ;
9. Traçabilité croisée : `Événement MSEL` ↔ `Décision / Ordre` ↔ `Tâches & missions induites` ↔ `Moyens et ressources mobilisés` ;
10. Historique complet et auditable de toutes les transitions et modifications.

#### Module M11 — Évaluation et retour d'expérience (RETEX / AAR)
Couvrir au minimum :
1. Définition d'un référentiel transparent d'indicateurs quantitatifs avec **formules mathématiques explicites, unités, pondérations configurables, limites méthodologiques et règles d'interprétation** (interdiction formelle de tout score « boîte noire ») ;
2. Mesure objective des délais de réaction (temps moyen d'accusé de réception et de clôture des injects MSEL) ;
3. Mesure de la complétude et de la ponctualité des comptes rendus structurés (SITREP) ;
4. Mesure du taux d'exécution et du respect des échéances des tâches et décisions ;
5. Indicateurs de participation et de flux de coordination inter-organisations ;
6. **Évaluation qualitative structurée** par l'instructeur/évaluateur (grilles critériées + notes prises en M09), **strictement séparée** des métriques automatiques ;
7. Comparaison multi-exercices (évolution d'une promotion ou comparaison entre sessions d'un même scénario) ;
8. Génération d'un **rapport de synthèse PDF** structuré et imprimable ;
9. Export des données autorisées en **CSV et JSON** (avec option d'anonymisation des noms de participants pour la recherche académique) ;
10. **Mode relecture chronologique (Replay / AAR)** : frise temporelle interactive synchronisant l'état cartographique (à partir des snapshots + journal événementiel), les injects, les messages clés et les décisions à vitesse réglable.

#### Module M12 — Administration, audit et exploitation
Couvrir au minimum :
1. Interface de configuration des paramètres généraux de l'instance (quotas, politiques de session, paramètres d'export, bandeau de marquage configurable selon le mode de l'instance : « EXERCICE — DONNÉES FICTIVES » ou niveau de classification paramétré) ;
2. Tableau d'état de santé des services (API, PostgreSQL/PostGIS, moteur de simulation, serveur de tuiles local, Redis le cas échéant) alimenté par `/health/live` et `/health/ready` ;
3. Centralisation et consultation filtrée des journaux applicatifs structurés (JSON) ;
4. Consultation et export protégé du journal d'audit de sécurité et des actions administratives ;
5. Configuration et supervision des sauvegardes automatisées (base PostgreSQL + fichiers/couches) ;
6. Procédure outillée et périodique de **test de restauration** sur environnement isolé ;
7. Suivi des versions applicatives, schémas de migration **EF Core** (`__EFMigrationsHistory`) et composants déployés ;
8. Surveillance basique des ressources serveur (CPU, RAM, disque, connexions DB/WS actives) ;
9. Documentation intégrée des procédures d'exploitation (démarrage, arrêt, maintenance, purge/rétention) ;
10. Outil CLI/script d'initialisation (`seed`) pour charger ou réinitialiser le jeu de données fictif de démonstration.

---

### Partie D — Exigences non fonctionnelles (alignées ISO/IEC 25010)

Définir des exigences **mesurables et vérifiables** (`REQ-NF-<DOM>-yyy`) couvrant obligatoirement les 15 axes suivants :

1. **Performance et temps de réponse** (API REST P95, diffusion WebSocket P95, chargement initial carte 2D/3D, génération PDF) ;
2. **Capacité et concurrence** (5 à 50 utilisateurs simultanés, nombre d'exercices actifs, nombre d'entités cartographiques simultanées) ;
3. **Disponibilité et tolérance aux pannes** (adaptée à un laboratoire académique ; objectif de reprise après crash sans perte d'état validé) ;
4. **Ergonomie et accessibilité** (lisibilité en salle d'exercice, contrastes, navigation clavier, objectif WCAG 2.1 niveau AA sur les écrans principaux hors canvas cartographique) ;
5. **Compatibilité navigateurs et postes** (Chrome/Edge/Firefox récents, écrans 1366×768 et 1920×1080, postes avec et sans GPU dédié) ;
6. **Maintenabilité et qualité de code** (couverture de tests cible, typage strict C# nullable enabled / TypeScript strict, analyse statique Roslyn/ESLint, modularité) ;
7. **Évolutivité et extensibilité** (interfaces de plugins simulation/symbologie, ajout de couches, montée en charge) ;
8. **Portabilité** (déploiement reproductible par Docker Compose sur Ubuntu Server LTS) ;
9. **Sécurité applicative et réseau** (référentiel OWASP ASVS niveau 1/2 cible indicatif) ;
10. **Journalisation et auditabilité** (logs structurés JSON, corrélation par `request_id`, intégrité du journal d'audit) ;
11. **Sauvegarde, restauration et continuité** (RPO et RTO cibles réalistes pour un laboratoire) ;
12. **Confidentialité et protection des données personnelles** (comptes utilisateurs académiques, minimisation, anonymisation des exports recherche) ;
13. **Fonctionnement LAN et mode déconnecté (hors ligne)** (zéro appel externe bloquant au démarrage ou pendant un exercice) ;
14. **Observabilité et diagnostic** (endpoints de santé, métriques clés de simulation comme le *tick drift*) ;
15. **Conformité des licences** (inventaire SBOM / licences open-source et données cartographiques).

Pour chaque exigence, fournir un tableau contenant : `ID`, `Catégorie`, `Énoncé vérifiable`, `Priorité (MoSCoW)`, `Seuil cible` (ou `[HYP-xx à valider par benchmark]`), `Méthode de vérification` et `Test associé`.

---

### Partie E — Architecture technique détaillée

Fournir de manière rigoureuse :

1. **Vue d'ensemble et choix du style architectural** : justifier explicitement une architecture **monolithique modulaire** (avec découplage clair du moteur de simulation) face aux microservices pour le gabarit du prototype ;
2. **Diagrammes C4 en Mermaid** :
   - Niveau 1 : Diagramme de contexte système ;
   - Niveau 2 : Diagramme de conteneurs (Frontend SPA React/TS, Nginx, Backend ASP.NET Core .NET 8, Module/Service Simulation `BackgroundService`, PostgreSQL/PostGIS, Serveur de tuiles local, Redis backplane optionnel) ;
   - Niveau 3 : Diagramme de composants du backend (Contrôleurs/Minimal APIs, Services applicatifs, Politiques RBAC/ABAC, Moteur de simulation & Plugins, Hubs SignalR, EF Core/Npgsql Repositories) ;
3. **Architecture physique et diagramme de déploiement** (Mermaid) en environnement LAN ;
4. **Diagrammes de séquence Mermaid** pour au moins 5 parcours critiques :
   - Authentification HTTP + établissement sécurisé d'une connexion **SignalR / WebSocket** (ticket court-terme) ;
   - Validation et lancement d'un exercice + démarrage de la boucle de simulation ;
   - Déclenchement d'un inject MSEL → diffusion SignalR → accusé de réception → création d'une décision/tâche ;
   - Déconnexion réseau d'un participant → reconnexion → resynchronisation différentielle sans perte ;
   - Relecture chronologique (AAR) à partir d'un snapshot + événements ;
5. **Flux de données et cartographie des responsabilités** de chaque composant ;
6. **Stratégie de synchronisation temps réel et gestion de la concurrence** (ordre total par exercice via `event_seq`, idempotence, verrouillage optimiste EF Core `xmin`/`RowVersion`) ;
7. **Stratégie d'exécution et de persistance du moteur de simulation** (`BackgroundService` + `PeriodicTimer` + `IServiceScopeFactory`, mono-instance vs multi-instances avec backplane Redis, fréquence de snapshots, reprise après redémarrage) ;
8. **Stratégie SIG hors ligne et synchronisation 2D ↔ 3D** (gestion des tuiles, projection, état partagé côté frontend) ;
9. **Gestion transversale des erreurs, résilience et reprise** ;
10. **Stratégie de configuration par environnement** (`appsettings.json`, variables d'environnement, validation `IOptions<T>` au démarrage `ValidateOnStart()`, séparation dev/test/labo) ;
11. **Justification approfondie de la stack de référence** (incluant limites et licences exactes, notamment vérification des bibliothèques NuGet) ;
12. **Matrice comparative d'alternatives techniques** (ex. ASP.NET Core .NET 8 vs Python/FastAPI ; moteur C# natif vs sidecar Mesa/SimPy ; React+TS vs Blazor/Vue ; PostGIS+NetTopologySuite+MBTiles vs GeoServer ; SignalR mono-instance vs backplane Redis).

---

### Partie F — Conception de la base de données

Proposer un modèle relationnel et spatial PostgreSQL/PostGIS complet incluant au minimum les tables suivantes (justifier toute table supplémentaire et éviter tout doublon) :

- **Identité & RBAC :** `users`, `roles`, `permissions`, `role_permissions`, `user_roles`, `user_sessions` (ou `refresh_tokens`) ;
- **Organisations & exercices :** `organizations`, `organization_members`, `scenarios`, `scenario_versions`, `exercises`, `participants`, `exercise_roles` ;
- **SIG & simulation :** `map_layers`, `entities`, `resources`, `simulation_snapshots`, `simulation_logs` ;
- **MSEL & communication :** `event_templates`, `events`, `event_recipients`, `channels`, `messages`, `reports`, `attachments` *(marquer clairement si optionnel)* ;
- **Coordination & évaluation :** `tasks`, `task_dependencies`, `task_comments`, `decisions`, `evaluations`, `evaluation_metrics`, `audit_logs`.

Pour **chaque table**, fournir de façon structurée :

1. Description fonctionnelle et cardinalités ;
2. Colonnes et types SQL exacts (préciser les types PostGIS, ex. `GEOMETRY(Geometry, 4326)`, `TIMESTAMPTZ`, `UUID`, `JSONB`) ;
3. Clé primaire ;
4. Clés étrangères et politiques `ON DELETE` / `ON UPDATE` ;
5. Contraintes `NOT NULL`, `UNIQUE`, `CHECK` ;
6. Index (B-Tree, composites, GIN sur `JSONB`, GiST sur colonnes spatiales) ;
7. Règles d'archivage / suppression (suppression logique vs physique) ;
8. Marquage de niveau de classification (`classification_level` le cas échéant) et données personnelles ou sensibles éventuelles ;
9. Exemple synthétique d'enregistrement fictif.

Fournir ensuite :

- **Diagramme ERD complet en Mermaid** (`erDiagram`, lisible et découpé par sous-domaines si nécessaire pour la clarté) ;
- **Script DDL SQL PostgreSQL/PostGIS complet et exécutable** (extensions `uuid-ossp`/`pgcrypto`, `postgis`, types ENUM ou tables de référence, tables, contraintes, index) ;
- **Stratégie de migrations** (**EF Core Migrations**, convention de nommage, génération de scripts SQL idempotents pour déploiement, tests de montée/descente) ;
- **Stratégie d'indexation et d'optimisation PostGIS** (SRID, `ST_IsValid`, index GiST, requêtes par bounding box) ;
- **Stratégie de sauvegarde, restauration et politique de rétention/purge des journaux**.

---

### Partie G — Contrats d'API REST et protocole temps réel SignalR / WebSocket

#### G.1 Conventions transversales de l'API REST (`/api/v1`)
Spécifier avant la liste des endpoints : versionnement URL (`/api/v1`), authentification, format uniforme de pagination (`limit`/`offset` ou curseur), filtrage/tri, en-têtes d'idempotence (`Idempotency-Key`), format standard d'erreurs (**RFC 7807 `ProblemDetails` — `application/problem+json`**), rate limiting (`AddRateLimiter` ASP.NET Core) et documentation OpenAPI 3.1 auto-générée (Swashbuckle / NSwag).

#### G.2 Catalogue des endpoints REST
Couvrir l'ensemble des domaines : authentification, utilisateurs, organisations, scénarios & versions, exercices, participants, couches SIG & entités/ressources, événements MSEL & templates, canaux & messages, comptes rendus (SITREP), tâches & décisions, pilotage & état de simulation, évaluations/RETEX, exports/rapports, administration/santé.

Pour **chaque endpoint**, fournir :
- Identifiant (`EP-xxx`), méthode HTTP, URL, rôles autorisés ;
- Description, paramètres (path/query), corps de requête JSON (schéma ou exemple concret) ;
- Réponse JSON type, codes HTTP attendus (`200`, `201`, `204`, `400`, `401`, `403`, `404`, `409`, `422`, `429`) ;
- Règles de validation métier, cas d'erreur et tests API associés (`TEST-API-xxx`).

#### G.3 Protocole temps réel SignalR / WebSocket (`/hubs/v1/exercises`)
Spécifier précisément :
1. **Poignée de main sécurisée** : échange d'un ticket éphémère à usage unique via API REST (ou transmission sécurisée `accessTokenFactory` SignalR sans exposition de JWT durable dans les logs d'URL) et abonnement contrôlé aux groupes SignalR (`exercise:{id}`, `org:{id}`, `excon:{id}`) ;
2. **Enveloppe JSON normalisée** : `protocol_version`, `event_id` (UUID), `event_seq` (entier monotone par exercice), `exercise_id`, `event_type`, `server_ts` (ISO 8601 UTC), `sim_time` (ISO 8601), `actor_id`, `payload` ;
3. **Catalogue complet des événements** Hub serveur → client et méthodes client → Hub (`WS-xxx`) ;
4. **Keep-alive / Heartbeat SignalR**, détection des coupures et **reconnexion automatique (`withAutomaticReconnect`) à délai exponentiel avec jitter** ;
5. **Garantie d'ordre et stratégie de resynchronisation différentielle** (`GET /api/v1/exercises/{id}/sync?after_seq=N` ou bascule sur snapshot complet si retard excessif).

---

### Partie H — Interfaces, ergonomie et accessibilité

Décrire les **15 écrans clés (`SCR-01` à `SCR-15`)** :

1. `SCR-01` — Connexion et sélection d'exercice ;
2. `SCR-02` — Tableau de bord général (accueil par profil) ;
3. `SCR-03` — Catalogue et liste des scénarios ;
4. `SCR-04` — Éditeur de scénario (métadonnées, organisations, couches, ressources, MSEL) ;
5. `SCR-05` — Préparation et contrôle pré-lancement d'un exercice ;
6. `SCR-06` — Salle d'exercice unifiée (espace principal de travail) ;
7. `SCR-07` — Vue cartographique 2D (COP 2D) ;
8. `SCR-08` — Vue géographique 3D (COP 3D) ;
9. `SCR-09` — Panneau de gestion des événements et injects MSEL ;
10. `SCR-10` — Messagerie multi-canaux et comptes rendus structurés (SITREP) ;
11. `SCR-11` — Gestion des tâches, décisions et validations ;
12. `SCR-12` — Tableau de bord et pupitre de contrôle instructeur (EXCON) ;
13. `SCR-13` — Espace d'évaluation et relecture chronologique (AAR / Replay) ;
14. `SCR-14` — Génération et téléchargement des rapports et exports ;
15. `SCR-15` — Console d'administration, santé système et journaux d'audit.

Pour **chaque écran**, préciser :
- Objectif et utilisateurs autorisés ;
- Composants d'interface principaux et mise en page (**wireframe textuel structuré en ASCII/Markdown**, sans inventer de maquettes graphiques superflues) ;
- Actions disponibles et raccourcis utiles ;
- Règles de validation côté client et messages d'erreur explicites ;
- Gestion des 4 états : **nominal, vide, chargement, erreur / hors ligne** ;
- Comportement d'affichage sur **1920×1080 (Full HD)** et **1366×768** ;
- Exigences d'accessibilité et de lisibilité (contrastes, navigation clavier, indicateurs non fondés uniquement sur la couleur).

---

### Partie I — Plan de réalisation étape par étape (WBS et calendrier)

Construire un plan de réalisation exhaustif couvrant les **14 phases (P0 à P13)** :

- **Phase P0 — Cadrage et préparation** (lancement, validation périmètre/décisions `DEC-xx`, parties prenantes, inventaire matériel/SIG, registre des risques initial, critères de recette) ;
- **Phase P1 — Socle technique et environnement de développement** (dépôt Git, conventions/analyseurs Roslyn & ESLint, solution **.NET 8 LTS** / frontend React-TS, Docker Compose, Ubuntu/PostGIS/Nginx, gestion des secrets, pipeline CI local automatisé) ;
- **Phase P2 — Modèle de données et persistance** (entités **EF Core 8 + Npgsql + NetTopologySuite**, migrations EF Core, contraintes/index PostGIS, script de *seeding* fictif, tests de persistance Testcontainers) ;
- **Phase P3 — Authentification, utilisateurs, ORBAT et RBAC (M01–M02)** (comptes, Argon2id, JWT/sessions, RBAC serveur, organisations/ORBAT, isolation exercices, tests positifs/négatifs) ;
- **Phase P4 — Scénarios et cycle de vie des exercices (M03)** (CRUD scénarios, versionnement immuable, validation pré-lancement, instanciation exercice, participants, machine à états) ;
- **Phase P5 — Cartographie 2D et SIG hors ligne (M04)** (Leaflet, serveur de tuiles local MBTiles/PMTiles, import/validation GeoJSON, légende, filtres, tests de coordonnées/PostGIS) ;
- **Phase P6 — Visualisation 3D et synchronisation 2D↔3D (M05)** (CesiumJS autonome LAN, entités 3D, synchronisation caméra/filtres/sélections, fallback WebGL, tests de performance) ;
- **Phase P7 — Moteur de simulation constructive modulaire (M06)** (horloge simulée, états/entités/ressources, ordonnanceur, interface plugins V2+, snapshots, reprise crash, tests de déterminisme) ;
- **Phase P8 — Temps réel et collaboration SignalR / WebSocket (M08 socle)** (Hub SignalR sécurisé par ticket, groupes d'exercice/organisation, diffusion séquencée, reconnexion/resynchronisation, tests multi-utilisateurs) ;
- **Phase P9 — Communication, SITREP, ordres, tâches et décisions (M08–M10)** (messagerie, comptes rendus typés, ordres/tâches/dépendances, COA et workflows de validation hiérarchique, historique) ;
- **Phase P10 — Contrôle instructeur et MSEL (M07–M09)** (catalogue d'injects, MSEL programmé/manuel, pilotage horloge/états, supervision participants, double confirmation, traçabilité) ;
- **Phase P11 — Évaluation, replay et rapports (M11)** (indicateurs objectifs + grille qualitative, relecture chronologique, comparatif inter-exercices, exports PDF/CSV/JSON) ;
- **Phase P12 — Sécurité, durcissement, tests complets et recette (M12 + QA)** (audit RBAC/OWASP, tests API/E2E/charge/SIG/sauvegarde-restauration, correction des anomalies, procès-verbal de recette) ;
- **Phase P13 — Déploiement laboratoire, documentation et transfert** (installation serveur Ubuntu LAN, migrations, bootstrap admin, sauvegardes/supervision, guides utilisateur/admin, transfert de compétences).

**Exigences de planification :**

- Fournir pour chaque phase un **tableau WBS conforme au Modèle 3 (Section 5)** reliant explicitement les tâches aux identifiants `Mxx-Tyy` de la Partie C ;
- Proposer un **calendrier de référence de 12 à 16 semaines** (hypothèse équipe 3–5 personnes) avec un **diagramme de dépendances ou Gantt en Mermaid** ;
- Identifier explicitement le **chemin critique**, les **jalons de validation (Go/No-Go)** et les **chantiers parallélisables** ;
- Proposer un **tableau d'ajustement de la durée** selon 3 tailles d'équipe (2 personnes / 4 personnes / 6 personnes).

---

### Partie J — Stratégie de tests, qualité et recette

Définir de manière opérationnelle :

1. **Pyramide de tests et outillage** (**xUnit**, `WebApplicationFactory`, **Testcontainers PostGIS**, Vitest, Playwright, k6/Locust, analyseurs Roslyn / ESLint) ;
2. **Plans détaillés pour les 13 types de tests** :
   - Tests unitaires backend ;
   - Tests composants/unitaires frontend ;
   - Tests de contrats API REST ;
   - Tests d'intégration (API + DB + Simulation) ;
   - Tests WebSocket et reconnexion/resynchronisation ;
   - Tests multi-utilisateurs concurrents ;
   - Tests de déterminisme et reprise après incident du moteur de simulation ;
   - Tests SIG (coordonnées, SRID, géométries invalides, mode hors ligne LAN) ;
   - Tests 2D/3D (synchronisation, dégradation GPU/fallback WebGL) ;
   - Tests de performance et de charge (paliers 10 / 25 / 50 utilisateurs simultanés) ;
   - Tests de sécurité (RBAC négatif, injections, XSS, brute-force, cloisonnement exercices) ;
   - Tests de sauvegarde et restauration complète ;
   - Tests d'acceptation utilisateur (UAT / recette métier).
3. **Matrice de traçabilité consolidée** : `ID Exigence (REQ)` → `Module/Tâche (Mxx-Tyy)` → `ID Test (TEST-xxx)` → `Critère de recette` ;
4. **Au moins 5 scénarios de recette bout en bout (UAT)** avec prérequis, jeu de données fictif, étapes numérotées et résultats attendus vérifiables ;
5. **Classification des anomalies** (`Bloquante`, `Majeure`, `Mineure`, `Cosmétique`) et **règles chiffrées d'acceptation de la recette** (ex. 0 bloquante, ≤ X majeures avec contournement documenté).

---

### Partie K — Déploiement, exploitation et mode hors ligne (LAN)

Fournir un guide technique précis couvrant :

1. **Prérequis matériels serveur et postes clients** (minimal vs recommandé, impact WebGL/CesiumJS) ;
2. **Prérequis réseau LAN** (ports, DNS interne ou `/etc/hosts`, TLS auto-signé ou PKI interne, pare-feu UFW) ;
3. **Préparation Ubuntu Server LTS** (durcissement de base, NTP/chrony pour synchronisation horaire) ;
4. **Installation Docker Engine & Docker Compose** (incluant méthode d'installation **sans Internet** par transfert d'archives/images `.tar`) ;
5. **Architecture des services Docker Compose** (répartition des conteneurs, réseaux isolés frontend/backend/db, volumes persistants, `healthcheck`, limites mémoire/CPU, utilisateurs non-root ; éviter Kubernetes en MVP) ;
6. **Configuration PostgreSQL/PostGIS** (paramétrage mémoire, encodage UTF-8, sécurité des rôles DB) ;
7. **Configuration Nginx + HTTPS + WebSocket** (en-têtes `Upgrade`/`Connection`, timeouts adaptés, en-têtes de sécurité HTTP, diffusion des tuiles locales) ;
8. **Déploiement des assets SIG hors ligne** (tuiles 2D MBTiles/PMTiles, imagerie/terrain/modèles 3D CesiumJS locaux) ;
9. **Stratégie et scripts de sauvegarde automatisée** (`pg_dump` compressé + archives médias, rotation, stockage déporté) ;
10. **Runbook de démarrage et vérification post-démarrage** ;
11. **Runbook d'arrêt propre** (gestion d'un exercice éventuellement en cours) ;
12. **Runbook de mise à jour applicative et rollback** (sauvegarde préalable + migration EF Core idempotente) ;
13. **Runbook de restauration complète (PRA laboratoire)** ;
14. **Supervision, journaux et guide de dépannage niveau 1** (arbre de diagnostic pour 8 incidents courants).

---

### Partie L — Sécurité, protection des données et conformité

Spécifier sans allégation non auditée :

1. **Modèle de menace simplifié (approche STRIDE)** adapté au contexte LAN académique ;
2. **Contrôle d'accès et cloisonnement** (RBAC système + exercice, prévention IDOR/BOLA, isolation stricte entre exercices) ;
3. **Gestion des secrets et identifiants** (zéro secret dans Git, fichiers d'environnement restreints, rotation) ;
4. **Authentification robuste** (Argon2id, politiques de session, anti-brute-force, sécurité des tickets WebSocket) ;
5. **Sécurité API & validation des entrées** (FluentValidation strict, requêtes paramétrées EF Core, protection SQLi/XSS/CSRF/SSRF, tailles maximales de payload et GeoJSON, sécurité uploads si activés) ;
6. **Politique CORS et en-têtes HTTP de sécurité** (CSP adaptée à Leaflet/CesiumJS, `HSTS`, `X-Content-Type-Options`, `X-Frame-Options`) ;
7. **Journalisation de sécurité et non-répudiation** (événements tracés, protection contre l'altération accidentelle) ;
8. **Gestion des vulnérabilités et mises à jour** (scan de dépendances `dotnet list package --vulnerable` / `npm audit`, procédure de correctifs en environnement hors ligne avec cache NuGet/npm local) ;
9. **Gouvernance des données, marquage de classification et protection des données personnelles** (bandeau visible reflétant le statut de l'instance — jeu de données fictif/public en développement ou niveau de classification paramétré en environnement institutionnel —, minimisation des données comptes utilisateurs, anonymisation des exports recherche) ;
10. **Revue des licences logicielles et cartographiques** (vérification obligatoire avant livraison : compatibilité MIT/Apache-2.0/BSD/PostgreSQL/ODbL/GPL) ;
11. **Architecture de durcissement et prérequis d'homologation formelle pour données sensibles, classifiées ou issues d'opérations réelles (V2+)** : spécifier les mesures obligatoires préalables à tout traitement de données sensibles ou classifiées (isolation réseau *air-gap*, chiffrement au repos et en transit, gestion de clés dédiée, contrôle d'accès multi-niveaux RBAC/ABAC par habilitation, cloisonnement physique des environnements, journaux infalsifiables), en rappelant explicitement qu'**aucune conformité ni homologation ne peut être revendiquée sans audit formel indépendant**.

---

### Partie M — Ressources, dimensionnement et estimation budgétaire

Présenter de manière transparente et réaliste :

1. **Équipe minimale et équipe recommandée** (rôles, ETP, cumul de casquettes) ;
2. **Matrice des compétences requises** (indispensables vs souhaitables) ;
3. **Estimation de charge en jours-hommes (JH) par rôle et par phase** ;
4. **Dimensionnement matériel serveur** (minimal vs recommandé pour 5–50 utilisateurs) ;
5. **Dimensionnement des postes clients** (standard 2D vs recommandé 3D CesiumJS) ;
6. **Inventaire logiciel** (licences open-source gratuites vs composants/services optionnels payants) ;
7. **Ventilation budgétaire stricte en 5 postes distincts** :
   - Coût de licences logicielles et données cartographiques ;
   - Coût d'acquisition matérielle ;
   - Coût d'exploitation / hébergement éventuel ;
   - Coût humain (valorisé en JH + fourchettes indicatives) ;
   - Coûts optionnels (formation, matériel GPU dédié, support externe).
8. **Hypothèses de chiffrage** : donner des fourchettes indicatives en **USD** en précisant explicitement que tous les montants doivent être confirmés par devis locaux (ne jamais inventer de devis fournisseurs).

---

### Partie N — Registre des risques et mesures de maîtrise

Produire un registre structuré (`RISK-01` à `RISK-14` minimum) sous forme de tableau contenant les colonnes : `ID`, `Catégorie`, `Description du risque`, `Probabilité (1-5)`, `Impact (1-5)`, `Criticité (P×I)`, `Indicateur d'alerte précoce`, `Mesure préventive`, `Plan de contingence` et `Responsable`.

Couvrir impérativement au minimum les risques suivants :
1. Performance 3D CesiumJS insuffisante sur postes sans GPU dédié ;
2. Dépendance involontaire à Internet (tuiles cartographiques, Cesium ion, CDN JS/CSS) en mode LAN ;
3. Désynchronisation temps réel SignalR/WebSocket ou perte d'ordre des événements sous charge ;
4. Contention mémoire/threads ou erreurs de cycle de vie `DbContext` entre le moteur de simulation (`BackgroundService`) et le pipeline HTTP ASP.NET Core ;
5. Complexité d'intégration et de synchronisation bidirectionnelle Leaflet ↔ CesiumJS ;
6. Qualité, validité géométrique ou licences incompatibles des données SIG importées ;
7. Dérive calendaire / sur-spécification (scope creep) par rapport aux 12–16 semaines ;
8. Failles de cloisonnement multi-exercices ou d'autorisation RBAC ;
9. Sauvegardes non testées ou restauration défaillante ;
10. Indisponibilité d'une compétence clé (SIG/3D ou simulation) au sein d'une petite équipe.

---

### Partie O — Livrables, gouvernance et critères de clôture

1. **Catalogue complet des livrables attendus** (tableau : ID livrable, intitulé, format, phase de remise, responsable, critères d'acceptation) couvrant au minimum :
   - Cahier des charges validé ;
   - Dossier d'architecture technique (DAT) et diagrammes sources ;
   - Code source complet (backend, frontend, moteur de simulation) versionné ;
   - Scripts SQL, migrations EF Core et script de *seeding* fictif ;
   - Fichiers Docker, Docker Compose, Nginx et modèles `.env.example` ;
   - Pack SIG hors ligne de démonstration (couches GeoJSON + tuiles locales) ;
   - Suite de tests automatisés et rapports d'exécution ;
   - Guide d'installation et d'exploitation (incluant mode hors ligne) ;
   - Guide utilisateur (Instructeur / Participant / Observateur) ;
   - Guide administrateur ;
   - Rapport de tests de performance et de sécurité (revue RBAC/OWASP/licences) ;
   - Procès-verbal de recette (VSR) ;
   - Rapport final de clôture et bilan des évolutions V2+.
2. **Définition de « Terminé » (Definition of Done — DoD)** au niveau tâche, sprint et version ;
3. **Conditions formelles de réception et de clôture du prototype**.

---

### Partie P — Annexes de référence (sans redondance inutile)

Fournir des annexes directement exploitables (en évitant de recopier les tableaux canoniques déjà complets dans les Parties B, F, G et N) :

1. **Annexe P1 — Glossaire technique et métier consolidé** ;
2. **Annexe P2 — Catalogue type d'événements/injects MSEL fictifs** (au moins 10 exemples prêts à charger) ;
3. **Annexe P3 — Jeux d'exemples JSON complets** (scénario complet, inject MSEL, compte rendu SITREP, événement WebSocket, snapshot de simulation, erreur RFC 7807) ;
4. **Annexe P4 — Index récapitulatif des licences et documentations officielles à vérifier avant démarrage** ;
5. **Annexe P5 — Modèles de procès-verbal de recette et de fiche d'anomalie**.

---

## 5. Modèles de tableaux et niveau de détail exigé

Respecte ces trois gabarits normalisés (tableaux Markdown GFM stricts) afin de garantir l'homogénéité entre les modules (Partie C) et le plan de réalisation (Partie I).

### Modèle 1 — Tableau d'exigences (Parties C et D)

| ID | Priorité | Exigence (énoncé vérifiable) | Critère d'acceptation mesurable | Test associé |
| --- | --- | --- | --- | --- |
| `REQ-F-M01-001` | `MUST` | Le système doit hacher chaque mot de passe utilisateur avec Argon2id (paramètres conformes OWASP) avant persistance. | Aucun mot de passe en clair ni hachage faible (MD5/SHA-1) n'existe en base ou dans les logs. | `TEST-SEC-001` |

### Modèle 2 — Tableau de tâches par module (Partie C — exemple de niveau de détail attendu)

| ID | Tâche | Sous-tâches détaillées | Responsable / Compétence | Prérequis | Entrées | Livrable | Critère d'acceptation | Test associé |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `M01-T01` | Définir les rôles et permissions | 1. Lister les rôles système et d'exercice ; 2. Définir la matrice `Ressource × Action` ; 3. Valider les règles de cloisonnement avec le commanditaire. | Architecte / PO | Besoins Partie B validés | Cas d'utilisation `UC-01`..`UC-15` | Matrice RBAC validée | 100 % des endpoints et actions métier sont mappés à au moins un rôle autorisé. | Revue formelle (`TEST-UAT-001`) |
| `M01-T02` | Implémenter le modèle utilisateur et les migrations | 1. Définir les entités EF Core (`users`, `roles`, `permissions`, `role_permissions`, `user_roles`, `user_sessions`) et leurs `IEntityTypeConfiguration` ; 2. Ajouter contraintes `UNIQUE`/`CHECK` et index ; 3. Générer et tester la migration EF Core. | Backend | `M01-T01`, `P02-T01` | Dictionnaire de données Partie F | Entités EF Core + migration | Migration appliquée et réversible sans erreur ; contraintes d'unicité vérifiées. | `TEST-U-001`, `TEST-INT-001` |
| `M01-T03` | Développer l'authentification sécurisée | 1. Implémenter la validation FluentValidation ; 2. Vérifier le mot de passe via Argon2id ; 3. Émettre JWT accès + refresh token rotatif `HttpOnly` ; 4. Ajouter rate limiting ASP.NET Core anti-brute-force ; 5. Journaliser les tentatives dans `audit_logs`. | Backend | `M01-T02` | Politique de sécurité Partie L | Endpoints `EP-AUTH-01`..`04` + tests | Connexion valide → `200` + tokens ; identifiants invalides → `401` ; dépassement seuil → `429` ; trace dans `audit_logs`. | `TEST-API-001`, `TEST-SEC-002` |
| `M01-T04` | Appliquer le contrôle RBAC/ABAC serveur | 1. Créer les politiques d'autorisation ASP.NET Core (`IAuthorizationHandler`) pour rôle système, rôle d'exercice et habilitation ; 2. Protéger chaque contrôleur et Hub SignalR ; 3. Vérifier l'isolation inter-exercices. | Backend | `M01-T01` à `M01-T03` | Matrice RBAC | Handlers & Policies RBAC | Tout accès non autorisé ou hors exercice retourne `403` et est journalisé. | `TEST-SEC-003` |

> *Ne te limite pas à cet exemple : produis des tableaux de ce niveau de précision pour **tous les modules M01 à M12**.*

### Modèle 3 — Tableau WBS de planification par phase (Partie I)

| Phase | Code tâche | Lien Module | Intitulé & sous-tâches clés | Responsable | Prérequis / Dépendances | Charge (JH) | Priorité | Livrable | Critère d'acceptation | Méthode de test |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `P03` | `P03-T01` | `M01-T03` | Implémenter l'authentification sécurisée (Argon2id, JWT + refresh cookie, rate limiting, audit) | Backend | `P02-T02`, `M01-T02` | `2,5` | `MUST` | Endpoints `EP-AUTH-01`..`04` | Connexion/refus/throttling et journalisation vérifiés | `TEST-API-001`, `TEST-SEC-002` |

---

## 6. Règles impératives de rédaction et de qualité

Le cahier des charges généré doit respecter impérativement ces 20 règles :

1. Utiliser un **français administratif et technique professionnel**, clair, précis et exempt de franglais non justifié.
2. Maintenir une **numérotation hiérarchique stricte** et cohérente de la Partie A à la Partie P.
3. Structurer systématiquement les exigences, tâches, rôles, tables SQL, endpoints, coûts, risques et tests sous forme de **tableaux Markdown GFM propres**.
4. Appliquer sans exception les **conventions d'identifiants** de la Section 3.2 (`REQ-F-Mxx-yyy`, `REQ-NF-xxx`, `Mxx-Tyy`, `EP-xxx`, `WS-xxx`, `SCR-xx`, `TEST-xxx`, `RISK-xx`, `HYP-xx`, `DEC-xx`).
5. Qualifier chaque exigence selon **MoSCoW** (`MUST`, `SHOULD`, `COULD`, `WON'T`).
6. Garantir l'**absence totale de contradictions** entre le périmètre MVP, les exclusions, les modules, la base de données, l'API et le planning.
7. Appliquer le **principe de source unique de vérité** (référencer par ID au lieu de dupliquer des tableaux entiers).
8. Définir chaque terme technique ou acronyme lors de sa première occurrence.
9. **Ne jamais inventer** de normes, numéros de versions, licences, capacités logicielles ou devis fournisseurs.
10. Signaler explicitement toute hypothèse (`[HYP-xx]`), incertitude ou point nécessitant une validation commanditaire (`[DEC-xx]`) ou un benchmark technique.
11. Formuler exclusivement des **critères d'acceptation mesurables et observables**.
12. Ne considérer aucune fonctionnalité comme terminée sans **test vérifiable et livrable associé** (DoD).
13. Expliciter systématiquement les **dépendances entre tâches** et le chemin critique.
14. Privilégier une **architecture modulaire monolithique** adaptée à 5–50 utilisateurs ; ne pas imposer Kubernetes ni microservices sans justification chiffrée.
15. Ne pas imposer Redis dans le MVP si une instance ASP.NET Core unique + PostgreSQL couvre le besoin ; justifier précisément le seuil de bascule vers un backplane Redis SignalR.
16. Garantir la **faisabilité réelle en réseau local (LAN) sans Internet** (Cartographie 2D/3D, dépendances Docker/NuGet/npm, polices/icônes).
17. Prévoir un **MVP démontrable et autonome** avant toute extension avancée.
18. Maintenir une **cohérence stricte entre le socle v1.0 et la trajectoire V2+** : le prototype v1.0 est un simulateur d'entraînement autonome, déconnecté de tout système d'armes réel et validé sur données fictives ou publiques, tout en intégrant dès la conception l'architecture modulaire (plugins de simulation tactique et d'arbitrage constructif en V2+) ainsi que le marquage de classification et les exigences de sécurité/homologation préparant un éventuel déploiement institutionnel sur données sensibles ou classifiées.
19. Produire des **diagrammes Mermaid syntaxiquement valides** (guillemets autour des libellés contenant parenthèses ou caractères spéciaux, aucun HTML embarqué).
20. Interdire strictement toute troncature volontaire (`...`, `même principe pour les autres modules`, `etc.`).

---

## 7. Format de sortie, protocole de génération par lots et livrables de synthèse finaux

### 7.1 Format Markdown cible

Produis un document **Markdown GFM complet**, directement prêt à être converti en PDF ou DOCX (via Pandoc). Utilise :

- Des titres hiérarchisés propres (`#`, `##`, `###`, `####`) ;
- Des tableaux GFM bien alignés ;
- Des diagrammes Mermaid à forte valeur ajoutée (architecture C4, déploiement, séquences, états, ERD, calendrier) ;
- Des blocs de code typés (`sql`, `json`, `yaml`, `nginx`, `bash`) uniquement pour les exemples techniques concrets (DDL SQL, payloads API/WS, extraits Docker Compose / Nginx, commandes d'exploitation).

### 7.2 Synthèses actionnables obligatoires en clôture du document

À la fin de la Partie P (ou dans une section finale dédiée), ajouter impérativement ces **5 livrables de pilotage** :

1. **Top 20 des premières tâches à exécuter dans l'ordre exact** (amorçage du projet jour 1 → semaine 3, avec ID, responsable et livrable) ;
2. **Tableau consolidé des décisions à valider par le commanditaire (`DEC-01`..`DEC-xx`)** (sujet, options, recommandation, impact si non tranché, date limite souhaitée) ;
3. **Liste des vérifications techniques, juridiques (licences) et tarifaires** à réaliser avant le lancement du développement ;
4. **Découpage détaillé du MVP en sprints de 2 semaines** (objectif de sprint, incrément démontrable en revue de sprint, tâches incluses) ;
5. **Checklist opérationnelle de lancement du projet (Go / No-Go Kickoff)**.

### 7.3 Protocole de génération incrémentale en 7 lots (anti-troncature)

Compte tenu du niveau d'exhaustivité exigé, **si le mode de génération est réglé sur `Incrémental en 7 lots`** (valeur par défaut) ou si la réponse complète dépasse la capacité d'un seul tour, produis le document dans l'ordre exact suivant **sans jamais réduire le niveau de détail** :

| Lot | Contenu exact à produire |
| --- | --- |
| **Lot 1** | Page de garde, Historique, Table des matières générale, **Partie A** (Cadre général) et **Partie B** (Périmètre, UC, Parcours, Matrice RBAC) |
| **Lot 2** | **Partie C (1/2)** — Spécifications détaillées et tableaux de tâches des modules **M01 à M06** |
| **Lot 3** | **Partie C (2/2)** — Spécifications détaillées et tableaux de tâches des modules **M07 à M12** |
| **Lot 4** | **Partie D** (Exigences non fonctionnelles) et **Partie E** (Architecture technique détaillée + diagrammes C4/séquences/déploiement) |
| **Lot 5** | **Partie F** (Conception BDD complète + ERD + DDL SQL) et **Partie G** (API REST complète + protocole SignalR/WebSocket) |
| **Lot 6** | **Partie H** (15 écrans & wireframes textuels), **Partie I** (Plan de réalisation P0–P13 + calendrier) et **Partie J** (Tests, traçabilité et UAT) |
| **Lot 7** | **Parties K, L, M, N, O, P** (Déploiement LAN, Sécurité, Budget, Risques, Livrables, Annexes) + **les 5 synthèses actionnables finales** |

**Règles de continuité entre lots :**

- À la fin de chaque lot (Lots 1 à 6), affiche un bref encadré **`État de continuité`** indiquant : les derniers identifiants attribués (`REQ`, `UC`, `Mxx-Tyy`, `EP`, `WS`, `TEST`, `HYP`, `DEC`, `RISK`), la confirmation qu'aucune section du lot n'a été omise, puis invite l'utilisateur à répondre **`CONTINUER`** pour générer le lot suivant.
- Commence immédiatement par le **Lot 1**.

### 7.4 Auto-contrôle qualité avant clôture de chaque lot

Avant de finaliser chaque lot, vérifie silencieusement que :

- Chaque tableau est complet, sans `...` ni ligne factice ;
- Les identifiants référencés existent bien et sont continus avec les lots précédents ;
- Les tables SQL (Partie F), les endpoints API (Partie G), les modules (Partie C) et les tests (Partie J) sont strictement cohérents entre eux ;
- Aucune contradiction n'existe entre le périmètre du socle v1.0, les modules opérationnels simulés extensibles (V2+) et les prérequis de sécurité/homologation ;
- Chaque diagramme Mermaid respecte une syntaxe valide et lisible.
