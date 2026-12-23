namespace BugTrackingSystem.API.Models
{
    public class Label
    {
        public Guid Id { get; set; }

        public Guid ProjectId { get; set; }

        public string Name { get; set; } = "";

        public string Color { get; set; } = "";

        public Project Project { get; set; } = null!;

        public ICollection<IssueLabel> IssueLabels { get; set; } = [];
    }
}
