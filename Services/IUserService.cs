namespace TaskManagement.Api.Services;

public interface IUserService
{
    Task<IEnumerable<User>> GetAllAsync(CancellationToken ct = default);
    Task<User?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Result<User>> CreateAsync(User user, CancellationToken ct = default);
    Task<Result<User>> UpdateAsync(int id, User user, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
}
