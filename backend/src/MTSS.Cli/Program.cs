using Microsoft.EntityFrameworkCore;
using MTSS.Domain.Entities;
using MTSS.Domain.Enums;
using MTSS.Infrastructure.Persistence;
using MTSS.Infrastructure.Persistence.Seed;
using MTSS.Infrastructure.Security;
using NetTopologySuite.Features;
using NetTopologySuite.IO;

if (args.Length == 0)
{
    Console.WriteLine("MTSS CLI — Commandes : seed-demo | bootstrap-admin | verify-geojson <dossier>");
    return 1;
}

var command = args[0].ToLowerInvariant();
if (command == "verify-geojson")
{
    var dir = args.Length > 1 ? args[1] : "gis/sample_geojson";
    return VerifyGeoJsonDirectory(dir);
}

var connStr = Environment.GetEnvironmentVariable("MTSS_CONNECTION_STRING")
    ?? "Host=localhost;Port=5432;Database=mtss;Username=mtss;Password=mtss_dev_only";

var options = new DbContextOptionsBuilder<MtssDbContext>()
    .UseNpgsql(connStr, o => o.UseNetTopologySuite())
    .UseSnakeCaseNamingConvention()
    .Options;

await using var db = new MtssDbContext(options);
var hasher = new Argon2PasswordHasher();

switch (command)
{
    case "seed-demo":
        await db.Database.MigrateAsync();
        var seeder = new DemoDataSeeder(db, hasher);
        await seeder.SeedAsync();
        Console.WriteLine("Seed de demonstration MTSS applique avec succes (idempotent).");
        return 0;

    case "bootstrap-admin":
        var email = Environment.GetEnvironmentVariable("MTSS_ADMIN_EMAIL") ?? "admin@mtss.local";
        var username = Environment.GetEnvironmentVariable("MTSS_ADMIN_USERNAME") ?? "admin";
        var password = Environment.GetEnvironmentVariable("MTSS_ADMIN_PASSWORD");
        if (string.IsNullOrWhiteSpace(password) || password.Length < 12)
        {
            Console.Error.WriteLine("Erreur : MTSS_ADMIN_PASSWORD requis (>= 12 caracteres).");
            return 2;
        }

        var adminRole = await db.Roles.FirstOrDefaultAsync(r => r.Scope == RoleScope.System && r.Code == "admin");
        if (adminRole is null)
        {
            adminRole = new Role { Code = "admin", Name = "Administrateur", Scope = RoleScope.System };
            db.Roles.Add(adminRole);
            await db.SaveChangesAsync();
        }

        var hasAdmin = await db.UserRoles.AnyAsync(ur => ur.RoleId == adminRole.Id);
        if (hasAdmin && !args.Contains("--force-reset"))
        {
            Console.Error.WriteLine("Un administrateur existe deja. Utiliser --force-reset pour reinitialiser.");
            return 3;
        }

        var user = await db.Users.FirstOrDefaultAsync(u => u.Username == username);
        if (user is null)
        {
            user = new User
            {
                Username = username,
                Email = email,
                FullName = "Administrateur Systeme",
                PasswordHash = hasher.HashPassword(password),
                IsActive = true
            };
            db.Users.Add(user);
            await db.SaveChangesAsync();
            db.UserRoles.Add(new UserRole { UserId = user.Id, RoleId = adminRole.Id });
        }
        else
        {
            user.PasswordHash = hasher.HashPassword(password);
            user.FailedLoginAttempts = 0;
            user.LockedUntil = null;
        }

        db.AuditLogs.Add(new AuditLog
        {
            ActorUserId = user.Id,
            Action = "ADMIN_BOOTSTRAPPED",
            ResourceType = "users",
            ResourceId = user.Id.ToString(),
            Outcome = AuditOutcome.Success
        });
        await db.SaveChangesAsync();
        Console.WriteLine($"Compte administrateur '{username}' initialise.");
        return 0;

    default:
        Console.Error.WriteLine($"Commande inconnue : {command}");
        return 1;
}

static int VerifyGeoJsonDirectory(string directory)
{
    if (!Directory.Exists(directory))
    {
        Console.Error.WriteLine($"Dossier introuvable : {directory}");
        return 2;
    }

    var reader = new GeoJsonReader();
    var files = Directory.GetFiles(directory, "*.geojson");
    var errors = 0;
    foreach (var file in files)
    {
        var json = File.ReadAllText(file);
        var fc = reader.Read<FeatureCollection>(json);
        if (fc is null)
        {
            Console.Error.WriteLine($"INVALIDE : {file}");
            errors++;
            continue;
        }

        foreach (var feat in fc)
        {
            if (feat.Geometry is null || !feat.Geometry.IsValid)
            {
                Console.Error.WriteLine($"GEOMETRIE INVALIDE dans {file}");
                errors++;
            }
        }
    }

    Console.WriteLine($"Verification GeoJSON terminee : {files.Length} fichier(s), {errors} erreur(s).");
    return errors == 0 ? 0 : 1;
}
