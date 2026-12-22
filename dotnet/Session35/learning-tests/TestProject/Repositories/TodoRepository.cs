using Microsoft.EntityFrameworkCore;
using TestProject.Data;
using TestProject.Models;

namespace TestProject.Repositories;

public class TodoRepository : ITodoRepository
{
    private readonly AppDbContext _dbContext;

    public TodoRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<IEnumerable<Todo>> GetAllAsync(
        bool? isCompleted,
        Priority? priority,
        bool includeArchived,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Todo> todos = _dbContext.Todos.AsNoTracking();
        if (!includeArchived)
        {
            todos = todos.Where(todo => !todo.IsArchived);
        }

        if (isCompleted.HasValue)
        {
            todos = todos.Where(todo => todo.IsCompleted == isCompleted.Value);
        }

        if (priority.HasValue)
        {
            todos = todos.Where(todo => todo.Priority == priority.Value);
        }

        return await todos
            .OrderByDescending(todo => todo.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Todo>> SearchAsync(
        string query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        return await _dbContext.Todos
            .AsNoTracking()
            .Where(todo =>
                !todo.IsArchived &&
                (todo.Title.Contains(query) ||
                 (todo.Description != null && todo.Description.Contains(query))))
            .OrderByDescending(todo => todo.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public Task<Todo?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _dbContext.Todos.FindAsync([id], cancellationToken).AsTask();

    public async Task<Todo> CreateAsync(Todo todo, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(todo);
        _dbContext.Todos.Add(todo);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return todo;
    }

    public async Task<IEnumerable<Todo>> CreateBulkAsync(
        IEnumerable<Todo> todos,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(todos);
        var todoList = todos.ToList();
        if (todoList.Count == 0)
        {
            return [];
        }

        _dbContext.Todos.AddRange(todoList);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return todoList;
    }

    public async Task<Todo> UpdateAsync(Todo todo, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(todo);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return todo;
    }

    public async Task DeleteAsync(Todo todo, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(todo);
        _dbContext.Todos.Remove(todo);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteBulkAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(ids);

        var todoIds = ids.Distinct().ToArray();
        if (todoIds.Length == 0)
        {
            return;
        }

        var todos = await _dbContext.Todos
            .Where(todo => todoIds.Contains(todo.Id))
            .ToListAsync(cancellationToken);

        if (todos.Count == 0)
        {
            return;
        }

        _dbContext.Todos.RemoveRange(todos);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<int> ArchiveOverdueTodos(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var overdueTodos = await _dbContext.Todos
            .Where(todo =>
                !todo.IsCompleted &&
                !todo.IsArchived &&
                todo.DueDate.HasValue &&
                todo.DueDate.Value < now)
            .ToListAsync(cancellationToken);

        foreach (var todo in overdueTodos)
        {
            todo.IsArchived = true;
            todo.ArchivedAt = now;
            todo.UpdatedAt = now;
        }

        if (overdueTodos.Count > 0)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        return overdueTodos.Count;
    }
}
