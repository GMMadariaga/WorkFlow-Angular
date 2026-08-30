using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkFlow.Application.WorkItems.Commands.AssignWorkItem;
using WorkFlow.Application.WorkItems.Commands.CreateWorkItem;
using WorkFlow.Application.WorkItems.Commands.MoveWorkItem;
using WorkFlow.Application.WorkItems.DTOs;
using WorkFlow.Application.WorkItems.Queries.GetWorkItem;
using WorkFlow.Application.WorkItems.Queries.SearchWorkItems;
using WorkFlow.Domain.Enums;

namespace WorkFlow.Api.Controllers;

[ApiController]
[Route("api/projects/{projectId:guid}/workitems")]
[Authorize]
public class WorkItemsController(IMediator mediator) : ControllerBase
{
    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException());

    /// <summary>
    /// Searches/lists work items within a project, with optional filters.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<WorkItemSummaryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchWorkItems(
        Guid projectId,
        [FromQuery] string? search,
        [FromQuery] WorkItemStatus? status,
        [FromQuery] Priority? priority,
        [FromQuery] Guid? assigneeId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new SearchWorkItemsQuery(projectId, search, status, priority, assigneeId),
            cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Gets a single work item by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(WorkItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetWorkItem(Guid projectId, Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetWorkItemQuery(id), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Creates a new work item in the project.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateWorkItem(
        Guid projectId,
        [FromBody] CreateWorkItemRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateWorkItemCommand(
            request.Title,
            request.Description,
            request.Priority,
            projectId,
            CurrentUserId,
            request.AssigneeId,
            request.DueDate);

        var id = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetWorkItem), new { projectId, id }, id);
    }

    /// <summary>
    /// Moves a work item to a new status (Kanban column transition).
    /// </summary>
    [HttpPatch("{id:guid}/move")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MoveWorkItem(
        Guid projectId,
        Guid id,
        [FromBody] MoveWorkItemRequest request,
        CancellationToken cancellationToken)
    {
        await mediator.Send(new MoveWorkItemCommand(id, request.NewStatus), cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Assigns or unassigns a work item.
    /// </summary>
    [HttpPatch("{id:guid}/assign")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> AssignWorkItem(
        Guid projectId,
        Guid id,
        [FromBody] AssignWorkItemRequest request,
        CancellationToken cancellationToken)
    {
        await mediator.Send(new AssignWorkItemCommand(id, request.AssigneeId), cancellationToken);
        return NoContent();
    }
}

public record CreateWorkItemRequest(
    string Title,
    string? Description,
    Priority Priority,
    Guid? AssigneeId,
    DateTime? DueDate);

public record MoveWorkItemRequest(WorkItemStatus NewStatus);
public record AssignWorkItemRequest(Guid? AssigneeId);
