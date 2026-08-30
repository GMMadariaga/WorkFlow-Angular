using Microsoft.EntityFrameworkCore;
using WorkFlow.Domain.Entities;
using WorkFlow.Domain.Enums;
using WorkFlow.Domain.Interfaces;

namespace WorkFlow.Infrastructure.Persistence.Repositories;

public sealed class WorkItemRepository(WorkFlowDbContext context) : IWorkItemRepository
{
    public async Task<WorkItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await context.WorkItems
            .Include(w => w.Reporter)
            .Include(w => w.Assignee)
            .Include(w => w.Comments)
            .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);

    public async Task<IReadOnlyList<WorkItem>> GetByProjectAsync(Guid projectId, CancellationToken cancellationToken = default)
        => await context.WorkItems
            .Include(w => w.Assignee)
            .Where(w => w.ProjectId == projectId)
            .OrderBy(w => w.Status)
            .ThenBy(w => w.Order)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<WorkItem>> GetByAssigneeAsync(Guid userId, CancellationToken cancellationToken = default)
        => await context.WorkItems
            .Include(w => w.Project)
            .Where(w => w.AssigneeId == userId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<WorkItem>> SearchAsync(
        Guid projectId,
        string? searchTerm,
        WorkItemStatus? status,
        Priority? priority,
        Guid? assigneeId,
        CancellationToken cancellationToken = default)
    {
        var query = context.WorkItems
            .Include(w => w.Assignee)
            .Where(w => w.ProjectId == projectId)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
            query = query.Where(w =>
                w.Title.Contains(searchTerm) ||
                (w.Description != null && w.Description.Contains(searchTerm)));

        if (status.HasValue)
            query = query.Where(w => w.Status == status.Value);

        if (priority.HasValue)
            query = query.Where(w => w.Priority == priority.Value);

        if (assigneeId.HasValue)
            query = query.Where(w => w.AssigneeId == assigneeId.Value);

        return await query
            .OrderBy(w => w.Status)
            .ThenBy(w => w.Priority)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(WorkItem workItem, CancellationToken cancellationToken = default)
        => await context.WorkItems.AddAsync(workItem, cancellationToken);

    public Task UpdateAsync(WorkItem workItem, CancellationToken cancellationToken = default)
    {
        context.WorkItems.Update(workItem);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(WorkItem workItem, CancellationToken cancellationToken = default)
    {
        context.WorkItems.Remove(workItem);
        return Task.CompletedTask;
    }
}
