using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseHttpsRedirection();

var todos = new List<Todo>
{
    new(1, "First task", false),
    new(2, "Second task", true)
};

app.MapGet("/todos", () => todos);

app.MapGet("/todos/{id}", (int id) =>
    todos.FirstOrDefault(x => x.Id == id) is { } t ? Results.Ok(t) : Results.NotFound());

app.MapPost("/todos", ([FromBody] TodoInput input) =>
{
    var id = todos.Count == 0 ? 1 : todos.Max(x => x.Id) + 1;
    var todo = new Todo(id, input.Title, false);
    todos.Add(todo);
    return Results.Created($"/todos/{id}", todo);
});

app.MapPut("/todos/{id}", (int id, [FromBody] TodoInput input) =>
{
    var idx = todos.FindIndex(x => x.Id == id);
    if (idx == -1) return Results.NotFound();

    var updated = todos[idx] with { Title = input.Title };
    todos[idx] = updated;
    return Results.Ok(updated);
});

app.MapDelete("/todos/{id}", (int id) =>
{
    var idx = todos.FindIndex(x => x.Id == id);
    if (idx == -1) return Results.NotFound();

    todos.RemoveAt(idx);
    return Results.NoContent();
});

app.Run();

record Todo(int Id, string Title, bool Done);
record TodoInput(string Title);