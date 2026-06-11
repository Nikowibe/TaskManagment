using AutoMapper;
using FluentAssertions;
using Moq;
using TaskManagement.API.Services;
using TaskManagement.Core.DTOs;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Exceptions;
using TaskManagement.Core.Interfaces;
using TaskManagement.Tests.Helpers;
using Xunit;
using TaskStatus = TaskManagement.Core.Entities.TaskStatus;

namespace TaskManagement.Tests.Services;

public class TaskItemServiceTests
{
    private readonly Mock<ITaskItemRepository> _taskRepoMock = new();
    private readonly Mock<IProjectRepository> _projectRepoMock = new();
    private readonly Mock<IUserRepository> _userRepoMock = new();
    private readonly IMapper _mapper = TestHelpers.CreateMapper();

    private TaskItemService CreateService() =>
        new(_taskRepoMock.Object, _projectRepoMock.Object, _userRepoMock.Object, _mapper);

    private static TaskItem SampleTask(int id = 1) => new()
    {
        Id = id,
        Title = "Sample Task",
        Description = "Desc",
        Status = TaskStatus.Todo,
        ProjectId = 1,
        Project = new Project { Id = 1, Name = "Test Project", Tasks = new List<TaskItem>() },
        AssignedUserId = 1,
        AssignedUser = new User { Id = 1, FirstName = "G", LastName = "B", Email = "g@b.com" },
        Comments = new List<Comment>(),
        CreatedAt = DateTime.UtcNow
    };

    // ── GetById ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetByIdAsync_ExistingTask_ReturnsTaskItemDto()
    {
        _taskRepoMock.Setup(r => r.GetByIdWithDetailsAsync(1)).ReturnsAsync(SampleTask());

        var result = await CreateService().GetByIdAsync(1);

        result.Should().NotBeNull();
        result!.Title.Should().Be("Sample Task");
        result.ProjectName.Should().Be("Test Project");
        result.AssignedUserName.Should().Be("G B");
    }

    [Fact]
    public async Task GetByIdAsync_NonExisting_ThrowsNotFoundException()
    {
        _taskRepoMock.Setup(r => r.GetByIdWithDetailsAsync(99)).ReturnsAsync((TaskItem?)null);

        var act = async () => await CreateService().GetByIdAsync(99);

        await act.Should().ThrowAsync<NotFoundException>().WithMessage("*99*");
    }

    // ── GetAll ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAllAsync_ReturnsPagedResult()
    {
        var pagedResult = new PagedResult<TaskItem>
        {
            Items = new List<TaskItem> { SampleTask(1), SampleTask(2) },
            TotalCount = 2, PageNumber = 1, PageSize = 10
        };
        _taskRepoMock.Setup(r => r.GetPagedWithFiltersAsync(It.IsAny<TaskQueryParameters>()))
            .ReturnsAsync(pagedResult);

        var result = await CreateService().GetAllAsync(new TaskQueryParameters { PageNumber = 1, PageSize = 10 });

        result.TotalCount.Should().Be(2);
        result.Items.Should().HaveCount(2);
    }

