using TaskApi.Models;

namespace TaskApi.Services;

public class TodoService
{
    private readonly List<TodoItem> tasks = new();
    private readonly object sync = new();
    private int nextId = 1;

    public IReadOnlyList<TodoItem> GetAll()
    {
        lock (sync)
        {
            return tasks.ToArray();
        }
    }

    public TodoItem Add(string? title, bool isCompleted = false)
    {
        string validTitle = ValidateTitle(title);

        lock (sync)
        {
            var task = new TodoItem(nextId++, validTitle, isCompleted);
            tasks.Add(task);
            return task;
        }
    }

    public TodoItem? Update(int id, string? title, bool isCompleted)
    {
        string validTitle = ValidateTitle(title);

        lock (sync)
        {
            int index = tasks.FindIndex(task => task.Id == id);

            if (index == -1)
                return null;

            var updatedTask = new TodoItem(id, validTitle, tasks[index].IsCompleted);
            tasks[index] = updatedTask;
            return updatedTask;
        }
    }

    public bool Delete(int id)
    {
        lock (sync)
        {
            return tasks.RemoveAll(task => task.Id == id) > 0;
        }
    }

    private static string ValidateTitle(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Naziv zadatka je obavezan.");

        return title.Trim();
    }
}
