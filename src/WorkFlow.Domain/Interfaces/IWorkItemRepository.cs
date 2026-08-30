using WorkFlow.Domain.Entities;
using WorkFlow.Domain.Enums;

namespace WorkFlow.Domain.Interfaces;

public interface IWorkItemRepository
{
    Task<WorkItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WorkItem>> GetByProjectAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WorkItem>> GetByAssigneeAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WorkItem>> SearchAsync(
        Guid projectId,
        string? searchTerm,
        WorkItemStatus? status,
        Priority? priority,
        Guid? assigneeId,
        CancellationToken cancellationToken = default);
    Task AddAsync(WorkItem workItem, CancellationToken cancellationToken = default);
    Task UpdateAsync(WorkItem workItem, CancellationToken cancellationToken = default);
    Task DeleteAsync(WorkItem workItem, CancellationToken cancellationToken = default);
}
