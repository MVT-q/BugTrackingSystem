using BugTrackingSystem.API.Enums;

namespace BugTrackingSystem.API.Models
{
    public class Notification
    {
        public Guid Id { get; set; }

        public Guid? SenderId { get; set; }

        public Guid RecipientId { get; set; }

        public Guid ProjectId { get; set; }

        public NotificationType Type { get; set; } = NotificationType.ProjectInvitation;

        public NotificationStatus Status { get; set; } = NotificationStatus.Pending;

        public DateTime CreatedAt { get; set; }

        public DateTime? RespondedAt { get; set; }

        public User? Sender { get; set; }

        public User Recipient { get; set; } = null!;

        public Project Project { get; set; } = null!;
    }
}
