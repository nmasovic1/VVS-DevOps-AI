using TaskApi.Services;
using Xunit;

namespace TaskApi.UnitTests;

public class BackgroundAddTests
{
    [Fact]
    public async Task Add_InBackground_IsVisible()
    {
        var service = new TodoService();
        await Task.Run(() => service.Add("Uciti VVS"));
        Assert.Single(service.GetAll());
    }
}
