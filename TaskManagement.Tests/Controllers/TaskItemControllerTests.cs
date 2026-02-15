using Microsoft.AspNetCore.Mvc;
using Moq;
using TaskManagement.Api.Controllers;
using TaskManagement.Api.Models;
using TaskManagement.Api.Models.Dtos;
using TaskManagement.Api.Models.Common;
using TaskManagement.Api.Services;
using Xunit;

namespace TaskManagement.Tests.Controllers;

public class TaskItemControllerTests
{
    private readonly Mock<ITaskItemsService> _mockService = new();

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenMissing()
    {
        _mockService.Setup(s => s.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((TaskItem?)null);
        var controller = new TaskItemController(_mockService.Object);

        var result = await controller.GetById(1, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task GetById_ReturnsOk_WhenFound()
    {
        var item = new TaskItem { Id = 1, Title = "Task", IsCompleted = false, UserId = 1 };
        _mockService.Setup(s => s.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(item);
        var controller = new TaskItemController(_mockService.Object);

        var result = await controller.GetById(1, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(item, ok.Value);
    }

    [Fact]
    public async Task Create_ReturnsCreatedAtAction()
    {
        var created = new TaskItem { Id = 5, Title = "Task", IsCompleted = false, UserId = 1 };
        _mockService.Setup(s => s.CreateAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<TaskItem>.Success(created));
        var controller = new TaskItemController(_mockService.Object);

        var result = await controller.Create(new TaskItemCreateDto { Title = "Task", IsCompleted = false, UserId = 1 }, CancellationToken.None);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(TaskItemController.GetById), createdResult.ActionName);
        Assert.Same(created, createdResult.Value);
    }

    [Fact]
    public async Task Update_ReturnsBadRequest_WhenNoFieldsProvided()
    {
        var controller = new TaskItemController(_mockService.Object);

        var result = await controller.Update(1, new TaskItemPatchDto(), CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("At least one field must be provided.", badRequest.Value);
    }
}
