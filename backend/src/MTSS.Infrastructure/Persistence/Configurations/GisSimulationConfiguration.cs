using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MTSS.Domain.Entities;

namespace MTSS.Infrastructure.Persistence.Configurations;

public sealed class MapLayerConfiguration : IEntityTypeConfiguration<MapLayer>
{
    public void Configure(EntityTypeBuilder<MapLayer> builder)
    {
        builder.ToTable("map_layers");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.LayerType).HasMaxLength(64).IsRequired();
        builder.Property(x => x.SourceType).HasMaxLength(64).IsRequired();
        builder.Property(x => x.GeoJsonData).HasColumnType("jsonb").IsRequired();
        builder.Property(x => x.Bbox).HasColumnType("geometry(Polygon, 4326)");
        builder.Property(x => x.StyleJson).HasColumnType("jsonb").IsRequired();
        builder.Property(x => x.Attribution).HasMaxLength(512).IsRequired();
        builder.Property(x => x.LicenseCode).HasMaxLength(64).IsRequired();
        builder.HasIndex(x => x.Bbox).HasMethod("gist");
        builder.HasIndex(x => x.ExerciseId);
        builder.HasIndex(x => x.ScenarioVersionId);
        builder.HasOne(x => x.ScenarioVersion).WithMany().HasForeignKey(x => x.ScenarioVersionId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Exercise).WithMany().HasForeignKey(x => x.ExerciseId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class SimEntityConfiguration : IEntityTypeConfiguration<SimEntity>
{
    public void Configure(EntityTypeBuilder<SimEntity> builder)
    {
        builder.ToTable("entities", t =>
            t.HasCheckConstraint("ck_entities_speed_non_negative", "speed_kmh >= 0"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.EntityType).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(x => x.Geom).HasColumnType("geometry(Geometry, 4326)");
        builder.Property(x => x.AttributesJson).HasColumnType("jsonb").IsRequired();
        builder.HasIndex(x => new { x.ExerciseId, x.Code }).IsUnique();
        builder.HasIndex(x => new { x.ExerciseId, x.OrganizationId });
        builder.HasIndex(x => new { x.ExerciseId, x.Status });
        builder.HasIndex(x => x.Geom).HasMethod("gist");
        builder.HasIndex(x => x.AttributesJson).HasMethod("gin");
        builder.HasOne(x => x.Exercise).WithMany().HasForeignKey(x => x.ExerciseId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Organization).WithMany().HasForeignKey(x => x.OrganizationId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class ResourceItemConfiguration : IEntityTypeConfiguration<ResourceItem>
{
    public void Configure(EntityTypeBuilder<ResourceItem> builder)
    {
        builder.ToTable("resources", t =>
        {
            t.HasCheckConstraint("ck_resources_available_bounds", "quantity_available >= 0 AND quantity_available <= quantity_total");
            t.HasCheckConstraint("ck_resources_total_non_negative", "quantity_total >= 0");
            t.HasCheckConstraint("ck_resources_threshold_non_negative", "alert_threshold >= 0");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Category).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Unit).HasMaxLength(32).IsRequired();
        builder.HasIndex(x => new { x.ExerciseId, x.Code }).IsUnique();
        builder.HasIndex(x => new { x.ExerciseId, x.OrganizationId });
        builder.HasOne(x => x.Exercise).WithMany().HasForeignKey(x => x.ExerciseId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Organization).WithMany().HasForeignKey(x => x.OrganizationId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Entity).WithMany().HasForeignKey(x => x.EntityId).OnDelete(DeleteBehavior.SetNull);
    }
}

public sealed class SimulationSnapshotConfiguration : IEntityTypeConfiguration<SimulationSnapshot>
{
    public void Configure(EntityTypeBuilder<SimulationSnapshot> builder)
    {
        builder.ToTable("simulation_snapshots");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.StateBlobJson).HasColumnType("jsonb").IsRequired();
        builder.Property(x => x.ChecksumSha256).HasMaxLength(64).IsRequired();
        builder.HasIndex(x => new { x.ExerciseId, x.EventSeq }).IsUnique();
        builder.HasOne(x => x.Exercise).WithMany().HasForeignKey(x => x.ExerciseId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class SimulationLogConfiguration : IEntityTypeConfiguration<SimulationLog>
{
    public void Configure(EntityTypeBuilder<SimulationLog> builder)
    {
        builder.ToTable("simulation_logs");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.EventType).HasMaxLength(64).IsRequired();
        builder.Property(x => x.PayloadJson).HasColumnType("jsonb").IsRequired();
        builder.HasIndex(x => new { x.ExerciseId, x.EventSeq }).IsUnique();
        builder.HasIndex(x => new { x.ExerciseId, x.SimTime });
        builder.HasOne(x => x.Exercise).WithMany().HasForeignKey(x => x.ExerciseId).OnDelete(DeleteBehavior.Cascade);
    }
}
