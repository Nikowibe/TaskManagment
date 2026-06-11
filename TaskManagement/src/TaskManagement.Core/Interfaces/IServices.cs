using TaskManagement.Core.DTOs;

namespace TaskManagement.Core.Interfaces;

public interface IUserService
{
    Task<UserDto?> GetByIdAsync(int id);
    Task<PagedResult<UserDto>> GetAllAsync(QueryParameters parameters);
    Task<UserDto> CreateAsync(CreateUserDto dto);
    Task<UserDto> UpdateAsync(int id, UpdateUserDto dto);
    Task DeleteAsync(int id);
}

public interface IProjectService
{
    Task<ProjectDto?> GetByIdAsync(int id);
    Task<PagedResult<ProjectDto>> GetAllAsync(QueryParameters parameters);
    Task<ProjectDto> CreateAsync(CreateProjectDto dto);
    Task<ProjectDto> UpdateAsync(int id, UpdateProjectDto dto);
    Task DeleteAsync(int id);
}

public interface ITaskItemService
{
    Task<TaskItemDto?> GetByIdAsync(int id);
    Task<PagedResult<TaskItemDto>> GetAllAsync(TaskQueryParameters parameters);
    Task<TaskItemDto> CreateAsync(CreateTaskItemDto dto);
    Task<TaskItemDto> UpdateAsync(int id, UpdateTaskItemDto dto);
    Task DeleteAsync(int id);
}

public interface ICommentService
{
    Task<CommentDto?> GetByIdAsync(int id);
    Task<PagedResult<CommentDto>> GetAllAsync(QueryParameters parameters);
    Task<IEnumerable<CommentDto>> GetByTaskIdAsync(int taskId);
    Task<CommentDto> CreateAsync(CreateCommentDto dto);
    Task<CommentDto> UpdateAsync(int id, UpdateCommentDto dto);
    Task DeleteAsync(int id);
}
