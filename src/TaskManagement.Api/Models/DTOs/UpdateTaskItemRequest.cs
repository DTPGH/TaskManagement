using System.ComponentModel.DataAnnotations;
using TaskManagement.Api.Models.Entities;

namespace TaskManagement.Api.Models.DTOs;

public record UpdateTaskItemRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; init; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; init; }

    [Required]
    [EnumDataType(typeof(TaskItemStatus))]
    public TaskItemStatus? Status { get; init; }

    [Required]
    [EnumDataType(typeof(TaskPriority))]
    public TaskPriority? Priority { get; init; }
    public DateTime? DueDate { get; init; }

    [Range(1, int.MaxValue, ErrorMessage = "AssigneeId must be greater than 0.")]
    public int? AssigneeId { get; init; }
}