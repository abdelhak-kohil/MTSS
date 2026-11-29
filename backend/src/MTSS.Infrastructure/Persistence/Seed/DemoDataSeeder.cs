using Microsoft.EntityFrameworkCore;
using MTSS.Domain.Entities;
using MTSS.Domain.Enums;
using MTSS.Infrastructure.Security;
using NetTopologySuite;
using NetTopologySuite.Geometries;

namespace MTSS.Infrastructure.Persistence.Seed;

public sealed class DemoDataSeeder(MtssDbContext db, IPasswordHasherService hasher)
{
    private static readonly GeometryFactory GeoFactory = NtsGeometryServices.Instance.CreateGeometryFactory(srid: 4326);

    public async Task SeedAsync(CancellationToken ct = default)
    {
        await SeedSystemSettingsAsync(ct);
        var roles = await SeedRolesAndPermissionsAsync(ct);
        var users = await SeedDemoUsersAsync(roles, ct);
        var orgs = await SeedOrbatAsync(ct);
        await SeedEventTemplatesAsync(ct);
        await SeedDemoScenarioAndExerciseAsync(users, orgs, roles, ct);
    }

    private async Task SeedSystemSettingsAsync(CancellationToken ct)
    {
        var defaults = new (string Key, string ValueJson)[]
        {
            ("classification_banner", "{\"label\":\"EXERCICE — DONNEES FICTIVES\",\"color\":\"#1B365D\"}"),
            ("attachments_enabled", "{\"enabled\":true,\"maxSizeMb\":10}"),
            ("snapshot_interval_seconds", "{\"seconds\":60}")
        };

        foreach (var (key, val) in defaults)
        {
            if (!await db.SystemSettings.AnyAsync(s => s.Key == key, ct))
            {
                db.SystemSettings.Add(new SystemSetting { Key = key, ValueJson = val });
            }
        }
        await db.SaveChangesAsync(ct);
    }

    private async Task<Dictionary<string, Role>> SeedRolesAndPermissionsAsync(CancellationToken ct)
    {
        var permDefs = new (string Code, string Res, string Act)[]
        {
            ("users:manage", "users", "manage"),
            ("organizations:write", "organizations", "write"),
            ("scenarios:write", "scenarios", "write"),
            ("exercises:create", "exercises", "create"),
            ("exercises:control", "exercises", "control"),
            ("msel:trigger", "msel", "trigger"),
            ("msel:ack", "msel", "ack"),
            ("messages:send", "messages", "send"),
            ("reports:submit", "reports", "submit"),
            ("tasks:manage", "tasks", "manage"),
            ("decisions:approve", "decisions", "approve"),
            ("evaluations:write", "evaluations", "write"),
            ("audit:read", "audit", "read"),
            ("admin:settings", "admin", "settings")
        };

        foreach (var (code, res, act) in permDefs)
        {
            if (!await db.Permissions.AnyAsync(p => p.Code == code, ct))
            {
                db.Permissions.Add(new Permission { Code = code, Resource = res, Action = act });
            }
        }
        await db.SaveChangesAsync(ct);

        var roleDefs = new (string Code, string Name, RoleScope Scope)[]
        {
            ("admin", "Administrateur", RoleScope.System),
            ("instructor", "Instructeur", RoleScope.System),
            ("user", "Utilisateur standard", RoleScope.System),
            ("excon", "Directeur d'exercice (EXCON)", RoleScope.Exercise),
            ("coordinator", "Coordinateur d'organisation", RoleScope.Exercise),
            ("participant", "Participant", RoleScope.Exercise),
            ("observer", "Observateur / Evaluateur", RoleScope.Exercise)
        };

        foreach (var (code, name, scope) in roleDefs)
        {
            if (!await db.Roles.AnyAsync(r => r.Code == code && r.Scope == scope, ct))
            {
                db.Roles.Add(new Role { Code = code, Name = name, Scope = scope });
            }
        }
        await db.SaveChangesAsync(ct);

        return await db.Roles.ToDictionaryAsync(r => $"{r.Scope}:{r.Code}", ct);
    }

