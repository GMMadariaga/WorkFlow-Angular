using FluentValidation;
using MediatR;
using WorkFlow.Domain.Entities;
using WorkFlow.Domain.Enums;
using WorkFlow.Domain.Interfaces;

namespace WorkFlow.Application.WorkItems.Commands.CreateWorkItem;

public record CreateWorkItemCommand(
    string Title,
    string? Description,
    Priority Priority,
    Guid ProjectId,
    Guid ReporterId,
    Guid? AssigneeId,
    DateTime? DueDate) : IRequest<Guid>;

public sealed class CreateWorkItemCommandHandler(
    IWorkItemRepository workItemRepository,
    IProjectRepository projectRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateWorkItemCommand, Guid>
{
    public async Task<Guid> Handle(CreateWorkItemCommand request, CancellationToken cancellationToken)
    {
        var projectExists = await projectRepository.ExistsAsync(request.ProjectId, cancellationToken);
        if (!projectExists)
            throw new KeyNotFoundException($"Project {request.ProjectId} not found.");

        var workItem = WorkItem.Create(
            request.Title,
            request.Description,
            request.Priority,
            request.ProjectId,
            request.ReporterId,
            request.DueDate);

        if (request.AssigneeId.HasValue)
            workItem.Assign(request.AssigneeId.Value);

        await workItemRepository.AddAsync(workItem, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return workItem.Id;
    }
}

public sealed class CreateWorkItemCommandValidator : AbstractValidator<CreateWorkItemCommand>
{
    public CreateWorkItemCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ProjectId).NotEmpty();
        RuleFor(x => x.ReporterId).NotEmpty();
        RuleFor(x => x.Description).MaximumLength(5000).When(x => x.Description is not null);
        RuleFor(x => x.DueDate)
            .GreaterThan(DateTime.UtcNow).When(x => x.DueDate.HasValue)
            .WithMessage("Due date must be in the future.");
    }
}
