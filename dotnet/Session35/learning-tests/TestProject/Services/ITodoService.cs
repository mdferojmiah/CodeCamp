using TestProject.Models;

namespace TestProject.Services;

public interface ITodoService
{
    Task<IEnumerable<TodoResponse>> GetAllAsync(TodoFilter filter, CancellationToken cancellationToken = default);
    Task<IEnumerable<TodoResponse>> SearchAsync(string query, CancellationToken cancellationToken = default);
    Task<TodoResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TodoResponse> CreateAsync(CreateTodoRequest request, CancellationToken cancellationToken = default);
    Task<IEnumerable<TodoResponse>> CreateBulkAsync(IEnumerable<CreateTodoRequest> requests, CancellationToken cancellationToken = default);
    Task<TodoResponse> UpdateAsync(Guid id, UpdateTodoRequest request, CancellationToken cancellationToken = default);
    Task<TodoResponse> ToggleCompleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TodoResponse> UpdatePriorityAsync(Guid id, Priority priority, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task DeleteBulkAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default);
    Task<int> ArchiveOverdueTodos(CancellationToken cancellationToken = default);
}
    