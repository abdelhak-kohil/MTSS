using MTSS.Domain.Common;
using MTSS.Domain.Enums;
using NetTopologySuite.Geometries;

namespace MTSS.Domain.Entities;

public sealed class MapLayer : BaseEntity, IAuditableEntity, IClassifiedEntity
{
    public Guid? ScenarioVersionId { get; set; }
    public ScenarioVersion? ScenarioVersion { get; set; }
    public Guid? ExerciseId { get; set; }
    public Exercise? Exercise { get; set; }
    public required string Name { get; set; }
    public required string LayerType { get; set; }
    public required string SourceType { get; set; }
    public string GeoJsonData { get; set; } = "{}";
    public Polygon? Bbox { get; set; }
    public string StyleJson { get; set; } = "{}";
    public int ZIndex { get; set; }
    public bool IsVisibleByDefault { get; set; } = true;
    public required string Attribution { get; set; }
    public required string LicenseCode { get; set; }
    public int ClassificationLevel { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class SimEntity : BaseEntity, IAuditableEntity
{
    public Guid ExerciseId { get; set; }
    public Exercise Exercise { get; set; } = null!;
    public Guid OrganizationId { get; set; }
    public Organization Organization { get; set; } = null!;
    public required string Code { get; set; }
    public required string Name { get; set; }
    public required string EntityType { get; set; }
    public EntityOperationalStatus Status { get; set; } = EntityOperationalStatus.Disponible;
    public Geometry? Geom { get; set; }
    public double AltitudeMeters { get; set; }
    public double HeadingDeg { get; set; }
    public double SpeedKmh { get; set; }
    public string AttributesJson { get; set; } = "{}";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class ResourceItem : BaseEntity, IAuditableEntity
{
    public Guid ExerciseId { get; set; }
    public Exercise Exercise { get; set; } = null!;
    public Guid OrganizationId { get; set; }
    public Organization Organization { get; set; } = null!;
    public Guid? EntityId { get; set; }
    public SimEntity? Entity { get; set; }
    public required string Code { get; set; }
    public required string Name { get; set; }
    public required string Category { get; set; }
    public required string Unit { get; set; }
    public double QuantityTotal { get; set; }
    public double QuantityAvailable { get; set; }
    public double AlertThreshold { get; set; }
    public int ReplenishmentDelayMinutes { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class SimulationSnapshot : BaseEntity
{
    public Guid ExerciseId { get; set; }
    public Exercise Exercise { get; set; } = null!;
    public long EventSeq { get; set; }
    public DateTimeOffset SimTime { get; set; }
    public string StateBlobJson { get; set; } = "{}";
    public required string ChecksumSha256 { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class SimulationLog : BaseEntity
{
    public Guid ExerciseId { get; set; }
    public Exercise Exercise { get; set; } = null!;
    public long EventSeq { get; set; }
    public DateTimeOffset SimTime { get; set; }
    public DateTimeOffset ServerTs { get; set; } = DateTimeOffset.UtcNow;
    public required string EventType { get; set; }
    public Guid? ActorUserId { get; set; }
    public string PayloadJson { get; set; } = "{}";
}
