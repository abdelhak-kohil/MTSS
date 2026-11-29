# ADR-006 — Gouvernance des données, marquage de classification et prérequis d'homologation V2+

- **Statut :** Accepté | **Date :** 2026-11-29 | **Tâche :** `MOD-00-T04`

## Contexte
Le socle v1.0 est développé et validé sur données fictives ou publiques autorisées, mais la plateforme doit intégrer dès la conception le marquage de classification et la trajectoire de durcissement pour un éventuel déploiement institutionnel homologué en V2+.

## Décision
1. Inclure la colonne `classification_level` sur les entités clés (`organizations`, `scenarios`, `scenario_versions`, `exercises`, `map_layers`, `reports`) et `clearance_level` sur `users`.
2. Afficher en permanence un bandeau configurable (`ClassificationBanner` alimenté par `system_settings`, par défaut `EXERCICE — DONNÉES FICTIVES`).
3. Vérifier `user.clearance_level >= exercise.classification_level` dans `ExercisePermissionHandler` et documenter en Partie L les prérequis non négociables d'homologation formelle indépendante (*air-gap*, chiffrement, HSM/gestion de clés, séparation physique) avant tout traitement de données sensibles ou classifiées.

## Conséquences
- Aucune refonte de schéma requise pour évoluer vers un environnement à diffusion restreinte ; aucune conformité n'est revendiquée sans audit formel.
