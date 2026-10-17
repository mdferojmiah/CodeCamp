using Microsoft.EntityFrameworkCore;

namespace learning_docker;

public class Todo
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
}

public record TodoRequst(string Title);

public class TodoDb(DbContextOptions<TodoDb> options): DbContext(options)
{
    public DbSet<Todo> Todos => Set<Todo>();
}