using WorkFlow.Domain.Common;
using WorkFlow.Domain.Exceptions;

namespace WorkFlow.Domain.Entities;

public sealed class Comment : AuditableEntity<Guid>
{
    private Comment() { } // Required by EF Core

    private Comment(Guid id, string content, Guid workItemId, Guid authorId) : base(id)
    {
        Content = content;
        WorkItemId = workItemId;
        AuthorId = authorId;
    }

    public string Content { get; private set; } = string.Empty;
    public Guid WorkItemId { get; private set; }
    public Guid AuthorId { get; private set; }

    // Navigation properties
    public WorkItem WorkItem { get; private set; } = null!;
    public User Author { get; private set; } = null!;

    public static Comment Create(string content, Guid workItemId, Guid authorId)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new DomainException("Comment content cannot be empty.");

        if (content.Length > 2000)
            throw new DomainException("Comment cannot exceed 2000 characters.");

        return new Comment(Guid.NewGuid(), content, workItemId, authorId);
    }

    public void Edit(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            throw new DomainException("Comment content cannot be empty.");

        Content = content;
        UpdatedAt = DateTime.UtcNow;
    }
}
