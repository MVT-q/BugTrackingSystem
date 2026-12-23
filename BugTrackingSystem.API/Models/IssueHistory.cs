using BugTrackingSystem.API.Enums;

namespace BugTrackingSystem.API.Models
{
    public class IssueHistory
    {
        public Guid Id { get; set; }

        public Guid IssueId { get; set; }

        public IssueStatus OldStatus { get; set; }

        public IssueStatus NewStatus { get; set; }

        public Guid? ChangedByUserId { get; set; }

        public DateTime ChangedAt { get; set; }

        public Issue Issue { get; set; } = null!;

        public User? ChangedByUser { get; set; }
    }
}
