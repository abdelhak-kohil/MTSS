using MTSS.Domain.Common;
using MTSS.Domain.Enums;

namespace MTSS.Domain.Entities;

public sealed class Decision : BaseEntity, IAuditableEntity
{
    public Guid ExerciseId { get; set; }
    public Exercise Exercise { get; set; } = null!;
    public Guid? OrganizationId { get; set; }
    public Guid AuthorUserId { get; set; }
    public Guid? ValidatorUserId { get; set; }
    public required string DecisionType { get; set; }
    public required string Title { get; set; }
    public DecisionStatus Status { get; set; } = DecisionStatus.Brouillon;
    public required string ContextText { get; set; }
    public string OptionsJson { get; set; } = "[]";
    public string? SelectedOption { get; set; }
    public string ResourceImpactJson { get; set; } = "{}";
    public Guid? RelatedEventId { get; set; }
    public Guid? RelatedReportId { get; set; }
    public string? ValidatorComment { get; set; }
    public DateTimeOffset? ValidatedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class CoordinationTask : BaseEntity, IAuditableEntity
{
    public Guid ExerciseId { get; set; }
    public Exercise Exercise { get; set; } = null!;
    public Guid? DecisionId { get; set; }
    public Decision? Decision { get; set; }
    public Guid? OrganizationId { get; set; }
    public Guid? AssigneeUserId { get; set; }
    public required string Title { get; set; }
    public string? Objective { get; set; }
    public CoordinationTaskCategory Category { get; set; } = CoordinationTaskCategory.Operationnelle;
    public MessagePriority Priority { get; set; } = MessagePriority.Normal;
    public CoordinationTaskStatus Status { get; set; } = CoordinationTaskStatus.AFaire;
    public DateTimeOffset? DueSimTime { get; set; }
    public string? StatusReason { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class TaskDependency
{
    public Guid TaskId { get; set; }
    public CoordinationTask Task { get; set; } = null!;
    public Guid DependsOnTaskId { get; set; }
    public CoordinationTask DependsOnTask { get; set; } = null!;
}

public sealed class TaskComment : BaseEntity
{
    public Guid TaskId { get; set; }
    public CoordinationTask Task { get; set; } = null!;
    public Guid AuthorUserId { get; set; }
    public required string Body { get; set; }
    public DateTimeOffset SimTime { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class Evaluation : BaseEntity, IAuditableEntity
{
    public Guid ExerciseId { get; set; }
    public Exercise Exercise { get; set; } = null!;
    public Guid EvaluatorUserId { get; set; }
    public string QualitativeRubricJson { get; set; } = "{}";
    public string? InstructorNotes { get; set; }
    public DateTimeOffset? FinalizedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class EvaluationMetric : BaseEntity
{
    public Guid ExerciseId { get; set; }
    public Exercise Exercise { get; set; } = null!;
    public required string MetricCode { get; set; }
    public string FormulaVersion { get; set; } = "1.0";
    public double ValueNumeric { get; set; }
    public required string Unit { get; set; }
    public double Weight { get; set; } = 1.0;
    public string DetailsJson { get; set; } = "{}";
    public DateTimeOffset ComputedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class AuditLog : BaseEntity
{
    public DateTimeOffset OccurredAt { get; set; } = DateTimeOffset.UtcNow;
    public Guid? ActorUserId { get; set; }
    public Guid? ExerciseId { get; set; }
    public required string Action { get; set; }
    public required string ResourceType { get; set; }
    public string? ResourceId { get; set; }
    public string? IpAddress { get; set; }
    public string? RequestId { get; set; }
    public string? BeforeJson { get; set; }
    public string? AfterJson { get; set; }
    public AuditOutcome Outcome { get; set; } = AuditOutcome.Success;
}

public sealed class SystemSetting
{
    public required string Key { get; set; }
    public string ValueJson { get; set; } = "{}";
    public Guid? UpdatedByUserId { get; set; }
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}
