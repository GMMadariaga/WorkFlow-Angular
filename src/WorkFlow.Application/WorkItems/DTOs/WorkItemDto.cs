namespace WorkFlow.Application.WorkItems.DTOs;

public record WorkItemDto(
    Guid Id,
    string Title,
    string? Description,
    string Status,
    string Priority,
    DateTime? DueDate,
    Guid ProjectId,
    Guid ReporterId,
    string ReporterName,
    Guid? AssigneeId,
    string? AssigneeName,
    int CommentsCount,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record WorkItemSummaryDto(
    Guid Id,
    string Title,
    string Status,
    string Priority,
    DateTime? DueDate,
    Guid? AssigneeId,
    string? AssigneeName);
