using WorkFlow.Domain.Common;
using WorkFlow.Domain.Enums;
using WorkFlow.Domain.Exceptions;

namespace WorkFlow.Domain.Entities;

public sealed class WorkItem : AuditableEntity<Guid>
{
    private WorkItem() { } // Required by EF Core

    private WorkItem(
        Guid id,
        string title,
        string? description,
        Priority priority,
        Guid projectId,
        Guid reporterId) : base(id)
    {
        Title = title;
        Description = description;
        Priority = priority;
        ProjectId = projectId;
        ReporterId = reporterId;
        Status = WorkItemStatus.Backlog;
    }

    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public WorkItemStatus Status { get; private set; }
    public Priority Priority { get; private set; }
    public DateTime? DueDate { get; private set; }
    public Guid ProjectId { get; private set; }
    public Guid ReporterId { get; private set; }
    public Guid? AssigneeId { get; private set; }
    public int Order { get; private set; }

    // Navigation properties
    public Project Project { get; private set; } = null!;
    public User Reporter { get; private set; } = null!;
    public User? Assignee { get; private set; }
    public ICollection<Comment> Comments { get; private set; } = [];

    // --- Factory ---

    public static WorkItem Create(
        string title,
        string? description,
        Priority priority,
        Guid projectId,
        Guid reporterId,
        DateTime? dueDate = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Work item title cannot be empty.");

        if (title.Length > 200)
            throw new DomainException("Title cannot exceed 200 characters.");

        var item = new WorkItem(Guid.NewGuid(), title, description, priority, projectId, reporterId);
        item.DueDate = dueDate;
        return item;
    }

    // --- Domain Behavior ---

    /// <summary>
    /// Transitions the work item to a new status.
    /// Rule: Done items cannot be moved backwards.
    /// </summary>
    public void MoveTo(WorkItemStatus newStatus)
    {
        if (Status == WorkItemStatus.Done && newStatus != WorkItemStatus.Done)
            throw new DomainException(
                "Completed items cannot be moved to a previous state. Reopen it first.");

        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Assign(Guid assigneeId)
    {
        AssigneeId = assigneeId;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Unassign()
    {
        AssigneeId = null;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Update(string title, string? description, Priority priority, DateTime? dueDate)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Work item title cannot be empty.");

        Title = title;
        Description = description;
        Priority = priority;
        DueDate = dueDate;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reopen()
    {
        if (Status != WorkItemStatus.Done)
            throw new DomainException("Only completed items can be reopened.");

        Status = WorkItemStatus.Backlog;
        UpdatedAt = DateTime.UtcNow;
    }
}
