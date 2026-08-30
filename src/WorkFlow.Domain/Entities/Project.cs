using WorkFlow.Domain.Common;
using WorkFlow.Domain.Enums;
using WorkFlow.Domain.Exceptions;

namespace WorkFlow.Domain.Entities;

public sealed class Project : AuditableEntity<Guid>
{
    private Project() { } // Required by EF Core

    private Project(
        Guid id,
        string name,
        string? description,
        Guid ownerId) : base(id)
    {
        Name = name;
        Description = description;
        OwnerId = ownerId;
        Status = ProjectStatus.Active;
        Key = GenerateKey(name);
    }

    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public string Key { get; private set; } = string.Empty; // e.g. "WF"
    public ProjectStatus Status { get; private set; }
    public Guid OwnerId { get; private set; }

    // Navigation properties
    public User Owner { get; private set; } = null!;
    public ICollection<WorkItem> WorkItems { get; private set; } = [];
    public ICollection<ProjectMember> Members { get; private set; } = [];

    // --- Factory ---

    public static Project Create(string name, string? description, Guid ownerId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Project name cannot be empty.");

        if (name.Length > 100)
            throw new DomainException("Project name cannot exceed 100 characters.");

        return new Project(Guid.NewGuid(), name, description, ownerId);
    }

    // --- Domain Behavior ---

    public void Update(string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Project name cannot be empty.");

        if (Status == ProjectStatus.Archived)
            throw new DomainException("Cannot update an archived project.");

        Name = name;
        Description = description;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Archive()
    {
        if (Status == ProjectStatus.Archived)
            throw new DomainException("Project is already archived.");

        Status = ProjectStatus.Archived;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Complete()
    {
        if (Status == ProjectStatus.Archived)
            throw new DomainException("Cannot complete an archived project.");

        Status = ProjectStatus.Completed;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reactivate()
    {
        Status = ProjectStatus.Active;
        UpdatedAt = DateTime.UtcNow;
    }

    // --- Helpers ---

    private static string GenerateKey(string name)
    {
        // Take first 2-4 uppercase letters from name words
        var words = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var key = words.Length >= 2
            ? string.Concat(words.Take(2).Select(w => char.ToUpper(w[0])))
            : name[..Math.Min(3, name.Length)].ToUpper();

        return key;
    }
}
