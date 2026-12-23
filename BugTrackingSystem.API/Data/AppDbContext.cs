using BugTrackingSystem.API.Models;
using Microsoft.EntityFrameworkCore;

namespace BugTrackingSystem.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();

        public DbSet<Subscription> Subscriptions => Set<Subscription>();

        public DbSet<Project> Projects => Set<Project>();

        public DbSet<ProjectMember> ProjectMembers => Set<ProjectMember>();

        public DbSet<Issue> Issues => Set<Issue>();

        public DbSet<IssueAssignee> IssueAssignees => Set<IssueAssignee>();

        public DbSet<Comment> Comments => Set<Comment>();

        public DbSet<IssueHistory> IssueHistory => Set<IssueHistory>();

        public DbSet<Notification> Notifications => Set<Notification>();

        public DbSet<Label> Labels => Set<Label>();

        public DbSet<IssueLabel> IssueLabels => Set<IssueLabel>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
