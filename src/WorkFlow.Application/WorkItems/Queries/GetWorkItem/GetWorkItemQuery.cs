using MediatR;
using WorkFlow.Application.WorkItems.DTOs;
using WorkFlow.Domain.Interfaces;

namespace WorkFlow.Application.WorkItems.Queries.GetWorkItem;

public record GetWorkItemQuery(Guid Id) : IRequest<WorkItemDto>;

public sealed class GetWorkItemQueryHandler(IWorkItemRepository workItemRepository)
    : IRequestHandler<GetWorkItemQuery, WorkItemDto>
{
    public async Task<WorkItemDto> Handle(GetWorkItemQuery request, CancellationToken cancellationToken)
    {
        var item = await workItemRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Work item {request.Id} not found.");

        return new WorkItemDto(
            item.Id,
            item.Title,
            item.Description,
            item.Status.ToString(),
            item.Priority.ToString(),
            item.DueDate,
            item.ProjectId,
            item.ReporterId,
            item.Reporter?.FullName ?? string.Empty,
            item.AssigneeId,
            item.Assignee?.FullName,
            item.Comments.Count,
            item.CreatedAt,
            item.UpdatedAt);
    }
}
