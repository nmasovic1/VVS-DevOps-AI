using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace TaskApi.IntegrationTests;

public class TodoApiTests : IDisposable
{
    private readonly WebApplicationFactory<Program> factory;
    private readonly HttpClient client;

    private const string Url = "/api/tasks";

    public TodoApiTests()
    {
        factory = new WebApplicationFactory<Program>();
        client = factory.WithWebHostBuilder(builder =>
            builder.UseEnvironment("Production")).CreateClient();
    }

    public record TodoResponse(
        int Id, string Title, bool IsCompleted);

    private async Task<TodoResponse> CreateTask()
    {
        var response = await client.PostAsJsonAsync(Url,
            new { title = "Uciti VVS", isCompleted = false });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        return (await response.Content
            .ReadFromJsonAsync<TodoResponse>())!;
    }

    private async Task<List<TodoResponse>> GetTasks()
    {
        return (await client
            .GetFromJsonAsync<List<TodoResponse>>(Url))!;
    }

    // API01 - Dohvatanje prazne liste
    [Fact]
    public async Task API01_Get_EmptyList()
    {
        var response = await client.GetAsync(Url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var tasks = await response.Content
            .ReadFromJsonAsync<List<TodoResponse>>();

        Assert.NotNull(tasks);
        Assert.Empty(tasks);
    }

    // API02 - Dohvatanje popunjene liste
    [Fact]
    public async Task API02_Get_ListWithTask()
    {
        var created = await CreateTask();

        var response = await client.GetAsync(Url);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var tasks = await response.Content
            .ReadFromJsonAsync<List<TodoResponse>>();

        Assert.NotNull(tasks);
        Assert.Equal(created, Assert.Single(tasks));
    }

    // API03 - Kreiranje validnog zadatka
    [Fact]
    public async Task API03_Post_ValidTask()
    {
        var response = await client.PostAsJsonAsync(Url,
            new { title = "Novi zadatak", isCompleted = false });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var task = await response.Content
            .ReadFromJsonAsync<TodoResponse>();

        Assert.NotNull(task);
        Assert.True(task.Id > 0);
        Assert.Equal("Novi zadatak", task.Title);
        Assert.False(task.IsCompleted);

        Assert.Equal(task, Assert.Single(await GetTasks()));
    }

    // API04 - Kreiranje zadatka s praznim naslovom
    [Fact]
    public async Task API04_Post_EmptyTitle()
    {
        var response = await client.PostAsJsonAsync(Url,
            new { title = "", isCompleted = false });

        Assert.Equal(HttpStatusCode.BadRequest,
            response.StatusCode);

        Assert.Empty(await GetTasks());
    }

    // API05 - Kreiranje zadatka s neispravnim JSON-om
    [Fact]
    public async Task API05_Post_InvalidJson()
    {
        var content = new StringContent(
            "{\"title\":",
            Encoding.UTF8,
            "application/json");

        var response = await client.PostAsync(Url, content);

        Assert.Equal(HttpStatusCode.BadRequest,
            response.StatusCode);

        Assert.Empty(await GetTasks());
    }

    // API06 - Izmjena postojeceg zadatka
    [Fact]
    public async Task API06_Put_ExistingTask()
    {
        var created = await CreateTask();

        var response = await client.PutAsJsonAsync(
            $"{Url}/{created.Id}",
            new { title = "Zavrsen zadatak", isCompleted = true });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var updated = await response.Content
            .ReadFromJsonAsync<TodoResponse>();

        Assert.NotNull(updated);
        Assert.Equal(created.Id, updated.Id);
        Assert.Equal("Zavrsen zadatak", updated.Title);
        Assert.True(updated.IsCompleted);

        Assert.Equal(updated, Assert.Single(await GetTasks()));
    }

    // API07 - Izmjena nepostojeceg zadatka
    [Fact]
    public async Task API07_Put_NonExistingTask()
    {
        var response = await client.PutAsJsonAsync(
            $"{Url}/999",
            new { title = "Izmjena", isCompleted = true });

        Assert.Equal(HttpStatusCode.NotFound,
            response.StatusCode);

        Assert.Empty(await GetTasks());
    }

    // API08 - Izmjena zadatka s nevalidnim naslovom
    [Fact]
    public async Task API08_Put_InvalidTitle()
    {
        var created = await CreateTask();

        var response = await client.PutAsJsonAsync(
            $"{Url}/{created.Id}",
            new { title = "   ", isCompleted = true });

        Assert.Equal(HttpStatusCode.BadRequest,
            response.StatusCode);

        Assert.Equal(created, Assert.Single(await GetTasks()));
    }

    // API09 - Brisanje postojeceg zadatka
    [Fact]
    public async Task API09_Delete_ExistingTask()
    {
        var created = await CreateTask();

        var response = await client.DeleteAsync(
            $"{Url}/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent,
            response.StatusCode);

        Assert.Empty(await response.Content.ReadAsStringAsync());
        Assert.Empty(await GetTasks());
    }

    // API10 - Brisanje nepostojeceg zadatka
    [Fact]
    public async Task API10_Delete_NonExistingTask()
    {
        var response = await client.DeleteAsync($"{Url}/999");

        Assert.Equal(HttpStatusCode.NotFound,
            response.StatusCode);

        Assert.Empty(await GetTasks());
    }

    public void Dispose()
    {
        client.Dispose();
        factory.Dispose();
    }
}