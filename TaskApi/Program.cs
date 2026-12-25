using TaskApi.Models;
using TaskApi.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<TodoService>();

var app = builder.Build();

app.MapGet("/api/tasks", (TodoService service) =>
{
    return Results.Ok(service.GetAll());
});

app.MapPost("/api/tasks", IResult (TodoRequest request, TodoService service) =>
{
    try
    {
        var task = service.Add(request.Title, request.IsCompleted);
        return Results.Created($"/api/tasks/{task.Id}", task);
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(new { message = exception.Message });
    }
});

app.MapPut("/api/tasks/{id:int}", IResult (int id, TodoRequest request, TodoService service) =>
{
    try
    {
        var task = service.Update(id, request.Title, request.IsCompleted);

        if (task is null)
            return Results.NotFound(new { message = "Zadatak nije pronadjen." });

        return Results.Ok(task);
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(new { message = exception.Message });
    }
});

app.MapDelete("/api/tasks/{id:int}", IResult (int id, TodoService service) =>
{
    if (!service.Delete(id))
        return Results.NotFound(new { message = "Zadatak nije pronadjen." });

    return Results.NoContent();
});

app.Run();

public partial class Program { }
