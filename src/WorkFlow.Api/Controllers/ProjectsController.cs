using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkFlow.Application.Projects.Commands.ArchiveProject;
using WorkFlow.Application.Projects.Commands.CreateProject;
using WorkFlow.Application.Projects.Commands.UpdateProject;
using WorkFlow.Application.Projects.DTOs;
using WorkFlow.Application.Projects.Queries.GetProject;
using WorkFlow.Application.Projects.Queries.GetProjects;

namespace WorkFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectsController(IMediator mediator) : ControllerBase
{
    private Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException());

    /// <summary>
    /// Gets all projects the current user is a member of.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ProjectSummaryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProjects(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetProjectsQuery(CurrentUserId), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Gets a specific project by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ProjectDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProject(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetProjectQuery(id), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Creates a new project.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(CreateProjectResult), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateProject(
        [FromBody] CreateProjectRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateProjectCommand(request.Name, request.Description, CurrentUserId);
        var result = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetProject), new { id = result.Id }, result);
    }

    /// <summary>
    /// Updates project name and description.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateProject(
        Guid id,
        [FromBody] UpdateProjectRequest request,
        CancellationToken cancellationToken)
    {
        await mediator.Send(new UpdateProjectCommand(id, request.Name, request.Description), cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Archives a project.
    /// </summary>
    [HttpPatch("{id:guid}/archive")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ArchiveProject(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new ArchiveProjectCommand(id), cancellationToken);
        return NoContent();
    }
}

// Request models (separate from commands to avoid coupling HTTP model to application layer)
public record CreateProjectRequest(string Name, string? Description);
public record UpdateProjectRequest(string Name, string? Description);
