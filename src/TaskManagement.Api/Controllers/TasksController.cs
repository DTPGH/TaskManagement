using Microsoft.AspNetCore.Mvc;
using TaskManagement.Api.Models.DTOs;
using TaskManagement.Api.Services;

namespace TaskManagement.Api.Controllers;

[Route("api/tasks")]
[ApiController]
public class TasksController : ControllerBase
{
    private readonly ITaskItemService _taskItemService;

    public TasksController(ITaskItemService taskItemService)
    {
        _taskItemService = taskItemService;
    }

    // GET: api/tasks
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TaskItemResponse>>> GetTaskItems(CancellationToken cancellationToken)
    {
        var taskItems = await _taskItemService.GetAllAsync(cancellationToken);
        return Ok(taskItems);
    }

    // GET: api/tasks/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TaskItemResponse>> GetTaskItem(int id, CancellationToken cancellationToken)
    {
        var taskItem = await _taskItemService.GetByIdAsync(id, cancellationToken);
        if (taskItem is null)
        {
            return NotFound();
        }
        return Ok(taskItem);
    }

    // POST: api/tasks
    [HttpPost]
    public async Task<ActionResult<TaskItemResponse>> CreateTaskItem(CreateTaskItemRequest request, CancellationToken cancellationToken)
    {
        var createdTaskItem = await _taskItemService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetTaskItem), new { id = createdTaskItem.Id }, createdTaskItem);
    }

    // PUT: api/tasks/1
    [HttpPut("{id:int}")]
    public async Task<ActionResult<TaskItemResponse>> UpdateTaskItem(int id, UpdateTaskItemRequest request, CancellationToken cancellationToken)
    {
        var updatedTaskItem = await _taskItemService.UpdateAsync(id, request, cancellationToken);
        if (updatedTaskItem is null)
        {
            return NotFound();
        }
        return Ok(updatedTaskItem);
    }

    // DELETE: api/tasks/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTaskItem(int id, CancellationToken cancellationToken)
    {
        var deleted = await _taskItemService.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
    }
}

