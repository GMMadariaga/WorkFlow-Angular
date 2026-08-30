using MediatR;
using WorkFlow.Domain.Interfaces;

namespace WorkFlow.Application.Projects.Commands.ArchiveProject;

public record ArchiveProjectCommand(Guid Id) : IRequest;

public sealed class ArchiveProjectCommandHandler(
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ArchiveProjectCommand>
{
    public async Task Handle(ArchiveProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await projectRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Project {request.Id} not found.");

        project.Archive();

        await projectRepository.UpdateAsync(project, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
