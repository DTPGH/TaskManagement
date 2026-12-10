using TaskManagement.Api.Models.DTOs;
namespace TaskManagement.Api.Services;
public interface ITaskItemService
{
    Task<IReadOnlyList<TaskItemResponse>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TaskItemResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<TaskItemResponse> CreateAsync(CreateTaskItemRequest request, CancellationToken cancellationToken = default);
    Task<TaskItemResponse?> UpdateAsync(int id, UpdateTaskItemRequest request, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}