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

namespace TaskManagement.Tests.Services;

public class CommentServiceTests
{
    private readonly Mock<ICommentRepository> _commentRepoMock = new();
    private readonly Mock<ITaskItemRepository> _taskRepoMock = new();
    private readonly IMapper _mapper = TestHelpers.CreateMapper();

    private CommentService CreateService() =>
        new(_commentRepoMock.Object, _taskRepoMock.Object, _mapper);

    private static Comment SampleComment(int id = 1) => new()
    {
        Id = id,
        Content = "Great work!",
        TaskId = 1,
        Task = new TaskItem
        {
            Id = 1, Title = "My Task", ProjectId = 1,
            Project = new Project { Id = 1, Name = "P", Tasks = new List<TaskItem>() },
            Comments = new List<Comment>()
        },
        CreatedAt = DateTime.UtcNow
    };

    // ── GetById ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetByIdAsync_ExistingComment_ReturnsCommentDto()
    {
        _commentRepoMock.Setup(r => r.GetByIdWithTaskAsync(1)).ReturnsAsync(SampleComment());

        var result = await CreateService().GetByIdAsync(1);

        result.Should().NotBeNull();
        result!.Content.Should().Be("Great work!");
        result.TaskTitle.Should().Be("My Task");
    }

    [Fact]
    public async Task GetByIdAsync_NonExisting_ThrowsNotFoundException()
    {
        _commentRepoMock.Setup(r => r.GetByIdWithTaskAsync(99)).ReturnsAsync((Comment?)null);

        var act = async () => await CreateService().GetByIdAsync(99);

        await act.Should().ThrowAsync<NotFoundException>().WithMessage("*99*");
    }

    // ── GetByTaskId ───────────────────────────────────────────────────────────

    [Fact]
    public async Task GetByTaskIdAsync_ExistingTask_ReturnsComments()
    {
        _taskRepoMock.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
        _commentRepoMock.Setup(r => r.GetByTaskIdAsync(1))
            .ReturnsAsync(new List<Comment> { SampleComment(1), SampleComment(2) });

        var result = await CreateService().GetByTaskIdAsync(1);

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetByTaskIdAsync_NonExistingTask_ThrowsNotFoundException()
    {
        _taskRepoMock.Setup(r => r.ExistsAsync(99)).ReturnsAsync(false);

        var act = async () => await CreateService().GetByTaskIdAsync(99);

        await act.Should().ThrowAsync<NotFoundException>().WithMessage("*Task*");
    }

    // ── GetAll ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAllAsync_ReturnsPagedResult()
    {
        _commentRepoMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<Comment> { SampleComment(1), SampleComment(2) });

        var result = await CreateService().GetAllAsync(new QueryParameters { PageNumber = 1, PageSize = 10 });

        result.TotalCount.Should().Be(2);
        result.Items.Should().HaveCount(2);
    }

    // ── Create ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateAsync_ValidDto_ReturnsCreatedCommentDto()
    {
        var dto = new CreateCommentDto { Content = "Looks good!", TaskId = 1 };
        var created = SampleComment(5);
        created.Content = "Looks good!";

        _taskRepoMock.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
        _commentRepoMock.Setup(r => r.AddAsync(It.IsAny<Comment>()))
            .ReturnsAsync((Comment c) => { c.Id = 5; return c; });
        _commentRepoMock.Setup(r => r.GetByIdWithTaskAsync(5)).ReturnsAsync(created);

        var result = await CreateService().CreateAsync(dto);

        result.Id.Should().Be(5);
        result.Content.Should().Be("Looks good!");
        _commentRepoMock.Verify(r => r.AddAsync(It.IsAny<Comment>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_NonExistingTask_ThrowsNotFoundException()
    {
        var dto = new CreateCommentDto { Content = "Hi", TaskId = 999 };
        _taskRepoMock.Setup(r => r.ExistsAsync(999)).ReturnsAsync(false);

        var act = async () => await CreateService().CreateAsync(dto);

        await act.Should().ThrowAsync<NotFoundException>().WithMessage("*Task*");
        _commentRepoMock.Verify(r => r.AddAsync(It.IsAny<Comment>()), Times.Never);
    }

    // ── Update ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsync_ExistingComment_ReturnsUpdatedDto()
    {
        var existing = SampleComment();
        var dto = new UpdateCommentDto { Content = "Updated content" };
        var updated = SampleComment();
        updated.Content = "Updated content";

        _commentRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);
        _commentRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Comment>())).ReturnsAsync(existing);
        _commentRepoMock.Setup(r => r.GetByIdWithTaskAsync(1)).ReturnsAsync(updated);

        var result = await CreateService().UpdateAsync(1, dto);

        result.Content.Should().Be("Updated content");
        _commentRepoMock.Verify(r => r.UpdateAsync(It.IsAny<Comment>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingComment_ThrowsNotFoundException()
    {
        _commentRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Comment?)null);

        var act = async () => await CreateService().UpdateAsync(99, new UpdateCommentDto { Content = "X" });

        await act.Should().ThrowAsync<NotFoundException>();
    }

    // ── Delete ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteAsync_ExistingComment_DeletesSuccessfully()
    {
        var comment = SampleComment();
        _commentRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(comment);
        _commentRepoMock.Setup(r => r.DeleteAsync(comment)).Returns(Task.CompletedTask);

        await CreateService().DeleteAsync(1);

        _commentRepoMock.Verify(r => r.DeleteAsync(comment), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingComment_ThrowsNotFoundException()
    {
        _commentRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Comment?)null);

        var act = async () => await CreateService().DeleteAsync(99);

        await act.Should().ThrowAsync<NotFoundException>();
        _commentRepoMock.Verify(r => r.DeleteAsync(It.IsAny<Comment>()), Times.Never);
    }
}
