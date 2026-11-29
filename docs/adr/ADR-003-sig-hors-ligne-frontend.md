# ADR-003 — Stratégie SIG 100 % hors ligne (2D Leaflet + 3D CesiumJS) et Frontend React/TS

- **Statut :** Accepté | **Date :** 2026-11-29 | **Tâche :** `MOD-00-T04`

## Contexte
La plateforme doit fonctionner intégralement sur un réseau local sans accès Internet, offrir une COP 2D fluide et une COP 3D synchronisée, et rester utilisable sur des postes de laboratoire sans GPU dédié haut de gamme.

## Décision
1. **Frontend SPA React 18 + TypeScript (Vite)** plutôt que Blazor afin d'interagir nativement (sans friction JS Interop) avec Leaflet et CesiumJS WebGL.
2. **2D hors ligne :** Leaflet alimenté par des tuiles locales `MBTiles`/`PMTiles` servies sous `/tiles/` + couches GeoJSON validées par NetTopologySuite et stockées en `EPSG:4326` dans PostGIS.
3. **3D autonome :** CesiumJS avec assets copiés dans le bundle local (`CESIUM_BASE_URL`), `Ion.defaultAccessToken = ""`, ellipsoïde WGS84 (ou terrain local), modèles `glTF/GLB` locaux, mode vue unique basculable et fallback automatique 2D si WebGL absent.

## Alternatives écartées
- **Blazor WebAssembly / Server :** surcoût d'interopérabilité JS pour synchroniser Leaflet, CesiumJS et WebGL.
- **Cesium ion / tuiles OSM publiques :** rupture immédiate en mode LAN isolé.

## Conséquences
- Zéro appel externe au démarrage ou en exercice ; empaquetage hors ligne maîtrisé dans `gis/`.
