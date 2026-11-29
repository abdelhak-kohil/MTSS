using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MTSS.Domain.Entities;

namespace MTSS.Infrastructure.Persistence.Configurations;

public sealed class OrganizationConfiguration : IEntityTypeConfiguration<Organization>
{
    public void Configure(EntityTypeBuilder<Organization> builder)
    {
        builder.ToTable("organizations", t =>
            t.HasCheckConstraint("ck_organizations_no_self_parent", "parent_id IS NULL OR parent_id <> id"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Echelon).HasMaxLength(64).IsRequired();
        builder.Property(x => x.OrgType).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Side).HasMaxLength(32).IsRequired();
        builder.Property(x => x.ColorHex).HasMaxLength(16).IsRequired();
        builder.Property(x => x.SymbolCode).HasMaxLength(64);
        builder.HasIndex(x => x.Code).IsUnique().HasFilter("deleted_at IS NULL");
        builder.HasOne(x => x.Parent).WithMany(x => x.Children).HasForeignKey(x => x.ParentId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class OrganizationMemberConfiguration : IEntityTypeConfiguration<OrganizationMember>
{
    public void Configure(EntityTypeBuilder<OrganizationMember> builder)
    {
        builder.ToTable("organization_members");
        builder.HasKey(x => new { x.OrganizationId, x.UserId });
        builder.Property(x => x.PositionTitle).HasMaxLength(128);
        builder.HasOne(x => x.Organization).WithMany().HasForeignKey(x => x.OrganizationId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class ScenarioConfiguration : IEntityTypeConfiguration<Scenario>
{
    public void Configure(EntityTypeBuilder<Scenario> builder)
    {
        builder.ToTable("scenarios", t =>
            t.HasCheckConstraint("ck_scenarios_duration_positive", "target_duration_minutes > 0"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Title).HasMaxLength(255).IsRequired();
        builder.Property(x => x.TagsJson).HasColumnType("jsonb").IsRequired();
        builder.HasIndex(x => x.Code).IsUnique().HasFilter("deleted_at IS NULL");
    }
}

public sealed class ScenarioVersionConfiguration : IEntityTypeConfiguration<ScenarioVersion>
{
    public void Configure(EntityTypeBuilder<ScenarioVersion> builder)
    {
        builder.ToTable("scenario_versions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.VersionNumber).HasMaxLength(32).IsRequired();
        builder.Property(x => x.DefaultBounds).HasColumnType("geometry(Polygon, 4326)");
        builder.Property(x => x.ConfigJson).HasColumnType("jsonb").IsRequired();
        builder.HasIndex(x => new { x.ScenarioId, x.VersionNumber }).IsUnique();
        builder.HasIndex(x => x.DefaultBounds).HasMethod("gist");
        builder.HasOne(x => x.Scenario).WithMany(s => s.Versions).HasForeignKey(x => x.ScenarioId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class ExerciseConfiguration : IEntityTypeConfiguration<Exercise>
{
    public void Configure(EntityTypeBuilder<Exercise> builder)
    {
        builder.ToTable("exercises", t =>
            t.HasCheckConstraint("ck_exercises_clock_speed_range", "clock_speed >= 0.5 AND clock_speed <= 10.0"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Title).HasMaxLength(255).IsRequired();
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(x => x.VisibilityPolicyJson).HasColumnType("jsonb").IsRequired();
        builder.Property(x => x.VersionLock).IsConcurrencyToken();
        builder.HasIndex(x => x.Code).IsUnique();
        builder.HasIndex(x => x.Status);
        builder.HasOne(x => x.ScenarioVersion).WithMany().HasForeignKey(x => x.ScenarioVersionId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class ParticipantConfiguration : IEntityTypeConfiguration<Participant>
{
    public void Configure(EntityTypeBuilder<Participant> builder)
    {
        builder.ToTable("participants");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => new { x.ExerciseId, x.UserId }).IsUnique().HasFilter("is_active = true");
        builder.HasIndex(x => new { x.ExerciseId, x.OrganizationId });
        builder.HasOne(x => x.Exercise).WithMany(e => e.Participants).HasForeignKey(x => x.ExerciseId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Organization).WithMany().HasForeignKey(x => x.OrganizationId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class ExerciseRoleConfiguration : IEntityTypeConfiguration<ExerciseRole>
{
    public void Configure(EntityTypeBuilder<ExerciseRole> builder)
    {
        builder.ToTable("exercise_roles");
        builder.HasKey(x => new { x.ParticipantId, x.RoleId });
        builder.HasOne(x => x.Participant).WithMany(p => p.ExerciseRoles).HasForeignKey(x => x.ParticipantId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Role).WithMany().HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
    }
}
