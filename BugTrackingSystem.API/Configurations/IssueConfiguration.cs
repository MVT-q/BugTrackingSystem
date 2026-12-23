using BugTrackingSystem.API.Enums;
using BugTrackingSystem.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BugTrackingSystem.API.Configurations
{
    public class IssueConfiguration : IEntityTypeConfiguration<Issue>
    {
        public void Configure(EntityTypeBuilder<Issue> builder)
        {
            builder.ToTable("Issues", table =>
            {
                table.HasCheckConstraint(
                    "CK_Issues_Status",
                    "\"Status\" IN ('Open', 'InProgress', 'Resolved', 'Closed')");

                table.HasCheckConstraint(
                    "CK_Issues_Priority",
                    "\"Priority\" IN ('Low', 'Medium', 'High')");
            });

            builder.HasKey(i => i.Id);

            builder.Property(i => i.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            builder.HasAlternateKey(i => new { i.ProjectId, i.Id });

            builder.Property(i => i.Title)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(i => i.Description)
                .IsRequired()
                .HasColumnType("text");

            builder.Property(i => i.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasDefaultValue(IssueStatus.Open);

            builder.Property(i => i.Priority)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasDefaultValue(IssuePriority.Medium)
                .HasSentinel((IssuePriority)(-1));

            builder.Property(i => i.ReporterId)
                .IsRequired(false);

            builder.Property(i => i.CreatedAt)
                .IsRequired()
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.Property(i => i.UpdatedAt)
                .HasColumnType("timestamp with time zone");

            builder.HasOne(i => i.Project)
                .WithMany(p => p.Issues)
                .HasForeignKey(i => i.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(i => i.Reporter)
                .WithMany()
                .HasForeignKey(i => i.ReporterId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(i => new
            {
                i.ProjectId,
                i.Status,
                i.CreatedAt
            })
            .HasDatabaseName("IX_Issues_ProjectId_Status_CreatedAt");
        }
    }
}
