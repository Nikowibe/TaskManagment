using AutoMapper;
using TaskManagement.Core.DTOs;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Exceptions;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.API.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;
    private readonly IMapper _mapper;

    public ProjectService(IProjectRepository projectRepository, IMapper mapper)
    {
        _projectRepository = projectRepository;
        _mapper = mapper;
    }

    public async Task<ProjectDto?> GetByIdAsync(int id)
    {
        var project = await _projectRepository.GetByIdWithTasksAsync(id)
            ?? throw new NotFoundException("Project", id);
        return _mapper.Map<ProjectDto>(project);
    }

    public async Task<PagedResult<ProjectDto>> GetAllAsync(QueryParameters parameters)
    {
        var query = await _projectRepository.GetAllAsync();

        if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            query = query.Where(p =>
                p.Name.Contains(parameters.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                (p.Description != null && p.Description.Contains(parameters.SearchTerm, StringComparison.OrdinalIgnoreCase)));

        query = parameters.SortBy?.ToLower() switch
        {
            "name"      => parameters.SortDescending ? query.OrderByDescending(p => p.Name)      : query.OrderBy(p => p.Name),
            "createdat" => parameters.SortDescending ? query.OrderByDescending(p => p.CreatedAt) : query.OrderBy(p => p.CreatedAt),
            _           => query.OrderBy(p => p.Id)
        };

        var total = query.Count();
        var items = query
            .Skip((parameters.PageNumber - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .ToList();

        return new PagedResult<ProjectDto>
        {
            Items = _mapper.Map<IEnumerable<ProjectDto>>(items),
            TotalCount = total,
            PageNumber = parameters.PageNumber,
            PageSize = parameters.PageSize
        };
    }

    public async Task<ProjectDto> CreateAsync(CreateProjectDto dto)
    {
        var project = _mapper.Map<Project>(dto);
        project.CreatedAt = DateTime.UtcNow;
        var created = await _projectRepository.AddAsync(project);
        return _mapper.Map<ProjectDto>(created);
    }

    public async Task<ProjectDto> UpdateAsync(int id, UpdateProjectDto dto)
    {
        var project = await _projectRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Project", id);

        _mapper.Map(dto, project);
        project.UpdatedAt = DateTime.UtcNow;
        var updated = await _projectRepository.UpdateAsync(project);
        return _mapper.Map<ProjectDto>(updated);
    }

    public async Task DeleteAsync(int id)
    {
        var project = await _projectRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Project", id);
        await _projectRepository.DeleteAsync(project);
    }
}
