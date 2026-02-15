namespace TaskManagement.Api.Services;

public interface ITaskItemsService
{
    Task<IEnumerable<TaskItem>> GetAllAsync(CancellationToken ct = default);
    Task<TaskItem?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Result<TaskItem>> CreateAsync(TaskItem taskItem, CancellationToken ct = default);
    Task<Result<TaskItem>> UpdateAsync(int id, TaskItem taskItem, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}
