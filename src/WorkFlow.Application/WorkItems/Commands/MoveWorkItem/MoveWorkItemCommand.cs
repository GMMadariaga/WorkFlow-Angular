using MediatR;
using WorkFlow.Domain.Enums;
using WorkFlow.Domain.Interfaces;

namespace WorkFlow.Application.WorkItems.Commands.MoveWorkItem;

public record MoveWorkItemCommand(Guid Id, WorkItemStatus NewStatus) : IRequest;

public sealed class MoveWorkItemCommandHandler(
    IWorkItemRepository workItemRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<MoveWorkItemCommand>
{
    public async Task Handle(MoveWorkItemCommand request, CancellationToken cancellationToken)
    {
        var workItem = await workItemRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Work item {request.Id} not found.");

        // Domain rule is enforced inside MoveTo()
        workItem.MoveTo(request.NewStatus);

        await workItemRepository.UpdateAsync(workItem, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
