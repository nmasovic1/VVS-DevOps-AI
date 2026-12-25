using TaskApi.Models;
using TaskApi.Services;
using Xunit;

namespace TaskApi.UnitTests;

public class TodoServiceTests
{
    [Fact]
    public void Add_ValidTitle_AddsTaskToList()
    {
        var service = new TodoService();

        var task = service.Add("  Uciti VVS  ");

        Assert.Equal(new TodoItem(1, "Uciti VVS", false), task);
        Assert.Equal(task, Assert.Single(service.GetAll()));
    }

    [Fact]
    public void Add_WhitespaceTitle_ThrowsArgumentException()
    {
        var service = new TodoService();

        Assert.Throws<ArgumentException>(() => service.Add("   "));
        Assert.Empty(service.GetAll());
    }

    [Fact]
    public void Update_ExistingTask_ChangesTitleAndStatus()
    {
        var service = new TodoService();
        var task = service.Add("Uciti VVS");

        var updated = service.Update(task.Id, "Zavrsiti izvjestaj", true);

        Assert.Equal(new TodoItem(task.Id, "Zavrsiti izvjestaj", true), updated);
        Assert.Equal(updated, Assert.Single(service.GetAll()));
    }

    [Fact]
    public void Update_UnknownId_ReturnsNull()
    {
        var service = new TodoService();

        var updated = service.Update(99, "Novi naziv", true);

        Assert.Null(updated);
        Assert.Empty(service.GetAll());
    }

    [Fact]
    public void Delete_ExistingTask_RemovesTaskFromList()
    {
        var service = new TodoService();
        var task = service.Add("Uciti VVS");

        bool deleted = service.Delete(task.Id);

        Assert.True(deleted);
        Assert.Empty(service.GetAll());
    }
}
