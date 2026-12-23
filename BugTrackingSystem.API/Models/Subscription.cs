namespace BugTrackingSystem.API.Models
{
    public class Subscription
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public DateTime? CancelledAt { get; set; }

        public User User { get; set; } = null!;
    }
}
