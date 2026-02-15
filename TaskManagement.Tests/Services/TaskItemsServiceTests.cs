using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using TaskManagement.Api.Models;
using TaskManagement.Api.Services;
using TaskManagement.Tests.Helpers;
using Xunit;

namespace TaskManagement.Tests.Services;

public class TaskItemsServiceTests
{
    private readonly Mock<ILogger<TaskItemsService>> _mockLogger = new();

    [Fact]
    public async Task CreateAsync_PersistsTaskItem()
    {
        await using var context = DbContextHelper.CreateContext();
        var service = new TaskItemsService(context, _mockLogger.Object);

        var result = await service.CreateAsync(new TaskItem { Title = "Task 1", IsCompleted = false, UserId = 1 });

        Assert.True(result.IsSuccess);
        var stored = await context.TaskItems.FirstOrDefaultAsync(t => t.Id == result.Value!.Id);
        Assert.NotNull(stored);
        Assert.Equal("Task 1", stored!.Title);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsTaskItems()
    {
        await using var context = DbContextHelper.CreateContext();
        context.TaskItems.AddRange(
            new TaskItem { Title = "Task 1", IsCompleted = false, UserId = 1 },
            new TaskItem { Title = "Task 2", IsCompleted = true, UserId = 1 }
        );
        await context.SaveChangesAsync();

        var service = new TaskItemsService(context, _mockLogger.Object);

        var items = (await service.GetAllAsync()).ToList();

        Assert.Equal(2, items.Count);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenMissing()
    {
        await using var context = DbContextHelper.CreateContext();
        var service = new TaskItemsService(context, _mockLogger.Object);

        var item = await service.GetByIdAsync(999);

        Assert.Null(item);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesTaskItem_WhenExists()
    {
        await using var context = DbContextHelper.CreateContext();
        var existing = new TaskItem { Title = "Task 1", IsCompleted = false, UserId = 1 };
        context.TaskItems.Add(existing);
        await context.SaveChangesAsync();

        var service = new TaskItemsService(context, _mockLogger.Object);

        var result = await service.UpdateAsync(existing.Id, new TaskItem { Title = "Task 2", IsCompleted = true, UserId = 2 });

        Assert.True(result.IsSuccess);
        Assert.Equal("Task 2", result.Value!.Title);
        Assert.True(result.Value.IsCompleted);
        Assert.Equal(2, result.Value.UserId);
    }

    [Fact]
    public async Task DeleteAsync_RemovesTaskItem_WhenExists()
    {
        await using var context = DbContextHelper.CreateContext();
        var item = new TaskItem { Title = "Task 1", IsCompleted = false, UserId = 1 };
        context.TaskItems.Add(item);
        await context.SaveChangesAsync();

        var service = new TaskItemsService(context, _mockLogger.Object);

        var result = await service.DeleteAsync(item.Id);

        Assert.True(result.IsSuccess);
        Assert.Empty(context.TaskItems);
    }
}
