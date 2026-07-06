using Moq;
using TaskManagementAPI.DTOs.Tasks;
using TaskManagementAPI.Models;
using TaskManagementAPI.Repositories;
using TaskManagementAPI.Services;

namespace TaskManagementAPI.Tests;

public class TaskServiceTests
{
    private readonly Mock<ITaskRepository> _repoMock;
    private readonly TaskService _service;

    public TaskServiceTests()
    {
        _repoMock = new Mock<ITaskRepository>();
        _service = new TaskService(_repoMock.Object);
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnTaskResponse_WhenCalled()
    {
        // Arrange
        var userId = 1;
        var request = new CreateTaskRequest(
            Title: "Write unit tests",
            Description: "Cover the service layer",
            Priority: TaskPriority.High,
            DueDate: DateTime.UtcNow.AddDays(3));

        var createdTask = new TaskItem
        {
            Id = 42,
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            DueDate = request.DueDate,
            UserId = userId,
            Status = Models.TaskStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _repoMock
            .Setup(r => r.CreateAsync(It.IsAny<TaskItem>()))
            .ReturnsAsync(createdTask);

        // Act
        var result = await _service.CreateAsync(userId, request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(42, result.Id);
        Assert.Equal("Write unit tests", result.Title);
        Assert.Equal("High", result.Priority);
        Assert.Equal("Pending", result.Status);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenTaskNotFound()
    {
        // Arrange
        _repoMock
            .Setup(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync((TaskItem?)null);

        // Act
        var result = await _service.GetByIdAsync(99, 1);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnPagedResponse_WithCorrectTotalPages()
    {
        // Arrange
        var tasks = Enumerable.Range(1, 5).Select(i => new TaskItem
        {
            Id = i,
            Title = $"Task {i}",
            UserId = 1,
            Status = Models.TaskStatus.Pending,
            Priority = TaskPriority.Medium,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        _repoMock
            .Setup(r => r.GetAllAsync(1, 1, 3, null, null))
            .ReturnsAsync((tasks.Take(3), 5));

        // Act
        var result = await _service.GetAllAsync(1, 1, 3, null, null);

        // Assert
        Assert.Equal(5, result.TotalCount);
        Assert.Equal(2, result.TotalPages);
        Assert.Equal(1, result.Page);
        Assert.Equal(3, result.PageSize);
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenTaskDoesNotExist()
    {
        // Arrange
        _repoMock
            .Setup(r => r.DeleteAsync(It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync(false);

        // Act
        var result = await _service.DeleteAsync(999, 1);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task UpdateStatusAsync_ShouldReturnNull_WhenTaskNotFound()
    {
        // Arrange
        _repoMock
            .Setup(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync((TaskItem?)null);

        var request = new UpdateTaskStatusRequest(Models.TaskStatus.Completed);

        // Act
        var result = await _service.UpdateStatusAsync(1, 1, request);

        // Assert
        Assert.Null(result);
    }
}
