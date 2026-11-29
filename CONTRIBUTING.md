# Guide de contribution — MTSS

## 1. Stratégie de branches

- `main` : branche stable, toujours compilable et testée (CI 100 % verte).
- Branches de travail nommées selon le code de tâche de la roadmap :
  - `feat/MOD-XX-TYY-description-courte`
  - `fix/MOD-XX-TYY-description-courte`
  - `chore/MOD-XX-TYY-description-courte`
  - `test/MOD-XX-TYY-description-courte`

## 2. Conventions de commits (*Conventional Commits*)

Format obligatoire : `<type>(<scope>): <résumé impératif en minuscules>`

Exemples :
- `feat(mod-01): scaffold aspnet core 8 api with serilog and problem details`
- `feat(mod-02): add postgis entities and ef core initial migration`
- `test(mod-04): add rbac negative authorization matrix`
- `docs(mod-00): add architecture decision records ADR-001 to ADR-006`

## 3. Contrôles obligatoires avant Pull Request (Definition of Done)

1. **Backend (.NET 8 LTS) :**
   ```powershell
   dotnet format backend/MTSS.sln --verify-no-changes
   dotnet build backend/MTSS.sln -c Release --warnaserror
   dotnet test backend/MTSS.sln
   ```
2. **Frontend (React + TypeScript) :**
   ```powershell
   cd frontend
   npm run lint
   npm run test
   npm run build
   ```
3. **Sécurité :** aucun secret, mot de passe, clé privée ou certificat commité dans Git.
4. **Traçabilité :** chaque PR référence son identifiant de tâche (`MOD-XX-TYY`) et respecte le critère d'acceptation de [Roadmap_Modules_et_Taches_MTSS.md](docs/Roadmap_Modules_et_Taches_MTSS.md).
