using WorkFlow.Domain.Common;
using WorkFlow.Domain.Enums;

namespace WorkFlow.Domain.Entities;

/// <summary>
/// Join entity representing a user's membership in a project,
/// including their role within that project.
/// </summary>
public sealed class ProjectMember : Entity<Guid>
{
    private ProjectMember() { } // Required by EF Core

    private ProjectMember(Guid id, Guid projectId, Guid userId, UserRole role) : base(id)
    {
        ProjectId = projectId;
        UserId = userId;
        Role = role;
        JoinedAt = DateTime.UtcNow;
    }

    public Guid ProjectId { get; private set; }
    public Guid UserId { get; private set; }
    public UserRole Role { get; private set; }
    public DateTime JoinedAt { get; private set; }

    // Navigation properties
    public Project Project { get; private set; } = null!;
    public User User { get; private set; } = null!;

    public static ProjectMember Create(Guid projectId, Guid userId, UserRole role = UserRole.Developer)
    {
        return new ProjectMember(Guid.NewGuid(), projectId, userId, role);
    }

    public void UpdateRole(UserRole newRole)
    {
        Role = newRole;
    }
}
