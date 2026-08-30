using MediatR;
using WorkFlow.Application.WorkItems.DTOs;
using WorkFlow.Domain.Enums;
using WorkFlow.Domain.Interfaces;

namespace WorkFlow.Application.WorkItems.Queries.SearchWorkItems;

public record SearchWorkItemsQuery(
    Guid ProjectId,
    string? SearchTerm = null,
    WorkItemStatus? Status = null,
    Priority? Priority = null,
    Guid? AssigneeId = null) : IRequest<IReadOnlyList<WorkItemSummaryDto>>;

public sealed class SearchWorkItemsQueryHandler(IWorkItemRepository workItemRepository)
    : IRequestHandler<SearchWorkItemsQuery, IReadOnlyList<WorkItemSummaryDto>>
{
    public async Task<IReadOnlyList<WorkItemSummaryDto>> Handle(
        SearchWorkItemsQuery request,
        CancellationToken cancellationToken)
    {
        var items = await workItemRepository.SearchAsync(
            request.ProjectId,
            request.SearchTerm,
            request.Status,
            request.Priority,
            request.AssigneeId,
            cancellationToken);

        return items.Select(i => new WorkItemSummaryDto(
            i.Id,
            i.Title,
            i.Status.ToString(),
            i.Priority.ToString(),
            i.DueDate,
            i.AssigneeId,
            i.Assignee?.FullName)).ToList();
    }
}
