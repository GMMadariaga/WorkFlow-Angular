using WorkFlow.Domain.Common;
using WorkFlow.Domain.Enums;
using WorkFlow.Domain.Exceptions;

namespace WorkFlow.Domain.Entities;

public sealed class User : AuditableEntity<Guid>
{
    private User() { } // Required by EF Core

    private User(
        Guid id,
        string firstName,
        string lastName,
        string email,
        string passwordHash,
        UserRole role) : base(id)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PasswordHash = passwordHash;
        Role = role;
        IsActive = true;
    }

    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public UserRole Role { get; private set; }
    public bool IsActive { get; private set; }

    public string FullName => $"{FirstName} {LastName}";

    // Navigation properties
    public ICollection<ProjectMember> ProjectMemberships { get; private set; } = [];

    public static User Create(
        string firstName,
        string lastName,
        string email,
        string passwordHash,
        UserRole role = UserRole.Developer)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new DomainException("Email cannot be empty.");

        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            throw new DomainException("Name cannot be empty.");

        return new User(Guid.NewGuid(), firstName, lastName, email.ToLower(), passwordHash, role);
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void UpdateProfile(string firstName, string lastName)
    {
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            throw new DomainException("Name cannot be empty.");

        FirstName = firstName;
        LastName = lastName;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ChangeRole(UserRole newRole)
    {
        Role = newRole;
        UpdatedAt = DateTime.UtcNow;
    }
}
