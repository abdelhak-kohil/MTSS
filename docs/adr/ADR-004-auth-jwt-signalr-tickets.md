# ADR-004 — Authentification Argon2id, JWT + Refresh Cookie `HttpOnly` et Tickets SignalR

- **Statut :** Accepté | **Date :** 2026-11-29 | **Tâche :** `MOD-00-T04`

## Contexte
Les comptes utilisateurs, sessions API et connexions SignalR doivent résister au vol de jeton, au brute-force et aux fuites de JWT dans les journaux d'URL Nginx.

## Décision
1. **Mots de passe :** hachage **Argon2id** (`Konscious.Security.Cryptography.Argon2`), politique >= 12 caractères, `AddRateLimiter` ASP.NET Core et verrouillage temporaire après 5 échecs.
2. **Sessions HTTP :** JWT d'accès court terme (`15 min`) en mémoire côté React + refresh token opaque rotatif en cookie `HttpOnly; Secure; SameSite=Strict` (hash `SHA-256` dans `user_sessions`, révocation de famille en cas de rejeu).
3. **SignalR :** échange préalable d'un **ticket éphémère à usage unique** (TTL 30 s) via `POST /api/v1/exercises/{id}/realtime-ticket`.

## Conséquences
- Zéro JWT durable en `localStorage` ou dans les logs Nginx ; révocation immédiate des sessions.
