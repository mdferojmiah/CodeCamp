using Microsoft.EntityFrameworkCore;
using TestProject.Models;

namespace TestProject.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Todo> Todos => Set<Todo>();
}