    // ── Create ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateAsync_ValidDto_ReturnsCreatedTaskDto()
    {
        var dto = new CreateTaskItemDto { Title = "New Task", ProjectId = 1, AssignedUserId = 1 };
        var created = SampleTask(7);

        _projectRepoMock.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
        _userRepoMock.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
        _taskRepoMock.Setup(r => r.AddAsync(It.IsAny<TaskItem>()))
            .ReturnsAsync((TaskItem t) => { t.Id = 7; return t; });
        _taskRepoMock.Setup(r => r.GetByIdWithDetailsAsync(7)).ReturnsAsync(created);

        var result = await CreateService().CreateAsync(dto);

        result.Id.Should().Be(7);
        result.ProjectName.Should().Be("Test Project");
        _taskRepoMock.Verify(r => r.AddAsync(It.IsAny<TaskItem>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_NonExistingProject_ThrowsNotFoundException()
    {
        var dto = new CreateTaskItemDto { Title = "Task", ProjectId = 999, AssignedUserId = 1 };
        _projectRepoMock.Setup(r => r.ExistsAsync(999)).ReturnsAsync(false);

        var act = async () => await CreateService().CreateAsync(dto);

        await act.Should().ThrowAsync<NotFoundException>().WithMessage("*Project*");
        _taskRepoMock.Verify(r => r.AddAsync(It.IsAny<TaskItem>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_NonExistingUser_ThrowsNotFoundException()
    {
        var dto = new CreateTaskItemDto { Title = "Task", ProjectId = 1, AssignedUserId = 999 };
        _projectRepoMock.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
        _userRepoMock.Setup(r => r.ExistsAsync(999)).ReturnsAsync(false);

        var act = async () => await CreateService().CreateAsync(dto);

        await act.Should().ThrowAsync<NotFoundException>().WithMessage("*User*");
        _taskRepoMock.Verify(r => r.AddAsync(It.IsAny<TaskItem>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_NoAssignedUser_CreatesSuccessfully()
    {
        var dto = new CreateTaskItemDto { Title = "Unassigned Task", ProjectId = 1, AssignedUserId = null };
        var created = new TaskItem
        {
            Id = 8, Title = "Unassigned Task", ProjectId = 1,
            Project = new Project { Id = 1, Name = "P", Tasks = new List<TaskItem>() },
            Comments = new List<Comment>(), CreatedAt = DateTime.UtcNow
        };

        _projectRepoMock.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
        _taskRepoMock.Setup(r => r.AddAsync(It.IsAny<TaskItem>()))
            .ReturnsAsync((TaskItem t) => { t.Id = 8; return t; });
        _taskRepoMock.Setup(r => r.GetByIdWithDetailsAsync(8)).ReturnsAsync(created);

        var result = await CreateService().CreateAsync(dto);

        result.Id.Should().Be(8);
        result.AssignedUserName.Should().BeNull();
    }

    // ── Update ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsync_ExistingTask_ReturnsUpdatedDto()
    {
        var existing = SampleTask();
        var dto = new UpdateTaskItemDto { Title = "Updated Title", Status = TaskStatus.InProgress, ProjectId = 1, AssignedUserId = 1 };
        var updated = SampleTask();
        updated.Title = "Updated Title";
        updated.Status = TaskStatus.InProgress;

        _taskRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);
        _projectRepoMock.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
        _userRepoMock.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
        _taskRepoMock.Setup(r => r.UpdateAsync(It.IsAny<TaskItem>())).ReturnsAsync(existing);
        _taskRepoMock.Setup(r => r.GetByIdWithDetailsAsync(existing.Id)).ReturnsAsync(updated);

        var result = await CreateService().UpdateAsync(1, dto);

        result.Title.Should().Be("Updated Title");
        result.Status.Should().Be(TaskStatus.InProgress);
        _taskRepoMock.Verify(r => r.UpdateAsync(It.IsAny<TaskItem>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingTask_ThrowsNotFoundException()
    {
        _taskRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((TaskItem?)null);

        var act = async () => await CreateService().UpdateAsync(99,
            new UpdateTaskItemDto { Title = "X", ProjectId = 1 });

        await act.Should().ThrowAsync<NotFoundException>();
    }

    // ── Delete ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteAsync_ExistingTask_DeletesSuccessfully()
    {
        var task = SampleTask();
        _taskRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(task);
        _taskRepoMock.Setup(r => r.DeleteAsync(task)).Returns(Task.CompletedTask);

        await CreateService().DeleteAsync(1);

        _taskRepoMock.Verify(r => r.DeleteAsync(task), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingTask_ThrowsNotFoundException()
    {
        _taskRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((TaskItem?)null);

        var act = async () => await CreateService().DeleteAsync(99);

        await act.Should().ThrowAsync<NotFoundException>();
        _taskRepoMock.Verify(r => r.DeleteAsync(It.IsAny<TaskItem>()), Times.Never);
    }
}
