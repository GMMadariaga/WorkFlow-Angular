using Microsoft.EntityFrameworkCore;
using WorkFlow.Domain.Entities;
using WorkFlow.Domain.Interfaces;

namespace WorkFlow.Infrastructure.Persistence.Repositories;

public sealed class ProjectRepository(WorkFlowDbContext context) : IProjectRepository
{
    public async Task<Project?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await context.Projects
            .Include(p => p.Owner)
            .Include(p => p.Members)
            .Include(p => p.WorkItems)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Project>> GetByOwnerAsync(Guid ownerId, CancellationToken cancellationToken = default)
        => await context.Projects
            .Include(p => p.WorkItems)
            .Where(p => p.OwnerId == ownerId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Project>> GetByMemberAsync(Guid userId, CancellationToken cancellationToken = default)
        => await context.Projects
            .Include(p => p.WorkItems)
            .Where(p => p.Members.Any(m => m.UserId == userId))
            .ToListAsync(cancellationToken);

    public async Task AddAsync(Project project, CancellationToken cancellationToken = default)
        => await context.Projects.AddAsync(project, cancellationToken);

    public Task UpdateAsync(Project project, CancellationToken cancellationToken = default)
    {
        context.Projects.Update(project);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Project project, CancellationToken cancellationToken = default)
    {
        context.Projects.Remove(project);
        return Task.CompletedTask;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
        => await context.Projects.AnyAsync(p => p.Id == id, cancellationToken);
}
