using MTSS.Domain.Common;
using MTSS.Domain.Enums;

namespace MTSS.Domain.Entities;

public sealed class EventTemplate : BaseEntity, IAuditableEntity
{
    public required string Code { get; set; }
    public required string Category { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public string Severity { get; set; } = "NORMAL";
    public int DefaultSlaMinutes { get; set; } = 30;
    public string DefaultPayloadJson { get; set; } = "{}";
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class MselEvent : BaseEntity, IAuditableEntity
{
    public Guid ExerciseId { get; set; }
    public Exercise Exercise { get; set; } = null!;
    public Guid? TemplateId { get; set; }
    public EventTemplate? Template { get; set; }
    public required string Code { get; set; }
    public required string Category { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public string Severity { get; set; } = "NORMAL";
    public MselTriggerType TriggerType { get; set; } = MselTriggerType.Scheduled;
    public DateTimeOffset? ScheduledSimTime { get; set; }
    public DateTimeOffset? TriggeredSimTime { get; set; }
    public MselEventStatus Status { get; set; } = MselEventStatus.Planifie;
    public int SlaMinutes { get; set; } = 30;
    public string PayloadJson { get; set; } = "{}";
    public Guid CreatedByUserId { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<EventRecipient> Recipients { get; set; } = new List<EventRecipient>();
}

public sealed class EventRecipient : BaseEntity
{
    public Guid EventId { get; set; }
    public MselEvent Event { get; set; } = null!;
    public required string TargetType { get; set; }
    public Guid? OrganizationId { get; set; }
    public Guid? UserId { get; set; }
    public DateTimeOffset? AcknowledgedAt { get; set; }
    public DateTimeOffset? AcknowledgedSimTime { get; set; }
    public DateTimeOffset? ClosedAt { get; set; }
    public string? ResponseText { get; set; }
}

public sealed class Channel : BaseEntity, IAuditableEntity
{
    public Guid ExerciseId { get; set; }
    public Exercise Exercise { get; set; } = null!;
    public required string Name { get; set; }
    public ChannelType ChannelType { get; set; }
    public Guid? OrganizationId { get; set; }
    public Guid? SecondaryOrganizationId { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class Message : BaseEntity
{
    public Guid ChannelId { get; set; }
    public Channel Channel { get; set; } = null!;
    public Guid ExerciseId { get; set; }
    public Guid SenderUserId { get; set; }
    public Guid ClientMsgId { get; set; }
    public MessagePriority Priority { get; set; } = MessagePriority.Normal;
    public required string Body { get; set; }
    public DateTimeOffset SimTime { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public Guid? ReplyToMessageId { get; set; }
}

public sealed class StructuredReport : BaseEntity, IAuditableEntity, IClassifiedEntity
{
    public Guid ExerciseId { get; set; }
    public Exercise Exercise { get; set; } = null!;
    public Guid AuthorUserId { get; set; }
    public Guid? OrganizationId { get; set; }
    public ReportType ReportType { get; set; }
    public required string Title { get; set; }
    public string StructuredDataJson { get; set; } = "{}";
    public double CompletenessScore { get; set; }
    public ReportStatus Status { get; set; } = ReportStatus.Brouillon;
    public Guid? RelatedEventId { get; set; }
    public DateTimeOffset? SubmittedSimTime { get; set; }
    public DateTimeOffset? AcknowledgedAt { get; set; }
    public int ClassificationLevel { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class Attachment : BaseEntity
{
    public Guid ExerciseId { get; set; }
    public Guid? ReportId { get; set; }
    public Guid? MessageId { get; set; }
    public Guid UploadedByUserId { get; set; }
    public Guid StorageKey { get; set; } = Guid.NewGuid();
    public required string OriginalFilename { get; set; }
    public required string MimeType { get; set; }
    public long SizeBytes { get; set; }
    public required string Sha256 { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
