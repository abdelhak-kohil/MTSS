using Microsoft.EntityFrameworkCore;
using MTSS.Domain.Common;
using MTSS.Domain.Entities;

namespace MTSS.Infrastructure.Persistence;

public sealed class MtssDbContext(DbContextOptions<MtssDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<UserSession> UserSessions => Set<UserSession>();

    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<OrganizationMember> OrganizationMembers => Set<OrganizationMember>();
    public DbSet<Scenario> Scenarios => Set<Scenario>();
    public DbSet<ScenarioVersion> ScenarioVersions => Set<ScenarioVersion>();
    public DbSet<Exercise> Exercises => Set<Exercise>();
    public DbSet<Participant> Participants => Set<Participant>();
    public DbSet<ExerciseRole> ExerciseRoles => Set<ExerciseRole>();

    public DbSet<MapLayer> MapLayers => Set<MapLayer>();
    public DbSet<SimEntity> Entities => Set<SimEntity>();
    public DbSet<ResourceItem> Resources => Set<ResourceItem>();
    public DbSet<SimulationSnapshot> SimulationSnapshots => Set<SimulationSnapshot>();
    public DbSet<SimulationLog> SimulationLogs => Set<SimulationLog>();

    public DbSet<EventTemplate> EventTemplates => Set<EventTemplate>();
    public DbSet<MselEvent> Events => Set<MselEvent>();
    public DbSet<EventRecipient> EventRecipients => Set<EventRecipient>();
    public DbSet<Channel> Channels => Set<Channel>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<StructuredReport> Reports => Set<StructuredReport>();
    public DbSet<Attachment> Attachments => Set<Attachment>();

    public DbSet<Decision> Decisions => Set<Decision>();
    public DbSet<CoordinationTask> Tasks => Set<CoordinationTask>();
    public DbSet<TaskDependency> TaskDependencies => Set<TaskDependency>();
    public DbSet<TaskComment> TaskComments => Set<TaskComment>();
    public DbSet<Evaluation> Evaluations => Set<Evaluation>();
    public DbSet<EvaluationMetric> EvaluationMetrics => Set<EvaluationMetric>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<SystemSetting> SystemSettings => Set<SystemSetting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasPostgresExtension("postgis");
        modelBuilder.HasPostgresExtension("pgcrypto");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MtssDbContext).Assembly);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        foreach (var entry in ChangeTracker.Entries<IAuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.UpdatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
            }
        }
        return base.SaveChangesAsync(cancellationToken);
    }
}
