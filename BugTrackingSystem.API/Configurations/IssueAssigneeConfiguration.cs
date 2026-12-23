using BugTrackingSystem.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BugTrackingSystem.API.Configurations
{
    public class IssueAssigneeConfiguration : IEntityTypeConfiguration<IssueAssignee>
    {
        public void Configure(EntityTypeBuilder<IssueAssignee> builder)
        {
            builder.ToTable("IssueAssignees");

            builder.HasKey(ia => new { ia.IssueId, ia.UserId });

            builder.Property(ia => ia.ProjectId)
                .IsRequired();

            builder.Property(ia => ia.IssueId)
                .IsRequired();

            builder.Property(ia => ia.UserId)
                .IsRequired();

            builder.Property(ia => ia.AssignedAt)
                .IsRequired()
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.HasOne(ia => ia.Issue)
                .WithMany(i => i.Assignees)
                .HasForeignKey(ia => new { ia.ProjectId, ia.IssueId })
                .HasPrincipalKey(i => new { i.ProjectId, i.Id })
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ia => ia.ProjectMember)
                .WithMany(pm => pm.IssueAssignments)
                .HasForeignKey(ia => new { ia.ProjectId, ia.UserId })
                .HasPrincipalKey(pm => new { pm.ProjectId, pm.UserId })
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
