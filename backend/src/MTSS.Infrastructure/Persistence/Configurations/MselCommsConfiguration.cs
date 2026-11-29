using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MTSS.Domain.Entities;
using NpgsqlTypes;

namespace MTSS.Infrastructure.Persistence.Configurations;

public sealed class EventTemplateConfiguration : IEntityTypeConfiguration<EventTemplate>
{
    public void Configure(EntityTypeBuilder<EventTemplate> builder)
    {
        builder.ToTable("event_templates", t =>
            t.HasCheckConstraint("ck_event_templates_sla_positive", "default_sla_minutes > 0"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Category).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Title).HasMaxLength(255).IsRequired();
        builder.Property(x => x.Severity).HasMaxLength(32).IsRequired();
        builder.Property(x => x.DefaultPayloadJson).HasColumnType("jsonb").IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();
    }
}

public sealed class MselEventConfiguration : IEntityTypeConfiguration<MselEvent>
{
    public void Configure(EntityTypeBuilder<MselEvent> builder)
    {
        builder.ToTable("events", t =>
            t.HasCheckConstraint("ck_events_sla_positive", "sla_minutes > 0"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Category).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Title).HasMaxLength(255).IsRequired();
        builder.Property(x => x.Severity).HasMaxLength(32).IsRequired();
        builder.Property(x => x.TriggerType).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(x => x.PayloadJson).HasColumnType("jsonb").IsRequired();
        builder.HasIndex(x => new { x.ExerciseId, x.Code }).IsUnique();
        builder.HasIndex(x => new { x.ExerciseId, x.Status, x.ScheduledSimTime });
        builder.HasOne(x => x.Exercise).WithMany().HasForeignKey(x => x.ExerciseId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Template).WithMany().HasForeignKey(x => x.TemplateId).OnDelete(DeleteBehavior.SetNull);
    }
}

public sealed class EventRecipientConfiguration : IEntityTypeConfiguration<EventRecipient>
{
    public void Configure(EntityTypeBuilder<EventRecipient> builder)
    {
        builder.ToTable("event_recipients");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TargetType).HasMaxLength(32).IsRequired();
        builder.HasIndex(x => new { x.EventId, x.OrganizationId, x.UserId });
        builder.HasOne(x => x.Event).WithMany(e => e.Recipients).HasForeignKey(x => x.EventId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class ChannelConfiguration : IEntityTypeConfiguration<Channel>
{
    public void Configure(EntityTypeBuilder<Channel> builder)
    {
        builder.ToTable("channels");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.ChannelType).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.HasIndex(x => new { x.ExerciseId, x.ChannelType, x.OrganizationId });
        builder.HasOne(x => x.Exercise).WithMany().HasForeignKey(x => x.ExerciseId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.ToTable("messages");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Priority).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(x => x.Body).IsRequired();
        builder.Property<NpgsqlTsVector>("SearchVector")
            .HasColumnName("search_vector")
            .HasColumnType("tsvector")
            .HasComputedColumnSql("to_tsvector('french', coalesce(body, ''))", stored: true);
        builder.HasIndex(x => x.ClientMsgId).IsUnique();
        builder.HasIndex(x => new { x.ChannelId, x.CreatedAt }).IsDescending(false, true);
        builder.HasIndex(x => x.ExerciseId);
        builder.HasIndex("SearchVector").HasMethod("gin");
        builder.HasOne(x => x.Channel).WithMany().HasForeignKey(x => x.ChannelId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class StructuredReportConfiguration : IEntityTypeConfiguration<StructuredReport>
{
    public void Configure(EntityTypeBuilder<StructuredReport> builder)
    {
        builder.ToTable("reports", t =>
            t.HasCheckConstraint("ck_reports_completeness_bounds", "completeness_score >= 0 AND completeness_score <= 100"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ReportType).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(x => x.Title).HasMaxLength(255).IsRequired();
        builder.Property(x => x.StructuredDataJson).HasColumnType("jsonb").IsRequired();
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.HasIndex(x => new { x.ExerciseId, x.ReportType, x.Status });
        builder.HasIndex(x => x.StructuredDataJson).HasMethod("gin");
        builder.HasOne(x => x.Exercise).WithMany().HasForeignKey(x => x.ExerciseId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class AttachmentConfiguration : IEntityTypeConfiguration<Attachment>
{
    public void Configure(EntityTypeBuilder<Attachment> builder)
    {
        builder.ToTable("attachments", t =>
            t.HasCheckConstraint("ck_attachments_size_positive", "size_bytes > 0"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.OriginalFilename).HasMaxLength(255).IsRequired();
        builder.Property(x => x.MimeType).HasMaxLength(128).IsRequired();
        builder.Property(x => x.Sha256).HasMaxLength(64).IsRequired();
        builder.HasIndex(x => x.StorageKey).IsUnique();
        builder.HasIndex(x => x.ExerciseId);
    }
}
