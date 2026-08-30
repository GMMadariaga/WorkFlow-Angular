using MediatR;
using WorkFlow.Domain.Entities;
using WorkFlow.Domain.Interfaces;

namespace WorkFlow.Application.Projects.Commands.CreateProject;

public sealed class CreateProjectCommandHandler(
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateProjectCommand, CreateProjectResult>
{
    public async Task<CreateProjectResult> Handle(
        CreateProjectCommand request,
        CancellationToken cancellationToken)
    {
        var project = Project.Create(request.Name, request.Description, request.OwnerId);

        // The owner is automatically a member with ProjectManager role
        var ownerMembership = ProjectMember.Create(project.Id, request.OwnerId, Domain.Enums.UserRole.ProjectManager);
        project.Members.Add(ownerMembership);

        await projectRepository.AddAsync(project, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new CreateProjectResult(project.Id, project.Name, project.Key);
    }
}
