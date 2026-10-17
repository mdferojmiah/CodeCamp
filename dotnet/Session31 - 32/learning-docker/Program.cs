using learning_docker;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddDbContext<TodoDb>(options => options.UseInMemoryDatabase("TodoList"));

builder.Services.AddDbContext<TodoDb>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("Postgres"));
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<TodoDb>().Database.Migrate();

app.MapGet("/todos", async (TodoDb db) => await db.Todos.ToListAsync());

app.MapGet("/todos/{id}", async (int id, TodoDb db) =>
{
    var result = await db.Todos.FindAsync(id);
    return result is not null ? Results.Ok(result) : Results.NotFound();
});

app.MapPost("/todos", async (TodoRequst request, TodoDb db) =>
{
    var todo = new Todo() { Title = request.Title };
    await db.AddAsync(todo);
    await db.SaveChangesAsync();
    return Results.Created($"/todos/{todo.Id}", todo);
});

app.MapPut("/todos/{id}", async(int id, TodoRequst request, TodoDb db) =>
{
    var existingTodo = await db.Todos.FindAsync(id);
    if (existingTodo is null) return Results.NotFound();
    existingTodo.Title = request.Title;
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapPatch("/todos/{id}/complete", async (int id, TodoDb db) =>
{
    var todo = await db.Todos.FindAsync(id);
    if (todo is null) return Results.NotFound();
    todo.IsCompleted = true;
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapDelete("/todos/{id}", async (int id, TodoDb db) =>
{
    var todo = await db.Todos.FindAsync(id);
    if (todo is null) return Results.NotFound();
    db.Todos.Remove(todo);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.UseHttpsRedirection();

app.Run();
