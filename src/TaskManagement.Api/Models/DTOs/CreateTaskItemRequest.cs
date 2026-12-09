using TaskManagement.Api.Models.Entities;

namespace TaskManagement.Api.Models.DTOs;

public record CreateTaskItemRequest
{
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public DateTime? DueDate { get; init; }
    public int ProjectId { get; init; }
    public int? AssigneeId { get; init; }
    public TaskPriority Priority { get; init; } = TaskPriority.Medium;
}