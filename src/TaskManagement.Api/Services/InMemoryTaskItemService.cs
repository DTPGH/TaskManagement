using System.Collections.Concurrent;
using TaskManagement.Api.Models.DTOs;
using TaskManagement.Api.Models.Entities;

namespace TaskManagement.Api.Services;

public class InMemoryTaskItemService : ITaskItemService
{
    // In-memory storage for entities TaskItem
    private readonly ConcurrentDictionary<int, TaskItem> _taskItems = new();

    private int _lastId;

    // Constructor to initialize the service with some sample data
    public InMemoryTaskItemService()
    {
        // Sample data initialization
        SeedExampleData();
    }

    //Method seed example data
    private void SeedExampleData()
    {
        var exampleTaskItems = new List<TaskItem>
        {
            new TaskItem { Id = 1, Title = "Example Task 1", Description = "Description for Example Task 1", Status = TaskItemStatus.Todo, Priority = TaskPriority.Medium, DueDate = DateTime.UtcNow.AddDays(7), AssigneeId = 1, ProjectId = 1, CreatedAt = DateTime.UtcNow },
            new TaskItem { Id = 2, Title = "Example Task 2", Description = "Description for Example Task 2", Status = TaskItemStatus.Todo, Priority = TaskPriority.Medium, DueDate = DateTime.UtcNow.AddDays(14), AssigneeId = 2, ProjectId = 1, CreatedAt = DateTime.UtcNow },
            new TaskItem { Id = 3, Title = "Example Task 3", Description = "Description for Example Task 3", Status = TaskItemStatus.Todo, Priority = TaskPriority.Medium, DueDate = DateTime.UtcNow.AddDays(21), AssigneeId = 3, ProjectId = 2, CreatedAt = DateTime.UtcNow }
        };

        foreach (var taskItem in exampleTaskItems)
        {
            _taskItems.TryAdd(taskItem.Id, taskItem);
        }

        _lastId = exampleTaskItems.Max(t => t.Id);
    }

    // Method mapping Entity to Response DTO
    private static TaskItemResponse ToResponse(TaskItem entity)
    {
        return new TaskItemResponse
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            Status = entity.Status,
            Priority = entity.Priority,
            DueDate = entity.DueDate,
            AssigneeId = entity.AssigneeId,
            ProjectId = entity.ProjectId,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt
        };
    }

    public Task<IReadOnlyList<TaskItemResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var result = _taskItems.Values.OrderBy(t => t.Id).Select(ToResponse).ToList();
        return Task.FromResult<IReadOnlyList<TaskItemResponse>>(result);
    }

    public Task<TaskItemResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        if (_taskItems.TryGetValue(id, out var taskItem))
        {
            return Task.FromResult<TaskItemResponse?>(ToResponse(taskItem));
        }

        return Task.FromResult<TaskItemResponse?>(null);
    }

    public Task<TaskItemResponse> CreateAsync(CreateTaskItemRequest request, CancellationToken cancellationToken = default)
    {
        var newTaskItem = new TaskItem
        {
            Id = Interlocked.Increment(ref _lastId),
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            DueDate = request.DueDate,
            AssigneeId = request.AssigneeId,
            ProjectId = request.ProjectId,
            CreatedAt = DateTime.UtcNow
        };
        _taskItems.TryAdd(newTaskItem.Id, newTaskItem);
        return Task.FromResult(ToResponse(newTaskItem));
    }

    public Task<TaskItemResponse?> UpdateAsync(int id, UpdateTaskItemRequest request, CancellationToken cancellationToken = default)
    {
        if (_taskItems.TryGetValue(id, out var existingTaskItem))
        {
            existingTaskItem.Title = request.Title;
            existingTaskItem.Description = request.Description;
            existingTaskItem.Status = request.Status!.Value;
            existingTaskItem.Priority = request.Priority!.Value;
            existingTaskItem.DueDate = request.DueDate;
            existingTaskItem.AssigneeId = request.AssigneeId;

            existingTaskItem.UpdatedAt = DateTime.UtcNow;

            return Task.FromResult<TaskItemResponse?>(ToResponse(existingTaskItem));
        }

        return Task.FromResult<TaskItemResponse?>(null);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_taskItems.TryRemove(id, out _));
    }
}