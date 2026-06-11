using Microsoft.EntityFrameworkCore;
using TaskManagement.Core.DTOs;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Interfaces;
using TaskManagement.Infrastructure.Data;

namespace TaskManagement.Infrastructure.Repositories;

public class TaskItemRepository : Repository<TaskItem>, ITaskItemRepository
{
    public TaskItemRepository(ApplicationDbContext context) : base(context) { }

    public async Task<TaskItem?> GetByIdWithDetailsAsync(int id) =>
        await _dbSet
            .Include(t => t.Project)
            .Include(t => t.AssignedUser)
            .Include(t => t.Comments)
            .FirstOrDefaultAsync(t => t.Id == id);

    public async Task<PagedResult<TaskItem>> GetPagedWithFiltersAsync(TaskQueryParameters parameters)
    {
        var query = _dbSet
            .Include(t => t.Project)
            .Include(t => t.AssignedUser)
            .Include(t => t.Comments)
            .AsQueryable();

        // Filtering
        if (parameters.ProjectId.HasValue)
            query = query.Where(t => t.ProjectId == parameters.ProjectId.Value);

        if (parameters.AssignedUserId.HasValue)
            query = query.Where(t => t.AssignedUserId == parameters.AssignedUserId.Value);

        if (!string.IsNullOrWhiteSpace(parameters.Status) &&
            Enum.TryParse<TaskStatus>(parameters.Status, true, out var status))
            query = query.Where(t => t.Status == status);

        if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            query = query.Where(t =>
                t.Title.Contains(parameters.SearchTerm) ||
                (t.Description != null && t.Description.Contains(parameters.SearchTerm)));

        // Sorting
        query = parameters.SortBy?.ToLower() switch
        {
            "title" => parameters.SortDescending ? query.OrderByDescending(t => t.Title) : query.OrderBy(t => t.Title),
            "status" => parameters.SortDescending ? query.OrderByDescending(t => t.Status) : query.OrderBy(t => t.Status),
            "createdat" => parameters.SortDescending ? query.OrderByDescending(t => t.CreatedAt) : query.OrderBy(t => t.CreatedAt),
            _ => query.OrderByDescending(t => t.CreatedAt)
        };

        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((parameters.PageNumber - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .ToListAsync();

        return new PagedResult<TaskItem>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = parameters.PageNumber,
            PageSize = parameters.PageSize
        };
    }

    public async Task<IEnumerable<TaskItem>> GetByProjectIdAsync(int projectId) =>
        await _dbSet.Where(t => t.ProjectId == projectId).ToListAsync();

    public async Task<IEnumerable<TaskItem>> GetByUserIdAsync(int userId) =>
        await _dbSet.Where(t => t.AssignedUserId == userId).ToListAsync();
}
