using BugTrackingSystem.API.Enums;
using BugTrackingSystem.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BugTrackingSystem.API.Configurations
{
    public class ProjectMemberConfiguration : IEntityTypeConfiguration<ProjectMember>
    {
        public void Configure(EntityTypeBuilder<ProjectMember> builder)
        {
            builder.ToTable("ProjectMembers", table =>
            {
                table.HasCheckConstraint(
                    "CK_ProjectMembers_Role",
                    "\"Role\" IN ('Owner', 'Manager', 'Member')");
            });

            builder.HasKey(pm => new { pm.ProjectId, pm.UserId });

            builder.Property(pm => pm.ProjectId)
                .IsRequired();

            builder.Property(pm => pm.UserId)
                .IsRequired();

            builder.Property(pm => pm.Role)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasDefaultValue(ProjectMemberRole.Member)
                .HasSentinel((ProjectMemberRole)(-1));

            builder.Property(pm => pm.JoinedAt)
                .IsRequired()
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.HasOne(pm => pm.Project)
                .WithMany(p => p.Members)
                .HasForeignKey(pm => pm.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(pm => pm.User)
                .WithMany(u => u.ProjectMemberships)
                .HasForeignKey(pm => pm.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(pm => pm.ProjectId)
                .IsUnique()
                .HasFilter("\"Role\" = 'Owner'");
        }
    }
}
