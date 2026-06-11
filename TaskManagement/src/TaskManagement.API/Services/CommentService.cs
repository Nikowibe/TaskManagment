using AutoMapper;
using TaskManagement.Core.DTOs;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Exceptions;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.API.Services;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _commentRepository;
    private readonly ITaskItemRepository _taskRepository;
    private readonly IMapper _mapper;

    public CommentService(
        ICommentRepository commentRepository,
        ITaskItemRepository taskRepository,
        IMapper mapper)
    {
        _commentRepository = commentRepository;
        _taskRepository = taskRepository;
        _mapper = mapper;
    }

    public async Task<CommentDto?> GetByIdAsync(int id)
    {
        var comment = await _commentRepository.GetByIdWithTaskAsync(id)
            ?? throw new NotFoundException("Comment", id);
        return _mapper.Map<CommentDto>(comment);
    }

    public async Task<PagedResult<CommentDto>> GetAllAsync(QueryParameters parameters)
    {
        var all = await _commentRepository.GetAllAsync();

        if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            all = all.Where(c => c.Content.Contains(parameters.SearchTerm, StringComparison.OrdinalIgnoreCase));

        all = parameters.SortBy?.ToLower() switch
        {
            "createdat" => parameters.SortDescending ? all.OrderByDescending(c => c.CreatedAt) : all.OrderBy(c => c.CreatedAt),
            _           => all.OrderByDescending(c => c.CreatedAt)
        };

        var total = all.Count();
        var items = all
            .Skip((parameters.PageNumber - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .ToList();

        return new PagedResult<CommentDto>
        {
            Items = _mapper.Map<IEnumerable<CommentDto>>(items),
            TotalCount = total,
            PageNumber = parameters.PageNumber,
            PageSize = parameters.PageSize
        };
    }

    public async Task<IEnumerable<CommentDto>> GetByTaskIdAsync(int taskId)
    {
        if (!await _taskRepository.ExistsAsync(taskId))
            throw new NotFoundException("Task", taskId);

        var comments = await _commentRepository.GetByTaskIdAsync(taskId);
        return _mapper.Map<IEnumerable<CommentDto>>(comments);
    }

    public async Task<CommentDto> CreateAsync(CreateCommentDto dto)
    {
        if (!await _taskRepository.ExistsAsync(dto.TaskId))
            throw new NotFoundException("Task", dto.TaskId);

        var comment = _mapper.Map<Comment>(dto);
        comment.CreatedAt = DateTime.UtcNow;
        var created = await _commentRepository.AddAsync(comment);
        var full = await _commentRepository.GetByIdWithTaskAsync(created.Id);
        return _mapper.Map<CommentDto>(full!);
    }

    public async Task<CommentDto> UpdateAsync(int id, UpdateCommentDto dto)
    {
        var comment = await _commentRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Comment", id);

        _mapper.Map(dto, comment);
        comment.UpdatedAt = DateTime.UtcNow;
        await _commentRepository.UpdateAsync(comment);

        var full = await _commentRepository.GetByIdWithTaskAsync(id);
        return _mapper.Map<CommentDto>(full!);
    }

    public async Task DeleteAsync(int id)
    {
        var comment = await _commentRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Comment", id);
        await _commentRepository.DeleteAsync(comment);
    }
}
