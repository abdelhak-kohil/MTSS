# ADR-001 — Architecture monolithique modulaire ASP.NET Core (.NET 8 LTS)

- **Statut :** Accepté | **Date :** 2026-11-29 | **Tâche :** `MOD-00-T04`

## Contexte
Le prototype MTSS vise 5 à 50 utilisateurs simultanés (1 à 3 exercices actifs) sur un réseau local (LAN) isolé avec une équipe réduite (3–5 personnes) et un horizon MVP de 16 semaines.

## Décision
Adopter une **architecture monolithique modulaire** en **ASP.NET Core (.NET 8 LTS, C#)** découpée en projets distincts (`MTSS.Domain`, `MTSS.Application`, `MTSS.Infrastructure`, `MTSS.Simulation`, `MTSS.Api`, `MTSS.Cli`), déployée en conteneur applicatif unique derrière Nginx + PostgreSQL/PostGIS. **Ne pas introduire Redis ni Kubernetes en v1.0** ; réserver un backplane Redis SignalR uniquement si la charge dépasse une instance unique (> 200 utilisateurs ou haute disponibilité multi-nœuds).

## Alternatives écartées
- **Microservices / Kubernetes :** surcharge opérationnelle et complexité réseau/transactionnelle disproportionnées pour un laboratoire LAN.
- **Python / FastAPI :** moins adapté au multithreading natif du moteur de simulation et ne disposant pas d'un équivalent intégré aussi complet que SignalR.

## Conséquences
- Transactions ACID simples, latence intra-processus négligeable, déploiement Docker Compose reproductible hors ligne.
- Discipline stricte requise sur les frontières entre projets (`Domain` sans dépendance infra, `IServiceScopeFactory` dans les services d'arrière-plan).
