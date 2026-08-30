using FluentValidation;
using MediatR;

namespace WorkFlow.Application.Projects.Commands.UpdateProject;

public record UpdateProjectCommand(Guid Id, string Name, string? Description) : IRequest;

public sealed class UpdateProjectCommandHandler(
    WorkFlow.Domain.Interfaces.IProjectRepository projectRepository,
    WorkFlow.Domain.Interfaces.IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateProjectCommand>
{
    public async Task Handle(UpdateProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await projectRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Project {request.Id} not found.");

        project.Update(request.Name, request.Description);

        await projectRepository.UpdateAsync(project, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

public sealed class UpdateProjectCommandValidator : FluentValidation.AbstractValidator<UpdateProjectCommand>
{
    public UpdateProjectCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Description).MaximumLength(500).When(x => x.Description is not null);
    }
}
