using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;
using TaskManagement.Api.Models.DTOs;
using TaskManagement.Api.Models.Entities;

namespace TaskManagement.Api.Services;

public class EfTaskItemService : ITaskItemService
{
    private readonly AppDbContext _context;
    public EfTaskItemService(AppDbContext context)
    {
        _context = context;
    }

    private static TaskItemResponse ToResponse(TaskItem taskItem)
    {
        return new TaskItemResponse
        {
            Id = taskItem.Id,
            Title = taskItem.Title,
            Description = taskItem.Description,
            Status = taskItem.Status,
            Priority = taskItem.Priority,
            DueDate = taskItem.DueDate,
            AssigneeId = taskItem.AssigneeId,
            ProjectId = taskItem.ProjectId,
            CreatedAt = taskItem.CreatedAt,
            UpdatedAt = taskItem.UpdatedAt
        };
    }

    public async Task<IReadOnlyList<TaskItemResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var taskItems = await _context.TaskItems
            .AsNoTracking()
            .OrderBy(t => t.Id)
            .ToListAsync(cancellationToken);

        return taskItems.Select(t => ToResponse(t)).ToList();
    }

    public async Task<TaskItemResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var taskItem = await _context.TaskItems
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (taskItem is null)
        {
            return null;
        }

        return ToResponse(taskItem);
    }

    public async Task<TaskItemResponse> CreateAsync(CreateTaskItemRequest request, CancellationToken cancellationToken = default)
    {
        var taskItem = new TaskItem
        {
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            DueDate = request.DueDate,
            ProjectId = request.ProjectId,
            AssigneeId = request.AssigneeId,
            CreatedAt = DateTime.UtcNow
        };

        _context.TaskItems.Add(taskItem);
        await _context.SaveChangesAsync(cancellationToken);

        return ToResponse(taskItem);
    }

    public async Task<TaskItemResponse?> UpdateAsync(int id, UpdateTaskItemRequest request, CancellationToken cancellationToken = default)
    {
        var taskItem = await _context.TaskItems.FindAsync([id], cancellationToken);

        if (taskItem is null)
        {
            return null;
        }

        taskItem.Title = request.Title;
        taskItem.Description = request.Description;
        taskItem.Status = request.Status!.Value;
        taskItem.Priority = request.Priority!.Value;
        taskItem.DueDate = request.DueDate;
        taskItem.AssigneeId = request.AssigneeId;
        taskItem.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return ToResponse(taskItem);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var taskItem = await _context.TaskItems.FindAsync([id], cancellationToken);
        if (taskItem is null)
        {
            return false;
        }

        _context.TaskItems.Remove(taskItem);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}