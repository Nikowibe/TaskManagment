using AutoMapper;
using TaskManagement.Core.DTOs;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Exceptions;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.API.Services;

public class TaskItemService : ITaskItemService
{
    private readonly ITaskItemRepository _taskRepository;
    private readonly IProjectRepository _projectRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public TaskItemService(
        ITaskItemRepository taskRepository,
        IProjectRepository projectRepository,
        IUserRepository userRepository,
        IMapper mapper)
    {
        _taskRepository = taskRepository;
        _projectRepository = projectRepository;
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<TaskItemDto?> GetByIdAsync(int id)
    {
        var task = await _taskRepository.GetByIdWithDetailsAsync(id)
            ?? throw new NotFoundException("Task", id);
        return _mapper.Map<TaskItemDto>(task);
    }

    public async Task<PagedResult<TaskItemDto>> GetAllAsync(TaskQueryParameters parameters)
    {
        var paged = await _taskRepository.GetPagedWithFiltersAsync(parameters);
        return new PagedResult<TaskItemDto>
        {
            Items = _mapper.Map<IEnumerable<TaskItemDto>>(paged.Items),
            TotalCount = paged.TotalCount,
            PageNumber = paged.PageNumber,
            PageSize = paged.PageSize
        };
    }

    public async Task<TaskItemDto> CreateAsync(CreateTaskItemDto dto)
    {
        if (!await _projectRepository.ExistsAsync(dto.ProjectId))
            throw new NotFoundException("Project", dto.ProjectId);

        if (dto.AssignedUserId.HasValue && !await _userRepository.ExistsAsync(dto.AssignedUserId.Value))
            throw new NotFoundException("User", dto.AssignedUserId.Value);

        var task = _mapper.Map<TaskItem>(dto);
        task.CreatedAt = DateTime.UtcNow;
        var created = await _taskRepository.AddAsync(task);

        // Reload with navigation properties
        var full = await _taskRepository.GetByIdWithDetailsAsync(created.Id);
        return _mapper.Map<TaskItemDto>(full!);
    }

    public async Task<TaskItemDto> UpdateAsync(int id, UpdateTaskItemDto dto)
    {
        var task = await _taskRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Task", id);

        if (!await _projectRepository.ExistsAsync(dto.ProjectId))
            throw new NotFoundException("Project", dto.ProjectId);

        if (dto.AssignedUserId.HasValue && !await _userRepository.ExistsAsync(dto.AssignedUserId.Value))
            throw new NotFoundException("User", dto.AssignedUserId.Value);

        _mapper.Map(dto, task);
        task.UpdatedAt = DateTime.UtcNow;
        await _taskRepository.UpdateAsync(task);

        var full = await _taskRepository.GetByIdWithDetailsAsync(task.Id);
        return _mapper.Map<TaskItemDto>(full!);
    }

    public async Task DeleteAsync(int id)
    {
        var task = await _taskRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Task", id);
        await _taskRepository.DeleteAsync(task);
    }
}
