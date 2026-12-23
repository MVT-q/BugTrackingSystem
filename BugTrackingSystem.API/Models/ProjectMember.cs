using BugTrackingSystem.API.Enums;

namespace BugTrackingSystem.API.Models
{
    public class ProjectMember
    {
        public Guid ProjectId { get; set; }

        public Guid UserId { get; set; }

        public ProjectMemberRole Role { get; set; } = ProjectMemberRole.Member;

        public DateTime JoinedAt { get; set; }

        public Project Project { get; set; } = null!;

        public User User { get; set; } = null!;

        public ICollection<IssueAssignee> IssueAssignments { get; set; } = [];
    }
}
