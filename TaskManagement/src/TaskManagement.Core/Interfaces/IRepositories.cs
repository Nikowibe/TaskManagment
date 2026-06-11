using TaskManagement.Core.DTOs;
using TaskManagement.Core.Entities;

namespace TaskManagement.Core.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email, int? excludeId = null);
}

public interface IProjectRepository : IRepository<Project>
{
    Task<Project?> GetByIdWithTasksAsync(int id);
}

public interface ITaskItemRepository : IRepository<TaskItem>
{
    Task<TaskItem?> GetByIdWithDetailsAsync(int id);
    Task<PagedResult<TaskItem>> GetPagedWithFiltersAsync(TaskQueryParameters parameters);
    Task<IEnumerable<TaskItem>> GetByProjectIdAsync(int projectId);
    Task<IEnumerable<TaskItem>> GetByUserIdAsync(int userId);
}

public interface ICommentRepository : IRepository<Comment>
{
    Task<IEnumerable<Comment>> GetByTaskIdAsync(int taskId);
    Task<Comment?> GetByIdWithTaskAsync(int id);
}
