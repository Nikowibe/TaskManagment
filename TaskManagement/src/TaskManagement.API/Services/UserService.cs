using AutoMapper;
using TaskManagement.Core.DTOs;
using TaskManagement.Core.Entities;
using TaskManagement.Core.Exceptions;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.API.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public UserService(IUserRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<UserDto?> GetByIdAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null) throw new NotFoundException("User", id);
        return _mapper.Map<UserDto>(user);
    }

    public async Task<PagedResult<UserDto>> GetAllAsync(QueryParameters parameters)
    {
        var query = await _userRepository.GetAllAsync();

        // Search
        if (!string.IsNullOrWhiteSpace(parameters.SearchTerm))
            query = query.Where(u =>
                u.FirstName.Contains(parameters.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                u.LastName.Contains(parameters.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                u.Email.Contains(parameters.SearchTerm, StringComparison.OrdinalIgnoreCase));

        // Sort
        query = parameters.SortBy?.ToLower() switch
        {
            "firstname" => parameters.SortDescending ? query.OrderByDescending(u => u.FirstName) : query.OrderBy(u => u.FirstName),
            "lastname"  => parameters.SortDescending ? query.OrderByDescending(u => u.LastName)  : query.OrderBy(u => u.LastName),
            "email"     => parameters.SortDescending ? query.OrderByDescending(u => u.Email)     : query.OrderBy(u => u.Email),
            _           => query.OrderBy(u => u.Id)
        };

        var total = query.Count();
        var items = query
            .Skip((parameters.PageNumber - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .ToList();

        return new PagedResult<UserDto>
        {
            Items = _mapper.Map<IEnumerable<UserDto>>(items),
            TotalCount = total,
            PageNumber = parameters.PageNumber,
            PageSize = parameters.PageSize
        };
    }

    public async Task<UserDto> CreateAsync(CreateUserDto dto)
    {
        if (await _userRepository.EmailExistsAsync(dto.Email))
            throw new ConflictException($"A user with email '{dto.Email}' already exists.");

        var user = _mapper.Map<User>(dto);
        user.CreatedAt = DateTime.UtcNow;
        var created = await _userRepository.AddAsync(user);
        return _mapper.Map<UserDto>(created);
    }

    public async Task<UserDto> UpdateAsync(int id, UpdateUserDto dto)
    {
        var user = await _userRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("User", id);

        if (await _userRepository.EmailExistsAsync(dto.Email, id))
            throw new ConflictException($"A user with email '{dto.Email}' already exists.");

        _mapper.Map(dto, user);
        user.UpdatedAt = DateTime.UtcNow;
        var updated = await _userRepository.UpdateAsync(user);
        return _mapper.Map<UserDto>(updated);
    }

    public async Task DeleteAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("User", id);
        await _userRepository.DeleteAsync(user);
    }
}
