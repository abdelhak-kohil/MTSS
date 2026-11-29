# ADR-002 — Moteur de simulation natif C# et contrat de plugins V2+

- **Statut :** Accepté | **Date :** 2026-11-29 | **Tâche :** `MOD-00-T04`

## Contexte
MTSS requiert un moteur de simulation autoritaire côté serveur gérant horloge simulée (`0.5x`–`10x`), événements discrets, déplacements géographiques, ressources, snapshots de reprise et relecture chronologique déterministe, tout en restant extensible en V2+.

## Décision
Implémenter le moteur dans `MTSS.Simulation` en **C# natif (.NET 8)** :
- `SimulationHostedService` (`BackgroundService`) + `SimulationManager` (`ConcurrentDictionary<Guid, ExerciseRuntime>`).
- Horloge monotone (`Stopwatch.GetTimestamp()`), `PeriodicTimer`, `System.Threading.Channels` et `PriorityQueue<SimEvent, EventOrderKey>` déterministe.
- PRNG sérialisable isolé par `random_seed` + contrat de plugin versionné `ISimulationPlugin` (`MTSS.Domain`).

## Alternatives écartées
- **Mesa / SimPy (Python) :** performant en prototypage recherche mais contraint par le GIL et la gestion hybride multi-processus ; pourra être branché en V2+ via un sidecar optionnel si un projet de recherche l'exige explicitement.

## Conséquences
- Exécution compilée rapide, typage fort, déterminisme testable en xUnit et intégration directe avec EF Core et SignalR.
