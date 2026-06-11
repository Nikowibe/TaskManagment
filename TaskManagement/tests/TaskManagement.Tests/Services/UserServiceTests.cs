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

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _repoMock = new();
    private readonly IMapper _mapper = TestHelpers.CreateMapper();
    private UserService CreateService() => new(_repoMock.Object, _mapper);

    // ── GetById ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsUserDto()
    {
        var user = new User { Id = 1, FirstName = "Giorgi", LastName = "Beridze", Email = "g@test.com", CreatedAt = DateTime.UtcNow };
        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(user);

        var result = await CreateService().GetByIdAsync(1);

        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.FirstName.Should().Be("Giorgi");
        result.Email.Should().Be("g@test.com");
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingId_ThrowsNotFoundException()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((User?)null);

        var act = async () => await CreateService().GetByIdAsync(99);

        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage("*99*");
    }

    // ── GetAll ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAllAsync_ReturnsPagedResult()
    {
        var users = new List<User>
        {
            new() { Id = 1, FirstName = "Giorgi", LastName = "Beridze", Email = "a@test.com", CreatedAt = DateTime.UtcNow },
            new() { Id = 2, FirstName = "Nino",   LastName = "Lomidze", Email = "b@test.com", CreatedAt = DateTime.UtcNow }
        };
        _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(users);

        var result = await CreateService().GetAllAsync(new QueryParameters { PageNumber = 1, PageSize = 10 });

        result.TotalCount.Should().Be(2);
        result.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAllAsync_WithSearchTerm_FiltersResults()
    {
        var users = new List<User>
        {
            new() { Id = 1, FirstName = "Giorgi", LastName = "Beridze", Email = "giorgi@test.com", CreatedAt = DateTime.UtcNow },
            new() { Id = 2, FirstName = "Nino",   LastName = "Lomidze", Email = "nino@test.com",   CreatedAt = DateTime.UtcNow }
        };
        _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(users);

        var result = await CreateService().GetAllAsync(new QueryParameters { SearchTerm = "Giorgi", PageNumber = 1, PageSize = 10 });

        result.TotalCount.Should().Be(1);
        result.Items.First().FirstName.Should().Be("Giorgi");
    }

    [Fact]
    public async Task GetAllAsync_WithSortByFirstName_SortsAscending()
    {
        var users = new List<User>
        {
            new() { Id = 1, FirstName = "Zura",   LastName = "A", Email = "z@test.com", CreatedAt = DateTime.UtcNow },
            new() { Id = 2, FirstName = "Ana",     LastName = "B", Email = "a@test.com", CreatedAt = DateTime.UtcNow }
        };
        _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(users);

        var result = await CreateService().GetAllAsync(new QueryParameters { SortBy = "firstname", PageNumber = 1, PageSize = 10 });

        result.Items.First().FirstName.Should().Be("Ana");
    }

    // ── Create ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateAsync_ValidDto_ReturnsCreatedUserDto()
    {
        var dto = new CreateUserDto { FirstName = "Luka", LastName = "Sichinava", Email = "luka@test.com" };
        _repoMock.Setup(r => r.EmailExistsAsync(dto.Email, null)).ReturnsAsync(false);
        _repoMock.Setup(r => r.AddAsync(It.IsAny<User>()))
            .ReturnsAsync((User u) => { u.Id = 10; return u; });

        var result = await CreateService().CreateAsync(dto);

        result.Id.Should().Be(10);
        result.FirstName.Should().Be("Luka");
        result.Email.Should().Be("luka@test.com");
        _repoMock.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_DuplicateEmail_ThrowsConflictException()
    {
        var dto = new CreateUserDto { FirstName = "X", LastName = "Y", Email = "dupe@test.com" };
        _repoMock.Setup(r => r.EmailExistsAsync(dto.Email, null)).ReturnsAsync(true);

        var act = async () => await CreateService().CreateAsync(dto);

        await act.Should().ThrowAsync<ConflictException>()
            .WithMessage("*dupe@test.com*");
        _repoMock.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Never);
    }

    // ── Update ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsync_ExistingUser_ReturnsUpdatedDto()
    {
        var existing = new User { Id = 1, FirstName = "Old", LastName = "Name", Email = "old@test.com", CreatedAt = DateTime.UtcNow };
        var dto = new UpdateUserDto { FirstName = "New", LastName = "Name", Email = "new@test.com" };

        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);
        _repoMock.Setup(r => r.EmailExistsAsync(dto.Email, 1)).ReturnsAsync(false);
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<User>()))
            .ReturnsAsync((User u) => u);

        var result = await CreateService().UpdateAsync(1, dto);

        result.FirstName.Should().Be("New");
        result.Email.Should().Be("new@test.com");
        _repoMock.Verify(r => r.UpdateAsync(It.IsAny<User>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingUser_ThrowsNotFoundException()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((User?)null);

        var act = async () => await CreateService().UpdateAsync(99, new UpdateUserDto { FirstName = "X", LastName = "Y", Email = "x@y.com" });

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task UpdateAsync_DuplicateEmail_ThrowsConflictException()
    {
        var existing = new User { Id = 1, FirstName = "A", LastName = "B", Email = "old@test.com", CreatedAt = DateTime.UtcNow };
        var dto = new UpdateUserDto { FirstName = "A", LastName = "B", Email = "taken@test.com" };

        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);
        _repoMock.Setup(r => r.EmailExistsAsync(dto.Email, 1)).ReturnsAsync(true);

        var act = async () => await CreateService().UpdateAsync(1, dto);

        await act.Should().ThrowAsync<ConflictException>();
    }

    // ── Delete ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteAsync_ExistingUser_DeletesSuccessfully()
    {
        var user = new User { Id = 1, FirstName = "X", LastName = "Y", Email = "x@y.com", CreatedAt = DateTime.UtcNow };
        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(user);
        _repoMock.Setup(r => r.DeleteAsync(user)).Returns(Task.CompletedTask);

        await CreateService().DeleteAsync(1);

        _repoMock.Verify(r => r.DeleteAsync(user), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingUser_ThrowsNotFoundException()
    {
        _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((User?)null);

        var act = async () => await CreateService().DeleteAsync(99);

        await act.Should().ThrowAsync<NotFoundException>();
        _repoMock.Verify(r => r.DeleteAsync(It.IsAny<User>()), Times.Never);
    }
}
