using TaskApi.Services;
using Xunit;

namespace TaskApi.UnitTests;

public class BackgroundAddTests
{
    [Fact]
    public async Task Add_InBackground_IsVisible()
    {
        var service = new TodoService();
        _ = Task.Run(async () =>
        {
            await Task.Delay(Random.Shared.Next(0, 100));
            service.Add("Uciti VVS");
        });
        await Task.Delay(50);
        Assert.Single(service.GetAll());
    }
}
