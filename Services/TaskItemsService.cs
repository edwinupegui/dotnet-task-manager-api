namespace TaskManagement.Api.Services;

public class TaskItemsService : ITaskItemsService
{
    private readonly AppDbContext _context;
    private readonly ILogger<TaskItemsService> _logger;

    public TaskItemsService(AppDbContext context, ILogger<TaskItemsService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<TaskItem>> CreateAsync(TaskItem taskItem, CancellationToken ct = default)
    {
        try
        {
            _context.TaskItems.Add(taskItem);
            await _context.SaveChangesAsync(ct);
            return Result<TaskItem>.Success(taskItem);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating task item");
            return Result<TaskItem>.Failure("An error occurred while creating the task item.");
        }
    }

    public async Task<IEnumerable<TaskItem>> GetAllAsync(CancellationToken ct = default)
    {
        return await _context.TaskItems
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task<TaskItem?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.TaskItems
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public async Task<Result<TaskItem>> UpdateAsync(int id, TaskItem taskItem, CancellationToken ct = default)
    {
        var existingTaskItem = await _context.TaskItems.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (existingTaskItem is null)
        {
            return Result<TaskItem>.Failure("Task item not found.", "NOT_FOUND");
        }

        existingTaskItem.Title = taskItem.Title;
        existingTaskItem.IsCompleted = taskItem.IsCompleted;
        existingTaskItem.UserId = taskItem.UserId;

        try
        {
            await _context.SaveChangesAsync(ct);
            return Result<TaskItem>.Success(existingTaskItem);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating task item {Id}", id);
            return Result<TaskItem>.Failure("An error occurred while updating the task item.");
        }
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        var taskItem = await _context.TaskItems.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (taskItem is null)
        {
            return Result.Failure("Task item not found.", "NOT_FOUND");
        }

        try
        {
            _context.TaskItems.Remove(taskItem);
            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting task item {Id}", id);
            return Result.Failure("An error occurred while deleting the task item.");
        }
    }
}
