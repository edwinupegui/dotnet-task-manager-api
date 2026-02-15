namespace TaskManagement.Api.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _context;
    private readonly ILogger<UserService> _logger;

    public UserService(AppDbContext context, ILogger<UserService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Result<User>> CreateAsync(User user, CancellationToken ct = default)
    {
        try
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync(ct);
            return Result<User>.Success(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user");
            return Result<User>.Failure("An error occurred while creating the user.");
        }
    }

    public async Task<IEnumerable<User>> GetAllAsync(CancellationToken ct = default)
    {
        return await _context.Users
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task<User?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public async Task<Result<User>> UpdateAsync(int id, User user, CancellationToken ct = default)
    {
        var existingUser = await _context.Users.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (existingUser is null)
        {
            return Result<User>.Failure("User not found.", "NOT_FOUND");
        }

        existingUser.Name = user.Name;
        existingUser.Email = user.Email;

        try
        {
            await _context.SaveChangesAsync(ct);
            return Result<User>.Success(existingUser);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user {Id}", id);
            return Result<User>.Failure("An error occurred while updating the user.");
        }
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken ct = default)
    {
        var user = await _context.Users.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (user is null)
        {
            return Result.Failure("User not found.", "NOT_FOUND");
        }

        try
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync(ct);
            return Result.Success();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user {Id}", id);
            return Result.Failure("An error occurred while deleting the user.");
        }
    }
}
