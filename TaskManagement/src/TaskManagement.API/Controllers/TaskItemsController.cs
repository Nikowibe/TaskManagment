using Microsoft.AspNetCore.Mvc;
using TaskManagement.Core.DTOs;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.API.Controllers;

/// <summary>
/// Manages task items within projects
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TaskItemsController : ControllerBase
{
    private readonly ITaskItemService _taskItemService;

    public TaskItemsController(ITaskItemService taskItemService) => _taskItemService = taskItemService;

    /// <summary>
    /// Get all tasks (paginated). Supports filtering by projectId, assignedUserId, status,
    /// searching by title/description, and sorting by title/status/createdAt.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<TaskItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<TaskItemDto>>> GetAll([FromQuery] TaskQueryParameters parameters)
        => Ok(await _taskItemService.GetAllAsync(parameters));

    /// <summary>Get a task by ID</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TaskItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskItemDto>> GetById(int id)
        => Ok(await _taskItemService.GetByIdAsync(id));

    /// <summary>Create a new task</summary>
    [HttpPost]
    [ProducesResponseType(typeof(TaskItemDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskItemDto>> Create([FromBody] CreateTaskItemDto dto)
    {
        var created = await _taskItemService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Update an existing task</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(TaskItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskItemDto>> Update(int id, [FromBody] UpdateTaskItemDto dto)
        => Ok(await _taskItemService.UpdateAsync(id, dto));

    /// <summary>Delete a task</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        await _taskItemService.DeleteAsync(id);
        return NoContent();
    }
}
