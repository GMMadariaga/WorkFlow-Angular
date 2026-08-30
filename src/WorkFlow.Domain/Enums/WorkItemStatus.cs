namespace WorkFlow.Domain.Enums;

/// <summary>
/// Ordered workflow states. Transitions are validated in the domain.
/// </summary>
public enum WorkItemStatus
{
    Backlog = 1,
    Todo = 2,
    InProgress = 3,
    Review = 4,
    Done = 5
}
