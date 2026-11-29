using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using MTSS.Domain.Entities;
using MTSS.Infrastructure.Persistence;
using Xunit;

namespace MTSS.UnitTests.Persistence;

public sealed class MtssModelConfigurationTests
{
    private static MtssDbContext CreateContext()
    {
        var opts = new DbContextOptionsBuilder<MtssDbContext>()
            .UseNpgsql("Host=localhost;Database=mtss_design", o => o.UseNetTopologySuite())
            .UseSnakeCaseNamingConvention()
            .Options;
        return new MtssDbContext(opts);
    }

    [Fact]
    public void Model_ShouldContainAllCoreTablesAndSpatialIndexes()
    {
        using var db = CreateContext();
        var model = db.GetService<IDesignTimeModel>().Model;
        var tableNames = model.GetEntityTypes()
            .Select(et => et.GetTableName())
            .Where(n => n is not null)
            .ToHashSet();

        tableNames.Should().Contain([
            "users", "roles", "permissions", "role_permissions", "user_roles", "user_sessions",
            "organizations", "organization_members", "scenarios", "scenario_versions",
            "exercises", "participants", "exercise_roles",
            "map_layers", "entities", "resources", "simulation_snapshots", "simulation_logs",
            "event_templates", "events", "event_recipients", "channels", "messages", "reports", "attachments",
            "decisions", "tasks", "task_dependencies", "task_comments",
            "evaluations", "evaluation_metrics", "audit_logs", "system_settings"
        ]);

        var entityType = model.FindEntityType(typeof(SimEntity))!;
        var geomIndexes = entityType.GetIndexes()
            .Where(i => i.Properties.Any(p => p.Name == nameof(SimEntity.Geom)))
            .ToList();
        geomIndexes.Should().NotBeEmpty();

        var simLogType = model.FindEntityType(typeof(SimulationLog))!;
        simLogType.GetIndexes().Should().Contain(i =>
            i.IsUnique &&
            i.Properties.Count == 2 &&
            i.Properties[0].Name == nameof(SimulationLog.ExerciseId) &&
            i.Properties[1].Name == nameof(SimulationLog.EventSeq));

        var resourceType = model.FindEntityType(typeof(ResourceItem))!;
        resourceType.GetCheckConstraints().Should().Contain(c => c.Name == "ck_resources_available_bounds");
    }
}
