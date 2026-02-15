using Microsoft.AspNetCore.Mvc;

namespace TaskManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TaskItemController : ControllerBase
{
    private readonly ITaskItemsService _taskItemsService;

    public TaskItemController(ITaskItemsService taskItemsService)
    {
        _taskItemsService = taskItemsService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var taskItems = await _taskItemsService.GetAllAsync(ct);
        return Ok(taskItems);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var taskItem = await _taskItemsService.GetByIdAsync(id, ct);
        if (taskItem is null)
            return NotFound();

        return Ok(taskItem);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] TaskItemCreateDto taskItem, CancellationToken ct)
    {
        var result = await _taskItemsService.CreateAsync(new TaskItem
        {
            Title = taskItem.Title,
            IsCompleted = taskItem.IsCompleted ?? false,
            UserId = taskItem.UserId
        }, ct);

        if (!result.IsSuccess)
            return BadRequest(result.Error);

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Replace(int id, [FromBody] TaskItemUpdateDto taskItem, CancellationToken ct)
    {
        if (taskItem is null)
            return BadRequest();

        var result = await _taskItemsService.UpdateAsync(id, new TaskItem
        {
            Id = id,
            Title = taskItem.Title,
            IsCompleted = taskItem.IsCompleted,
            UserId = taskItem.UserId
        }, ct);

        if (!result.IsSuccess)
        {
            return result.ErrorCode == "NOT_FOUND" ? NotFound() : BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] TaskItemPatchDto update, CancellationToken ct)
    {
        if (update is null)
            return BadRequest();

        if (update.Title is null && update.IsCompleted is null && update.UserId is null)
            return BadRequest("At least one field must be provided.");

        var existingTaskItem = await _taskItemsService.GetByIdAsync(id, ct);
        if (existingTaskItem is null)
            return NotFound();

        var taskItemToUpdate = new TaskItem
        {
            Title = update.Title ?? existingTaskItem.Title,
            IsCompleted = update.IsCompleted ?? existingTaskItem.IsCompleted,
            UserId = update.UserId ?? existingTaskItem.UserId
        };

        var result = await _taskItemsService.UpdateAsync(id, taskItemToUpdate, ct);
        if (!result.IsSuccess)
        {
            return result.ErrorCode == "NOT_FOUND" ? NotFound() : BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await _taskItemsService.DeleteAsync(id, ct);
        if (!result.IsSuccess)
        {
            return result.ErrorCode == "NOT_FOUND" ? NotFound() : BadRequest(result.Error);
        }

        return NoContent();
    }
}
