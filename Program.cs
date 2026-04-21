using TodoApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", corsBuilder =>
    {
        corsBuilder.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
}

app.UseCors("AllowFrontend");

var todos = new List<Todo>
{
    new() { Id = Guid.NewGuid(), Title = "Set up Todo API", Completed = true },
    new() { Id = Guid.NewGuid(), Title = "Build React Todo frontend", Completed = false }
};

app.MapGet("/api/todos", () => Results.Ok(todos));

app.MapPost("/api/todos", (TodoInput input) =>
{
    if (string.IsNullOrWhiteSpace(input.Title))
    {
        return Results.BadRequest(new { message = "Title is required." });
    }

    var todo = new Todo
    {
        Id = Guid.NewGuid(),
        Title = input.Title.Trim(),
        Completed = input.Completed
    };

    todos.Add(todo);
    return Results.Created($"/api/todos/{todo.Id}", todo);
});

app.MapPut("/api/todos/{id:guid}", (Guid id, TodoInput input) =>
{
    if (string.IsNullOrWhiteSpace(input.Title))
    {
        return Results.BadRequest(new { message = "Title is required." });
    }

    var index = todos.FindIndex(t => t.Id == id);
    if (index < 0)
    {
        return Results.BadRequest(new { message = "Todo not found." });
    }

    todos[index] = new Todo
    {
        Id = id,
        Title = input.Title.Trim(),
        Completed = input.Completed
    };

    return Results.Ok(todos[index]);
});

app.MapDelete("/api/todos/{id:guid}", (Guid id) =>
{
    var removed = todos.RemoveAll(t => t.Id == id);
    if (removed == 0)
    {
        return Results.BadRequest(new { message = "Todo not found." });
    }

    return Results.NoContent();
});

app.Run();
