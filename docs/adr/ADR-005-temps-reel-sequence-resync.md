# ADR-005 — Protocole temps réel SignalR séquencé (`event_seq`) et resynchronisation différentielle

- **Statut :** Accepté | **Date :** 2026-11-29 | **Tâche :** `MOD-00-T04`

## Contexte
Les exercices multi-utilisateurs (5–50 clients) exigent un ordre déterministe des événements, un cloisonnement strict par exercice/organisation et une reprise sans perte après coupure réseau.

## Décision
1. Utiliser **ASP.NET Core SignalR** (`/hubs/v1/exercises`) avec groupes isolés (`exercise:{id}`, `org:{exerciseId}:{orgId}`, `excon:{id}`, `user:{userId}`).
2. Attribuer à chaque événement persisté dans `simulation_logs` un entier monotone `event_seq` unique par exercice (`UNIQUE(exercise_id, event_seq)`).
3. En cas de reconnexion (`@microsoft/signalr` `onreconnected`), interroger `GET /api/v1/exercises/{id}/sync?afterSeq=N` (avec bascule automatique sur `full_snapshot` si l'écart dépasse 500 événements) et dédupliquer par `event_seq` / `client_msg_id`.

## Conséquences
- Convergence garantie de tous les clients vers le même état sans perte ni doublon.
