namespace BugTrackingSystem.API.Models
{
    public class Comment
    {
        public Guid Id { get; set; }

        public Guid IssueId { get; set; }

        public Guid? AuthorId { get; set; }

        public string Content { get; set; } = "";

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public Issue Issue { get; set; } = null!;

        public User? Author { get; set; }
    }
}
