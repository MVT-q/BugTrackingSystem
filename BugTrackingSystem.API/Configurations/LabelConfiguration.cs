using BugTrackingSystem.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BugTrackingSystem.API.Configurations
{
    public class LabelConfiguration : IEntityTypeConfiguration<Label>
    {
        public void Configure(EntityTypeBuilder<Label> builder)
        {
            builder.ToTable("Labels", table =>
            {
                table.HasCheckConstraint(
                    "CK_Labels_Color_Hex",
                    "\"Color\" ~ '^#[0-9A-Fa-f]{6}$'");
            });

            builder.HasKey(l => l.Id);

            builder.Property(l => l.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            builder.HasAlternateKey(l => new { l.ProjectId, l.Id });

            builder.Property(l => l.ProjectId)
                .IsRequired();

            builder.Property(l => l.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(l => l.Color)
                .IsRequired()
                .HasMaxLength(7);

            builder.HasOne(l => l.Project)
                .WithMany(p => p.Labels)
                .HasForeignKey(l => l.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
