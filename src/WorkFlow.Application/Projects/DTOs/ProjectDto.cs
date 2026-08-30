namespace WorkFlow.Application.Projects.DTOs;

public record ProjectDto(
    Guid Id,
    string Name,
    string? Description,
    string Key,
    string Status,
    Guid OwnerId,
    string OwnerName,
    int MembersCount,
    int WorkItemsCount,
    DateTime CreatedAt);

public record ProjectSummaryDto(
    Guid Id,
    string Name,
    string Key,
    string Status,
    int WorkItemsCount,
    DateTime CreatedAt);
