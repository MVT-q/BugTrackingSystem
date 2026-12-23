using BugTrackingSystem.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BugTrackingSystem.API.Configurations
{
    public class SubscriptionConfiguration : IEntityTypeConfiguration<Subscription>
    {
        public void Configure(EntityTypeBuilder<Subscription> builder)
        {
            builder.ToTable("Subscriptions", table =>
            {
                table.HasCheckConstraint(
                    "CK_Subscriptions_EndDate_After_StartDate",
                    "\"EndDate\" > \"StartDate\"");
            });

            builder.HasKey(s => s.Id);

            builder.Property(s => s.Id)
                .HasDefaultValueSql("gen_random_uuid()");

            builder.Property(s => s.UserId)
                .IsRequired();

            builder.Property(s => s.StartDate)
                .IsRequired()
                .HasColumnType("timestamp with time zone");

            builder.Property(s => s.EndDate)
                .IsRequired()
                .HasColumnType("timestamp with time zone");

            builder.Property(s => s.CancelledAt)
                .IsRequired(false)
                .HasColumnType("timestamp with time zone");

            builder.HasOne(s => s.User)
                .WithOne(u => u.Subscription)
                .HasForeignKey<Subscription>(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
