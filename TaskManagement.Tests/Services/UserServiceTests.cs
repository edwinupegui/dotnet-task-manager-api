using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using TaskManagement.Api.Models;
using TaskManagement.Api.Services;
using TaskManagement.Tests.Helpers;
using Xunit;

namespace TaskManagement.Tests.Services;

public class UserServiceTests
{
    private readonly Mock<ILogger<UserService>> _mockLogger = new();

    [Fact]
    public async Task CreateAsync_PersistsUser()
    {
        await using var context = DbContextHelper.CreateContext();
        var service = new UserService(context, _mockLogger.Object);

        var result = await service.CreateAsync(new User { Name = "Ana", Email = "ana@example.com" });

        Assert.True(result.IsSuccess);
        var stored = await context.Users.FirstOrDefaultAsync(u => u.Id == result.Value!.Id);
        Assert.NotNull(stored);
        Assert.Equal("Ana", stored!.Name);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsUsers()
    {
        await using var context = DbContextHelper.CreateContext();
        context.Users.AddRange(
            new User { Name = "Ana", Email = "ana@example.com" },
            new User { Name = "Luis", Email = "luis@example.com" }
        );
        await context.SaveChangesAsync();

        var service = new UserService(context, _mockLogger.Object);

        var users = (await service.GetAllAsync()).ToList();

        Assert.Equal(2, users.Count);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenMissing()
    {
        await using var context = DbContextHelper.CreateContext();
        var service = new UserService(context, _mockLogger.Object);

        var user = await service.GetByIdAsync(999);

        Assert.Null(user);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesUser_WhenExists()
    {
        await using var context = DbContextHelper.CreateContext();
        var existing = new User { Name = "Ana", Email = "ana@example.com" };
        context.Users.Add(existing);
        await context.SaveChangesAsync();

        var service = new UserService(context, _mockLogger.Object);

        var result = await service.UpdateAsync(existing.Id, new User { Name = "Ana Maria", Email = "am@example.com" });

        Assert.True(result.IsSuccess);
        Assert.Equal("Ana Maria", result.Value!.Name);
        Assert.Equal("am@example.com", result.Value.Email);
    }

    [Fact]
    public async Task DeleteAsync_RemovesUser_WhenExists()
    {
        await using var context = DbContextHelper.CreateContext();
        var user = new User { Name = "Ana", Email = "ana@example.com" };
        context.Users.Add(user);
        await context.SaveChangesAsync();

        var service = new UserService(context, _mockLogger.Object);

        var result = await service.DeleteAsync(user.Id);

        Assert.True(result.IsSuccess);
        Assert.Empty(context.Users);
    }
}
