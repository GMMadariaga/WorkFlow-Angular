using MediatR;
using WorkFlow.Application.Projects.DTOs;
using WorkFlow.Domain.Interfaces;

namespace WorkFlow.Application.Projects.Queries.GetProject;

public record GetProjectQuery(Guid Id) : IRequest<ProjectDto>;

public sealed class GetProjectQueryHandler(IProjectRepository projectRepository)
    : IRequestHandler<GetProjectQuery, ProjectDto>
{
    public async Task<ProjectDto> Handle(GetProjectQuery request, CancellationToken cancellationToken)
    {
        var project = await projectRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Project {request.Id} not found.");

        return new ProjectDto(
            project.Id,
            project.Name,
            project.Description,
            project.Key,
            project.Status.ToString(),
            project.OwnerId,
            project.Owner?.FullName ?? string.Empty,
            project.Members.Count,
            project.WorkItems.Count,
            project.CreatedAt);
    }
}
