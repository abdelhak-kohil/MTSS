using MTSS.Domain.Common;
using MTSS.Domain.Enums;
using NetTopologySuite.Geometries;

namespace MTSS.Domain.Entities;

public sealed class Organization : BaseEntity, IAuditableEntity, ISoftDeletable, IClassifiedEntity
{
    public Guid? ParentId { get; set; }
    public Organization? Parent { get; set; }
    public ICollection<Organization> Children { get; set; } = new List<Organization>();
    public required string Code { get; set; }
    public required string Name { get; set; }
    public required string Echelon { get; set; }
    public required string OrgType { get; set; }
    public string Side { get; set; } = "BLUE";
    public string ColorHex { get; set; } = "#2563EB";
    public string? SymbolCode { get; set; }
    public string? Description { get; set; }
    public int ClassificationLevel { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? DeletedAt { get; set; }
}

public sealed class OrganizationMember
{
    public Guid OrganizationId { get; set; }
    public Organization Organization { get; set; } = null!;
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string? PositionTitle { get; set; }
    public bool IsPrimary { get; set; }
    public DateTimeOffset JoinedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class Scenario : BaseEntity, IAuditableEntity, ISoftDeletable, IClassifiedEntity
{
    public required string Code { get; set; }
    public required string Title { get; set; }
    public string? Summary { get; set; }
    public string? PedagogicalObjectives { get; set; }
    public int TargetDurationMinutes { get; set; } = 120;
    public string TagsJson { get; set; } = "[]";
    public bool IsArchived { get; set; }
    public Guid CreatedByUserId { get; set; }
    public int ClassificationLevel { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? DeletedAt { get; set; }

    public ICollection<ScenarioVersion> Versions { get; set; } = new List<ScenarioVersion>();
}

public sealed class ScenarioVersion : BaseEntity, IAuditableEntity, IClassifiedEntity
{
    public Guid ScenarioId { get; set; }
    public Scenario Scenario { get; set; } = null!;
    public required string VersionNumber { get; set; }
    public bool IsFrozen { get; set; }
    public DateTimeOffset InitialSimTime { get; set; } = DateTimeOffset.UtcNow;
    public Polygon? DefaultBounds { get; set; }
    public string ConfigJson { get; set; } = "{}";
    public int ClassificationLevel { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class Exercise : BaseEntity, IAuditableEntity, IClassifiedEntity
{
    public Guid ScenarioVersionId { get; set; }
    public ScenarioVersion ScenarioVersion { get; set; } = null!;
    public required string Code { get; set; }
    public required string Title { get; set; }
    public ExerciseStatus Status { get; set; } = ExerciseStatus.Brouillon;
    public long RandomSeed { get; set; }
    public DateTimeOffset SimTime { get; set; } = DateTimeOffset.UtcNow;
    public double ClockSpeed { get; set; } = 1.0;
    public long LastEventSeq { get; set; }
    public string VisibilityPolicyJson { get; set; } = "{\"mode\":\"open\"}";
    public int ClassificationLevel { get; set; }
    public int VersionLock { get; set; }
    public DateTimeOffset? StartedAt { get; set; }
    public DateTimeOffset? EndedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<Participant> Participants { get; set; } = new List<Participant>();
}

public sealed class Participant : BaseEntity
{
    public Guid ExerciseId { get; set; }
    public Exercise Exercise { get; set; } = null!;
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Guid? OrganizationId { get; set; }
    public Organization? Organization { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset JoinedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? LastSeenAt { get; set; }

    public ICollection<ExerciseRole> ExerciseRoles { get; set; } = new List<ExerciseRole>();
}

public sealed class ExerciseRole
{
    public Guid ParticipantId { get; set; }
    public Participant Participant { get; set; } = null!;
    public Guid RoleId { get; set; }
    public Role Role { get; set; } = null!;
}
