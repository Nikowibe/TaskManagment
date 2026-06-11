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

public class ProjectServiceTests
{
    private readonly Mock<IProjectRepository> _repoMock = new();
    private readonly IMapper _mapper = TestHelpers.CreateMapper();
    private ProjectService CreateService() => new(_repoMock.Object, _mapper);

    // ── GetById ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetByIdAsync_ExistingProject_ReturnsProjectDto()
    {
        var project = new Project { Id = 1, Name = "My Project", Description = "Desc", Tasks = new List<TaskItem>(), CreatedAt = DateTime.UtcNow };
        _repoMock.Setup(r => r.GetByIdWithTasksAsync(1)).ReturnsAsync(project);

        var result = await CreateService().GetByIdAsync(1);

        result.Should().NotBeNull();
        result!.Name.Should().Be("My Project");
        result.TaskCount.Should().Be(0);
    }

    [Fact]
    public async Task GetByIdAsync_NonExisting_ThrowsNotFoundException()
    {
        _repoMock.Setup(r => r.GetByIdWithTasksAsync(99)).ReturnsAsync((Project?)null);

        var act = async () => await CreateService().GetByIdAsync(99);

        await act.Should().ThrowAsync<NotFoundException>().WithMessage("*99*");
    }

    // ── GetAll ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAllAsync_ReturnsPagedResult()
    {
        var projects = new List<Project>
        {
            new() { Id = 1, Name = "Alpha", Tasks = new List<TaskItem>(), CreatedAt = DateTime.UtcNow },
            new() { Id = 2, Name = "Beta",  Tasks = new List<TaskItem>(), CreatedAt = DateTime.UtcNow }
        };
        _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(projects);

        var result = await CreateService().GetAllAsync(new QueryParameters { PageNumber = 1, PageSize = 10 });

        result.TotalCount.Should().Be(2);
        result.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAllAsync_WithSearchTerm_FiltersCorrectly()
    {
        var projects = new List<Project>
        {
            new() { Id = 1, Name = "Alpha Project", Tasks = new List<TaskItem>(), CreatedAt = DateTime.UtcNow },
            new() { Id = 2, Name = "Beta Project",  Tasks = new List<TaskItem>(), CreatedAt = DateTime.UtcNow }
        };
        _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(projects);

        var result = await CreateService().GetAllAsync(new QueryParameters { SearchTerm = "Alpha", PageNumber = 1, PageSize = 10 });

        result.TotalCount.Should().Be(1);
        result.Items.First().Name.Should().Be("Alpha Project");
    }

    // ── Create ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateAsync_ValidDto_ReturnsCreatedProjectDto()
    {
        var dto = new CreateProjectDto { Name = "New Project", Description = "Some description" };
        _repoMock.Setup(r => r.AddAsync(It.IsAny<Project>()))
            .ReturnsAsync((Project p) => { p.Id = 5; p.Tasks = new List<TaskItem>(); return p; });

        var result = await CreateService().CreateAsync(dto);

        result.Id.Should().Be(5);
        result.Name.Should().Be("New Project");
        _repoMock.Verify(r => r.AddAsync(It.IsAny<Project>()), Times.Once);
    }

    // ── Update ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsync_ExistingProject_ReturnsUpdatedDto()
    {
        var existing = new Project { Id = 1, Name = "Old Name", Tasks = new List<TaskItem>(), CreatedAt = DateTime.UtcNow };
        var dto = new UpdateProjectDto { Name = "New Name", Description = "Updated" };

        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Project>()))
            .ReturnsAsync((Project p) => p);

        var result = await CreateService().UpdateAsync(1, dto);

        result.Name.Should().Be("New Name");
        _repoMock.Verify(r => r.UpdateAsync(It.IsAny<Project>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingProject_ThrowsNotFoundException()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Project?)null);

        var act = async () => await CreateService().UpdateAsync(99, new UpdateProjectDto { Name = "X" });

        await act.Should().ThrowAsync<NotFoundException>();
    }

    // ── Delete ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteAsync_ExistingProject_DeletesSuccessfully()
    {
        var project = new Project { Id = 1, Name = "P", Tasks = new List<TaskItem>(), CreatedAt = DateTime.UtcNow };
        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(project);
        _repoMock.Setup(r => r.DeleteAsync(project)).Returns(Task.CompletedTask);

        await CreateService().DeleteAsync(1);

        _repoMock.Verify(r => r.DeleteAsync(project), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingProject_ThrowsNotFoundException()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Project?)null);

        var act = async () => await CreateService().DeleteAsync(99);

        await act.Should().ThrowAsync<NotFoundException>();
        _repoMock.Verify(r => r.DeleteAsync(It.IsAny<Project>()), Times.Never);
    }
}
