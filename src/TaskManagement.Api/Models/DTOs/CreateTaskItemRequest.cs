using System.ComponentModel.DataAnnotations;
using TaskManagement.Api.Models.Entities;

namespace TaskManagement.Api.Models.DTOs;

public record CreateTaskItemRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; init; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; init; }
    public DateTime? DueDate { get; init; }

    [Range(1, int.MaxValue, ErrorMessage = "ProjectId must be greater than 0.")]
    public int ProjectId { get; init; }

    [Range(1, int.MaxValue, ErrorMessage = "AssigneeId must be greater than 0.")]
    public int? AssigneeId { get; init; }

    [EnumDataType(typeof(TaskPriority))]
    public TaskPriority Priority { get; init; } = TaskPriority.Medium;
}