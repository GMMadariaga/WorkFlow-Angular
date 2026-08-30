using MediatR;
using WorkFlow.Domain.Interfaces;

namespace WorkFlow.Application.WorkItems.Commands.AssignWorkItem;

public record AssignWorkItemCommand(Guid Id, Guid? AssigneeId) : IRequest;

public sealed class AssignWorkItemCommandHandler(
    IWorkItemRepository workItemRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AssignWorkItemCommand>
{
    public async Task Handle(AssignWorkItemCommand request, CancellationToken cancellationToken)
    {
        var workItem = await workItemRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Work item {request.Id} not found.");

        if (request.AssigneeId.HasValue)
            workItem.Assign(request.AssigneeId.Value);
        else
            workItem.Unassign();

        await workItemRepository.UpdateAsync(workItem, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
