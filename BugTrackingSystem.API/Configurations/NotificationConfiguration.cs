using BugTrackingSystem.API.Enums;
using BugTrackingSystem.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BugTrackingSystem.API.Configurations
{
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.ToTable("Notifications", table =>
            {
                table.HasCheckConstraint(
                    "CK_Notifications_Status_RespondedAt",
                    """
                    ("Status" = 'Pending' AND "RespondedAt" IS NULL)
                    OR
                    ("Status" IN ('Accepted', 'Declined') AND "RespondedAt" IS NOT NULL)
                    """);

                table.HasCheckConstraint(
                    "CK_Notifications_Type",
                    "\"Type\" IN ('ProjectInvitation')");

                table.HasCheckConstraint(
                    "CK_Notifications_Status",
                    "\"Status\" IN ('Pending', 'Accepted', 'Declined')");
            });

            builder.HasKey(n => n.Id);

            builder.Property(n => n.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            builder.Property(n => n.SenderId)
                .IsRequired(false);

            builder.Property(n => n.RecipientId)
                .IsRequired();

            builder.Property(n => n.ProjectId)
                .IsRequired();

            builder.Property(n => n.Type)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(30);

            builder.Property(n => n.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasDefaultValue(NotificationStatus.Pending);

            builder.Property(n => n.CreatedAt)
                .IsRequired()
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.Property(n => n.RespondedAt)
                .HasColumnType("timestamp with time zone");

            builder.HasOne(n => n.Sender)
                .WithMany(u => u.SentNotifications)
                .HasForeignKey(n => n.SenderId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.HasOne(n => n.Recipient)
                .WithMany(u => u.ReceivedNotifications)
                .HasForeignKey(n => n.RecipientId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(n => n.Project)
                .WithMany()
                .HasForeignKey(n => n.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(n => new { n.ProjectId, n.RecipientId })
                .IsUnique()
                .HasFilter("\"Status\" = 'Pending'");

            builder.HasIndex(n => new
            {
                n.RecipientId,
                n.CreatedAt
            })
            .HasDatabaseName("IX_Notifications_RecipientId_CreatedAt");
        }
    }
}