    private async Task<Dictionary<string, User>> SeedDemoUsersAsync(Dictionary<string, Role> roles, CancellationToken ct)
    {
        var demoUsers = new (string Username, string Email, string FullName, string SysRole)[]
        {
            ("admin.demo", "admin@mtss.local", "Administrateur Demo", "admin"),
            ("excon.demo", "excon@mtss.local", "Instructeur EXCON", "instructor"),
            ("coord.nord", "coord.nord@mtss.local", "Coordinateur Secteur Nord", "user"),
            ("coord.log", "coord.log@mtss.local", "Coordinateur Logistique", "user"),
            ("part.alpha", "alpha@mtss.local", "Operateur Unite Alpha", "user"),
            ("part.bravo", "bravo@mtss.local", "Operateur Unite Bravo", "user"),
            ("part.soutien", "soutien@mtss.local", "Operateur Soutien", "user"),
            ("obs.retex", "observer@mtss.local", "Evaluateur RETEX", "user")
        };

        var defaultDemoPwd = "MtssDemo!2026#ChangeMe";
        foreach (var (username, email, fullName, sysRole) in demoUsers)
        {
            var user = await db.Users.FirstOrDefaultAsync(u => u.Username == username, ct);
            if (user is null)
            {
                user = new User
                {
                    Username = username,
                    Email = email,
                    FullName = fullName,
                    PasswordHash = hasher.HashPassword(defaultDemoPwd),
                    IsActive = true
                };
                db.Users.Add(user);
                await db.SaveChangesAsync(ct);

                var role = roles[$"{RoleScope.System}:{sysRole}"];
                db.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = role.Id });
                await db.SaveChangesAsync(ct);
            }
        }

        return await db.Users.ToDictionaryAsync(u => u.Username, ct);
    }

    private async Task<Dictionary<string, Organization>> SeedOrbatAsync(CancellationToken ct)
    {
        var hq = await db.Organizations.FirstOrDefaultAsync(o => o.Code == "CMD-THEATRE", ct);
        if (hq is null)
        {
            hq = new Organization
            {
                Code = "CMD-THEATRE",
                Name = "Commandement de Theatre (Fictif)",
                Echelon = "THEATRE",
                OrgType = "HQ",
                Side = "BLUE",
                ColorHex = "#1B365D"
            };
            db.Organizations.Add(hq);
            await db.SaveChangesAsync(ct);
        }

        var subs = new (string Code, string Name, string Echelon, string Type, string Color)[]
        {
            ("GRP-NORD", "Groupement Secteur Nord", "BRIGADE", "MANEUVER", "#2563EB"),
            ("GRP-SUD", "Groupement Secteur Sud", "BRIGADE", "MANEUVER", "#0284C7"),
            ("BASE-LOG", "Base de Soutien Logistique", "REGIMENT", "LOGISTICS", "#059669")
        };

        foreach (var (code, name, echelon, type, color) in subs)
        {
            if (!await db.Organizations.AnyAsync(o => o.Code == code, ct))
            {
                db.Organizations.Add(new Organization
                {
                    ParentId = hq.Id,
                    Code = code,
                    Name = name,
                    Echelon = echelon,
                    OrgType = type,
                    Side = "BLUE",
                    ColorHex = color
                });
            }
        }
        await db.SaveChangesAsync(ct);
        return await db.Organizations.ToDictionaryAsync(o => o.Code, ct);
    }

    private async Task SeedEventTemplatesAsync(CancellationToken ct)
    {
        var templates = new (string Code, string Cat, string Title, string Sev, int Sla)[]
        {
            ("TPL-COM-01", "communication", "Coupure relais radio secteur Nord", "HIGH", 20),
            ("TPL-LOG-01", "logistique", "Rupture temporaire approvisionnement carburant", "HIGH", 30),
            ("TPL-MET-01", "meteo", "Alerte meteo forte degradant les transits (-40%)", "MEDIUM", 25),
            ("TPL-TEC-01", "technique", "Panne informatique fictive poste de coordination", "MEDIUM", 20),
            ("TPL-LOG-02", "logistique", "Demande urgente de renfort transport sanitaire", "URGENT", 15),
            ("TPL-CRD-01", "coordination", "Demande de deconfliction corridor logistique Est", "NORMAL", 30),
            ("TPL-INF-01", "technique", "Indisponibilite pont routier axe principal", "HIGH", 25),
            ("TPL-LOG-03", "logistique", "Seuil critique munitions/consommables simules", "HIGH", 20),
            ("TPL-CRD-02", "coordination", "Demande de compte rendu SITREP extraordinaire", "NORMAL", 15),
            ("TPL-TAC-01", "tactique_simule", "Reconfiguration dispositif sur changement de situation", "HIGH", 30)
        };

        foreach (var (code, cat, title, sev, sla) in templates)
        {
            if (!await db.EventTemplates.AnyAsync(t => t.Code == code, ct))
            {
                db.EventTemplates.Add(new EventTemplate
                {
                    Code = code,
                    Category = cat,
                    Title = title,
                    Severity = sev,
                    DefaultSlaMinutes = sla
                });
            }
        }
        await db.SaveChangesAsync(ct);
    }

    private async Task SeedDemoScenarioAndExerciseAsync(
        Dictionary<string, User> users,
        Dictionary<string, Organization> orgs,
        Dictionary<string, Role> roles,
        CancellationToken ct)
    {
        var scenario = await db.Scenarios.FirstOrDefaultAsync(s => s.Code == "SCN-DEMO-01", ct);
        if (scenario is null)
        {
            scenario = new Scenario
            {
                Code = "SCN-DEMO-01",
                Title = "Exercice de Coordination Inter-Organisations — Horizon",
                Summary = "Scenario fictif de demonstration couvrant planification, logistique, COP 2D/3D et RETEX.",
                PedagogicalObjectives = "Evaluer la reactivite MSEL, la qualite des SITREP et la coordination ORBAT.",
                TargetDurationMinutes = 180,
                CreatedByUserId = users["excon.demo"].Id
            };
            db.Scenarios.Add(scenario);
            await db.SaveChangesAsync(ct);
        }

        var version = await db.ScenarioVersions.FirstOrDefaultAsync(
            v => v.ScenarioId == scenario.Id && v.VersionNumber == "1.0", ct);
        if (version is null)
        {
            var bounds = GeoFactory.CreatePolygon([
                new Coordinate(2.0, 48.5),
                new Coordinate(3.0, 48.5),
                new Coordinate(3.0, 49.2),
                new Coordinate(2.0, 49.2),
                new Coordinate(2.0, 48.5)
            ]);
            version = new ScenarioVersion
            {
                ScenarioId = scenario.Id,
                VersionNumber = "1.0",
                IsFrozen = true,
                InitialSimTime = new DateTimeOffset(2026, 12, 1, 8, 0, 0, TimeSpan.Zero),
                DefaultBounds = bounds,
                ConfigJson = "{\"demo\":true}"
            };
            db.ScenarioVersions.Add(version);
            await db.SaveChangesAsync(ct);
        }

        var exercise = await db.Exercises.FirstOrDefaultAsync(e => e.Code == "EX-DEMO-001", ct);
        if (exercise is not null)
        {
            return;
        }

        exercise = new Exercise
        {
            ScenarioVersionId = version.Id,
            Code = "EX-DEMO-001",
            Title = "Session Demonstration MTSS #1",
            Status = ExerciseStatus.Pret,
            RandomSeed = 20261201,
            SimTime = version.InitialSimTime,
            ClockSpeed = 1.0
        };
        db.Exercises.Add(exercise);
        await db.SaveChangesAsync(ct);

        var orgKeys = new[] { "CMD-THEATRE", "GRP-NORD", "GRP-SUD", "BASE-LOG" };
        for (var i = 1; i <= 15; i++)
        {
            var org = orgs[orgKeys[(i - 1) % orgKeys.Length]];
            db.Entities.Add(new SimEntity
            {
                ExerciseId = exercise.Id,
                OrganizationId = org.Id,
                Code = $"ENT-{i:00}",
                Name = $"Unite Simulee {i:00} ({org.Code})",
                EntityType = i <= 3 ? "HQ" : (i <= 10 ? "UNIT" : "LOGISTICS"),
                Geom = GeoFactory.CreatePoint(new Coordinate(2.15 + (i * 0.05), 48.6 + ((i % 5) * 0.1)))
            });
        }

        for (var i = 1; i <= 12; i++)
        {
            var org = orgs[orgKeys[(i - 1) % orgKeys.Length]];
            db.Resources.Add(new ResourceItem
            {
                ExerciseId = exercise.Id,
                OrganizationId = org.Id,
                Code = $"RES-{i:00}",
                Name = $"Ressource Generique {i:00}",
                Category = i % 2 == 0 ? "CARBURANT" : "VEHICULES",
                Unit = i % 2 == 0 ? "L" : "UNITE",
                QuantityTotal = 100,
                QuantityAvailable = 85,
                AlertThreshold = 20,
                ReplenishmentDelayMinutes = 30
            });
        }

        var exconPart = new Participant
        {
            ExerciseId = exercise.Id,
            UserId = users["excon.demo"].Id,
            OrganizationId = orgs["CMD-THEATRE"].Id
        };
        db.Participants.Add(exconPart);
        await db.SaveChangesAsync(ct);

        db.ExerciseRoles.Add(new ExerciseRole
        {
            ParticipantId = exconPart.Id,
            RoleId = roles[$"{RoleScope.Exercise}:excon"].Id
        });
        await db.SaveChangesAsync(ct);
    }
}
