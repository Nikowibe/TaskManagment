using FluentAssertions;
using TaskManagement.Core.DTOs;
using TaskManagement.Core.Validators;
using Xunit;

namespace TaskManagement.Tests.Services;

public class ValidatorTests
{
    // ── User Validators ───────────────────────────────────────────────────────

    [Theory]
    [InlineData("", "Beridze", "g@test.com")]   // empty FirstName
    [InlineData("Giorgi", "", "g@test.com")]     // empty LastName
    [InlineData("Giorgi", "Beridze", "")]        // empty Email
    [InlineData("Giorgi", "Beridze", "not-an-email")] // invalid email
    public async Task CreateUserValidator_InvalidData_HasErrors(string firstName, string lastName, string email)
    {
        var validator = new CreateUserDtoValidator();
        var dto = new CreateUserDto { FirstName = firstName, LastName = lastName, Email = email };

        var result = await validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public async Task CreateUserValidator_ValidData_PassesValidation()
    {
        var validator = new CreateUserDtoValidator();
        var dto = new CreateUserDto { FirstName = "Giorgi", LastName = "Beridze", Email = "giorgi@test.com" };

        var result = await validator.ValidateAsync(dto);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task CreateUserValidator_FirstNameTooLong_HasError()
    {
        var validator = new CreateUserDtoValidator();
        var dto = new CreateUserDto { FirstName = new string('A', 51), LastName = "B", Email = "a@b.com" };

        var result = await validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "FirstName");
    }

    // ── Project Validators ────────────────────────────────────────────────────

    [Fact]
    public async Task CreateProjectValidator_EmptyName_HasError()
    {
        var validator = new CreateProjectDtoValidator();
        var dto = new CreateProjectDto { Name = "" };

        var result = await validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
    }

    [Fact]
    public async Task CreateProjectValidator_NameTooLong_HasError()
    {
        var validator = new CreateProjectDtoValidator();
        var dto = new CreateProjectDto { Name = new string('X', 101) };

        var result = await validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public async Task CreateProjectValidator_ValidData_Passes()
    {
        var validator = new CreateProjectDtoValidator();
        var dto = new CreateProjectDto { Name = "My Project", Description = "A good project" };

        var result = await validator.ValidateAsync(dto);

        result.IsValid.Should().BeTrue();
    }

    // ── TaskItem Validators ───────────────────────────────────────────────────

    [Fact]
    public async Task CreateTaskItemValidator_EmptyTitle_HasError()
    {
        var validator = new CreateTaskItemDtoValidator();
        var dto = new CreateTaskItemDto { Title = "", ProjectId = 1 };

        var result = await validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Title");
    }

    [Fact]
    public async Task CreateTaskItemValidator_ZeroProjectId_HasError()
    {
        var validator = new CreateTaskItemDtoValidator();
        var dto = new CreateTaskItemDto { Title = "Valid Title", ProjectId = 0 };

        var result = await validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "ProjectId");
    }

    [Fact]
    public async Task CreateTaskItemValidator_InvalidAssignedUserId_HasError()
    {
        var validator = new CreateTaskItemDtoValidator();
        var dto = new CreateTaskItemDto { Title = "Valid Title", ProjectId = 1, AssignedUserId = -1 };

        var result = await validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "AssignedUserId");
    }

    [Fact]
    public async Task CreateTaskItemValidator_ValidData_Passes()
    {
        var validator = new CreateTaskItemDtoValidator();
        var dto = new CreateTaskItemDto { Title = "Fix the bug", ProjectId = 1, AssignedUserId = 2 };

        var result = await validator.ValidateAsync(dto);

        result.IsValid.Should().BeTrue();
    }

    // ── Comment Validators ────────────────────────────────────────────────────

    [Fact]
    public async Task CreateCommentValidator_EmptyContent_HasError()
    {
        var validator = new CreateCommentDtoValidator();
        var dto = new CreateCommentDto { Content = "", TaskId = 1 };

        var result = await validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Content");
    }

    [Fact]
    public async Task CreateCommentValidator_ZeroTaskId_HasError()
    {
        var validator = new CreateCommentDtoValidator();
        var dto = new CreateCommentDto { Content = "Nice work", TaskId = 0 };

        var result = await validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "TaskId");
    }

    [Fact]
    public async Task CreateCommentValidator_ValidData_Passes()
    {
        var validator = new CreateCommentDtoValidator();
        var dto = new CreateCommentDto { Content = "Looks great!", TaskId = 3 };

        var result = await validator.ValidateAsync(dto);

        result.IsValid.Should().BeTrue();
    }
}
