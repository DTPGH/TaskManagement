using TaskManagement.Api.Models.Entities;

namespace TaskManagement.Api.Models.DTOs;
public record TaskItemResponse
{
    public int Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public TaskItemStatus Status { get; init; }
    public TaskPriority Priority { get; init; }
    public DateTime? DueDate { get; init; }
    public int? AssigneeId { get; init; }
    public int ProjectId { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
}