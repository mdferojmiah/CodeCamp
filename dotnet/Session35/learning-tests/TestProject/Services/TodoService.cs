using TestProject.Models;
using TestProject.Repositories;

namespace TestProject.Services;

public class TodoService : ITodoService
{
    private readonly ITodoRepository _todoRepository;

    public TodoService(ITodoRepository todoRepository)
    {
        _todoRepository = todoRepository ?? throw new ArgumentNullException(nameof(todoRepository));
    }

    public async Task<IEnumerable<TodoResponse>> GetAllAsync(
        TodoFilter filter,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(filter);
        var todos = await _todoRepository.GetAllAsync(
            filter.IsCompleted,
            filter.Priority,
            filter.IncludeArchived,
            cancellationToken);
        return todos.Select(ToResponse);
    }

    public async Task<IEnumerable<TodoResponse>> SearchAsync(
        string query,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(query);
        var todos = await _todoRepository.SearchAsync(query, cancellationToken);
        return todos.Select(ToResponse);
    }

    public async Task<TodoResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var todo = await GetTodoAsync(id, cancellationToken);
        return ToResponse(todo);
    }

    public async Task<TodoResponse> CreateAsync(
        CreateTodoRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var now = DateTime.UtcNow;
        var todo = new Todo
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            DueDate = request.DueDate,
            CreatedAt = now,
            UpdatedAt = now
        };

        var created = await _todoRepository.CreateAsync(todo, cancellationToken);
        return ToResponse(created);
    }

    public async Task<IEnumerable<TodoResponse>> CreateBulkAsync(
        IEnumerable<CreateTodoRequest> requests,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(requests);
        var now = DateTime.UtcNow;
        var todos = requests.Select(request => new Todo
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            DueDate = request.DueDate,
            CreatedAt = now,
            UpdatedAt = now
        }).ToList();

        var created = await _todoRepository.CreateBulkAsync(todos, cancellationToken);
        return created.Select(ToResponse);
    }

    public async Task<TodoResponse> UpdateAsync(
        Guid id,
        UpdateTodoRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var todo = await GetTodoAsync(id, cancellationToken);

        if (request.Title is not null)
        {
            todo.Title = request.Title;
        }

        if (request.Description is not null)
        {
            todo.Description = request.Description;
        }

        if (request.IsCompleted.HasValue)
        {
            todo.IsCompleted = request.IsCompleted.Value;
        }

        if (request.Priority.HasValue)
        {
            todo.Priority = request.Priority.Value;
        }

        if (request.DueDate.HasValue)
        {
            todo.DueDate = request.DueDate.Value;
        }

        todo.UpdatedAt = DateTime.UtcNow;
        var updated = await _todoRepository.UpdateAsync(todo, cancellationToken);
        return ToResponse(updated);
    }

    public async Task<TodoResponse> ToggleCompleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var todo = await GetTodoAsync(id, cancellationToken);
        todo.IsCompleted = !todo.IsCompleted;
        todo.UpdatedAt = DateTime.UtcNow;
        var updated = await _todoRepository.UpdateAsync(todo, cancellationToken);
        return ToResponse(updated);
    }

    public async Task<TodoResponse> UpdatePriorityAsync(
        Guid id,
        Priority priority,
        CancellationToken cancellationToken = default)
    {
        var todo = await GetTodoAsync(id, cancellationToken);
        todo.Priority = priority;
        todo.UpdatedAt = DateTime.UtcNow;
        var updated = await _todoRepository.UpdateAsync(todo, cancellationToken);
        return ToResponse(updated);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var todo = await GetTodoAsync(id, cancellationToken);
        await _todoRepository.DeleteAsync(todo, cancellationToken);
    }

    public Task DeleteBulkAsync(
        IEnumerable<Guid> ids,
        CancellationToken cancellationToken = default) =>
        _todoRepository.DeleteBulkAsync(ids, cancellationToken);

    public Task<int> ArchiveOverdueTodos(CancellationToken cancellationToken = default) =>
        _todoRepository.ArchiveOverdueTodos(cancellationToken);

    private async Task<Todo> GetTodoAsync(Guid id, CancellationToken cancellationToken)
    {
        var todo = await _todoRepository.GetByIdAsync(id, cancellationToken);
        return todo ?? throw new KeyNotFoundException($"Todo with id '{id}' was not found.");
    }

    private static TodoResponse ToResponse(Todo todo) =>
        new(
            todo.Id,
            todo.Title,
            todo.Description,
            todo.IsCompleted,
            todo.Priority,
            todo.DueDate,
            todo.CreatedAt,
            todo.UpdatedAt,
            todo.IsArchived,
            todo.ArchivedAt);
}
