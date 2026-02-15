using Microsoft.AspNetCore.Mvc;
using Moq;
using TaskManagement.Api.Controllers;
using TaskManagement.Api.Models;
using TaskManagement.Api.Models.Dtos;
using TaskManagement.Api.Models.Common;
using TaskManagement.Api.Services;
using Xunit;

namespace TaskManagement.Tests.Controllers;

public class UserControllerTests
{
    private readonly Mock<IUserService> _mockService = new();

    [Fact]
    public async Task GetById_ReturnsNotFound_WhenMissing()
    {
        _mockService.Setup(s => s.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);
        var controller = new UserController(_mockService.Object);

        var result = await controller.GetById(1, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task GetById_ReturnsOk_WhenFound()
    {
        var user = new User { Id = 1, Name = "Ana", Email = "ana@example.com" };
        _mockService.Setup(s => s.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        var controller = new UserController(_mockService.Object);

        var result = await controller.GetById(1, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(user, ok.Value);
    }

    [Fact]
    public async Task Create_ReturnsCreatedAtAction()
    {
        var created = new User { Id = 7, Name = "Ana", Email = "ana@example.com" };
        _mockService.Setup(s => s.CreateAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<User>.Success(created));
        var controller = new UserController(_mockService.Object);

        var result = await controller.Create(new UserCreateDto { Name = "Ana", Email = "ana@example.com" }, CancellationToken.None);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(UserController.GetById), createdResult.ActionName);
        Assert.Same(created, createdResult.Value);
    }
}
