namespace TestProject.Models;

/// <summary>Filters the todo items returned by a list request.</summary>
public sealed record TodoFilter(
    bool? IsCompleted = null,
    Priority? Priority = null,
    bool IncludeArchived = false);

/// <summary>Represents a todo item returned by the API.</summary>
public sealed record TodoResponse(
    Guid Id,
    string Title,
    string? Description,
    bool IsCompleted,
    Priority Priority,
    DateTime? DueDate,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    bool IsArchived,
    DateTime? ArchivedAt);

/// <summary>Data required to create a todo item.</summary>
public sealed record CreateTodoRequest(
    string Title,
    string? Description = null,
    Priority Priority = Priority.Medium,
    DateTime? DueDate = null);

/// <summary>Fields that can be changed when updating a todo item.</summary>
public sealed record UpdateTodoRequest(
    string? Title = null,
    string? Description = null,
    bool? IsCompleted = null,
    Priority? Priority = null,
    DateTime? DueDate = null);

/// <summary>Sets the priority of a todo item.</summary>
public sealed record UpdateTodoPriorityRequest(Priority Priority);

/// <summary>Identifies todo items to delete in a bulk request.</summary>
public sealed record DeleteTodosRequest(IEnumerable<Guid> Ids);

/// <summary>Reports how many overdue todo items were archived.</summary>
public sealed record ArchiveOverdueTodosResponse(int ArchivedCount);
