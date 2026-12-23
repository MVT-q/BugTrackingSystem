using BugTrackingSystem.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BugTrackingSystem.API.Configurations
{
    public class IssueLabelConfiguration : IEntityTypeConfiguration<IssueLabel>
    {
        public void Configure(EntityTypeBuilder<IssueLabel> builder)
        {
            builder.ToTable("IssueLabels");

            builder.HasKey(il => new { il.IssueId, il.LabelId });

            builder.Property(il => il.ProjectId)
                .IsRequired();

            builder.Property(il => il.IssueId)
                .IsRequired();

            builder.Property(il => il.LabelId)
                .IsRequired();

            builder.HasOne(il => il.Issue)
                .WithMany(i => i.IssueLabels)
                .HasForeignKey(il => new { il.ProjectId, il.IssueId })
                .HasPrincipalKey(i => new { i.ProjectId, i.Id })
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(il => il.Label)
                .WithMany(l => l.IssueLabels)
                .HasForeignKey(il => new { il.ProjectId, il.LabelId })
                .HasPrincipalKey(l => new { l.ProjectId, l.Id })
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
