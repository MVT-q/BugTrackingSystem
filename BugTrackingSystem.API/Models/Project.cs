using BugTrackingSystem.API.Enums;

namespace BugTrackingSystem.API.Models
{
    public class Project
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = "";

        public string Description { get; set; } = "";

        public string? RepositoryUrl { get; set; }

        public Guid OwnerId { get; set; }

        public ProjectStatus Status { get; set; } = ProjectStatus.Active;

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public User Owner { get; set; } = null!;

        public ICollection<ProjectMember> Members { get; set; } = [];

        public ICollection<Issue> Issues { get; set; } = [];

        public ICollection<Label> Labels { get; set; } = [];
    }
}
