using Microsoft.EntityFrameworkCore;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Interfaces;
using TaskManagement.Infrastructure.Data;

namespace TaskManagement.Infrastructure.Repositories;

public class CommentRepository : Repository<Comment>, ICommentRepository
{
    public CommentRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<Comment>> GetByTaskIdAsync(int taskId) =>
        await _dbSet
            .Include(c => c.Task)
            .Where(c => c.TaskId == taskId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

    public async Task<Comment?> GetByIdWithTaskAsync(int id) =>
        await _dbSet
            .Include(c => c.Task)
            .FirstOrDefaultAsync(c => c.Id == id);
}
