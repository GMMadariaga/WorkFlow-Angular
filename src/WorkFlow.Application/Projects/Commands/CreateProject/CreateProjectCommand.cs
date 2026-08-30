using MediatR;

namespace WorkFlow.Application.Projects.Commands.CreateProject;

public record CreateProjectCommand(
    string Name,
    string? Description,
    Guid OwnerId) : IRequest<CreateProjectResult>;

public record CreateProjectResult(Guid Id, string Name, string Key);
