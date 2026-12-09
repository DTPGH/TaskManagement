using TaskManagement.Api.Models.Entities;

namespace TaskManagement.Api.Models.DTOs;

public record UpdateTaskItemRequest
{
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public TaskItemStatus Status { get; init; }
    public TaskPriority Priority { get; init; }
    public DateTime? DueDate { get; init; }
    public int? AssigneeId { get; init; }
}