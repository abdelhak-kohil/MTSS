# Frontend MTSS — React 18 + TypeScript + Vite (`frontend/`)

- Interface SPA hors ligne (zéro appel CDN / Google Fonts externe).
- Client temps réel `@microsoft/signalr` connecté à `/hubs/v1/exercises`.
- Cartographie 2D (Leaflet) et 3D (CesiumJS autonome) planifiées en Étape 3 (`MOD-09`, `MOD-10`).

## Commandes

```powershell
npm install
npm run dev      # Serveur dev sur http://localhost:5173 (proxy /api et /hubs vers backend)
npm run lint     # ESLint TypeScript strict
npm run test     # Vitest + Testing Library
npm run build    # Compilation TypeScript + bundle production dist/
```
