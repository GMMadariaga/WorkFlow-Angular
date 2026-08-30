using MediatR;
using WorkFlow.Application.Projects.DTOs;
using WorkFlow.Domain.Interfaces;

namespace WorkFlow.Application.Projects.Queries.GetProjects;

public record GetProjectsQuery(Guid UserId) : IRequest<IReadOnlyList<ProjectSummaryDto>>;

public sealed class GetProjectsQueryHandler(IProjectRepository projectRepository)
    : IRequestHandler<GetProjectsQuery, IReadOnlyList<ProjectSummaryDto>>
{
    public async Task<IReadOnlyList<ProjectSummaryDto>> Handle(
        GetProjectsQuery request,
        CancellationToken cancellationToken)
    {
        var projects = await projectRepository.GetByMemberAsync(request.UserId, cancellationToken);

        return projects.Select(p => new ProjectSummaryDto(
            p.Id,
            p.Name,
            p.Key,
            p.Status.ToString(),
            p.WorkItems.Count,
            p.CreatedAt)).ToList();
    }
}
