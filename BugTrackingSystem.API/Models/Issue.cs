using BugTrackingSystem.API.Enums;

namespace BugTrackingSystem.API.Models
{
    public class Issue
    {
        public Guid Id { get; set; }

        public Guid ProjectId { get; set; }

        public string Title { get; set; } = "";

        public string Description { get; set; } = "";

        public IssueStatus Status { get; set; } = IssueStatus.Open;

        public IssuePriority Priority { get; set; } = IssuePriority.Medium;

        public Guid? ReporterId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public Project Project { get; set; } = null!;

        public User? Reporter { get; set; }

        public ICollection<IssueAssignee> Assignees { get; set; } = [];

        public ICollection<Comment> Comments { get; set; } = [];

        public ICollection<IssueHistory> History { get; set; } = [];

        public ICollection<IssueLabel> IssueLabels { get; set; } = [];
    }
}
