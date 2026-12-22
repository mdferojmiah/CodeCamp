using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using TestProject.Models;
using TestProject.Services;

namespace TestProject.Controllers;

[ApiController]
[Route("api/todos")]
[Produces("application/json")]
public sealed class TodoController : ControllerBase
{
    private readonly ITodoService _todoService;

    public TodoController(ITodoService todoService)
    {
        _todoService = todoService ?? throw new ArgumentNullException(nameof(todoService));
    }

    /// <summary>Gets todo items matching the supplied filters.</summary>
    [HttpGet]
    [EndpointSummary("List todo items")]
    [ProducesResponseType(typeof(IEnumerable<TodoResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TodoResponse>>> GetAll(
        [FromQuery] bool? isCompleted,
        [FromQuery] Priority? priority,
        [FromQuery] bool includeArchived,
        CancellationToken cancellationToken)
    {
        var filter = new TodoFilter(isCompleted, priority, includeArchived);
        var todos = await _todoService.GetAllAsync(filter, cancellationToken);
        return Ok(todos);
    }

    /// <summary>Searches todo titles and descriptions.</summary>
    [HttpGet("search")]
    [EndpointSummary("Search todo items")]
    [ProducesResponseType(typeof(IEnumerable<TodoResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TodoResponse>>> Search(
        [FromQuery, Required] string query,
        CancellationToken cancellationToken)
    {
        var todos = await _todoService.SearchAsync(query, cancellationToken);
        return Ok(todos);
    }

    /// <summary>Gets a todo item by ID.</summary>
    [HttpGet("{id:guid}", Name = nameof(GetById))]
    [EndpointSummary("Get a todo item")]
    [ProducesResponseType(typeof(TodoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TodoResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var todo = await _todoService.GetByIdAsync(id, cancellationToken);
        return Ok(todo);
    }

    /// <summary>Creates a todo item.</summary>
    [HttpPost]
    [EndpointSummary("Create a todo item")]
    [ProducesResponseType(typeof(TodoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TodoResponse>> Create(
        [FromBody] CreateTodoRequest request,
        CancellationToken cancellationToken)
    {
        var todo = await _todoService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = todo.Id }, todo);
    }

    /// <summary>Creates multiple todo items.</summary>
    [HttpPost("bulk")]
    [EndpointSummary("Create todo items in bulk")]
    [ProducesResponseType(typeof(IEnumerable<TodoResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<TodoResponse>>> CreateBulk(
        [FromBody] IEnumerable<CreateTodoRequest> requests,
        CancellationToken cancellationToken)
    {
        var todos = await _todoService.CreateBulkAsync(requests, cancellationToken);
        return CreatedAtAction(nameof(GetAll), null, todos);
    }

    /// <summary>Updates the supplied fields of a todo item.</summary>
    [HttpPatch("{id:guid}")]
    [EndpointSummary("Update a todo item")]
    [ProducesResponseType(typeof(TodoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TodoResponse>> Update(
        Guid id,
        [FromBody] UpdateTodoRequest request,
        CancellationToken cancellationToken)
    {
        var todo = await _todoService.UpdateAsync(id, request, cancellationToken);
        return Ok(todo);
    }

    /// <summary>Toggles the completion state of a todo item.</summary>
    [HttpPatch("{id:guid}/complete")]
    [EndpointSummary("Toggle todo completion")]
    [ProducesResponseType(typeof(TodoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TodoResponse>> ToggleComplete(Guid id, CancellationToken cancellationToken)
    {
        var todo = await _todoService.ToggleCompleteAsync(id, cancellationToken);
        return Ok(todo);
    }

    /// <summary>Changes the priority of a todo item.</summary>
    [HttpPatch("{id:guid}/priority")]
    [EndpointSummary("Update todo priority")]
    [ProducesResponseType(typeof(TodoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TodoResponse>> UpdatePriority(
        Guid id,
        [FromBody] UpdateTodoPriorityRequest request,
        CancellationToken cancellationToken)
    {
        var todo = await _todoService.UpdatePriorityAsync(id, request.Priority, cancellationToken);
        return Ok(todo);
    }

    /// <summary>Deletes a todo item.</summary>
    [HttpDelete("{id:guid}")]
    [EndpointSummary("Delete a todo item")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _todoService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    /// <summary>Deletes multiple todo items.</summary>
    [HttpPost("bulk-delete")]
    [EndpointSummary("Delete todo items in bulk")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteBulk(
        [FromBody] DeleteTodosRequest request,
        CancellationToken cancellationToken)
    {
        await _todoService.DeleteBulkAsync(request.Ids, cancellationToken);
        return NoContent();
    }

    /// <summary>Archives overdue, incomplete todo items.</summary>
    [HttpPost("archive-overdue")]
    [EndpointSummary("Archive overdue todo items")]
    [ProducesResponseType(typeof(ArchiveOverdueTodosResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ArchiveOverdueTodosResponse>> ArchiveOverdueTodos(
        CancellationToken cancellationToken)
    {
        var archivedCount = await _todoService.ArchiveOverdueTodos(cancellationToken);
        return Ok(new ArchiveOverdueTodosResponse(archivedCount));
    }
}
