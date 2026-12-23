namespace BugTrackingSystem.API.Models
{
    public class IssueAssignee
    {
        public Guid ProjectId { get; set; }

        public Guid IssueId { get; set; }

        public Guid UserId { get; set; }

        public DateTime AssignedAt { get; set; }

        public Issue Issue { get; set; } = null!;

        public ProjectMember ProjectMember { get; set; } = null!;
    }
}
