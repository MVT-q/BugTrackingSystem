using BugTrackingSystem.API.Enums;

namespace BugTrackingSystem.API.Models
{
    public class User
    {
        public Guid Id { get; set; }

        public string Nickname { get; set; } = "";

        public string Email { get; set; } = "";

        public string PasswordHash { get; set; } = "";

        public UserRole Role { get; set; } = UserRole.Client;

        public DateTime CreatedAt { get; set; }

        public ICollection<Project> Projects { get; set; } = [];

        public ICollection<ProjectMember> ProjectMemberships { get; set; } = [];

        public ICollection<Notification> SentNotifications { get; set; } = [];

        public ICollection<Notification> ReceivedNotifications { get; set; } = [];

        public Subscription? Subscription { get; set; }
    }
}
