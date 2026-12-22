using TestProject.Models;

namespace TestProject.Repositories;

public interface ITodoRepository
{
    Task<IEnumerable<Todo>> GetAllAsync(
        bool? isCompleted,
        Priority? priority,
        bool includeArchived,
        CancellationToken cancellationToken = default);
    Task<IEnumerable<Todo>> SearchAsync(string query, CancellationToken cancellationToken = default);
    Task<Todo?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Todo> CreateAsync(Todo todo, CancellationToken cancellationToken = default);
    Task<IEnumerable<Todo>> CreateBulkAsync(IEnumerable<Todo> todos, CancellationToken cancellationToken = default);
    Task<Todo> UpdateAsync(Todo todo, CancellationToken cancellationToken = default);
    Task DeleteAsync(Todo todo, CancellationToken cancellationToken = default);
    Task DeleteBulkAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default);
    Task<int> ArchiveOverdueTodos(CancellationToken cancellationToken = default);
}
