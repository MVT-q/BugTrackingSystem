using BugTrackingSystem.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BugTrackingSystem.API.Configurations
{
    public class IssueHistoryConfiguration : IEntityTypeConfiguration<IssueHistory>
    {
        public void Configure(EntityTypeBuilder<IssueHistory> builder)
        {
            builder.ToTable("IssueHistory", table =>
            {
                table.HasCheckConstraint(
                    "CK_IssueHistory_DifferentStatuses",
                    "\"OldStatus\" <> \"NewStatus\"");

                table.HasCheckConstraint(
                    "CK_IssueHistory_OldStatus",
                    "\"OldStatus\" IN ('Open', 'InProgress', 'Resolved', 'Closed')");

                table.HasCheckConstraint(
                    "CK_IssueHistory_NewStatus",
                    "\"NewStatus\" IN ('Open', 'InProgress', 'Resolved', 'Closed')");
            });

            builder.HasKey(h => h.Id);

            builder.Property(h => h.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            builder.Property(h => h.IssueId)
                .IsRequired();

            builder.Property(h => h.OldStatus)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(h => h.NewStatus)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(h => h.ChangedByUserId)
                .IsRequired(false);

            builder.Property(h => h.ChangedAt)
                .IsRequired()
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.HasOne(h => h.Issue)
                .WithMany(i => i.History)
                .HasForeignKey(h => h.IssueId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(h => h.ChangedByUser)
                .WithMany()
                .HasForeignKey(h => h.ChangedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasIndex(h => new
            {
                h.IssueId,
                h.ChangedAt
            })
            .HasDatabaseName("IX_IssueHistory_IssueId_ChangedAt");
        }
    }
}
