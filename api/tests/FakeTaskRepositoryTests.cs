using System.Net.Http.Json;
using System.Text.Json;

namespace TaskManager.Api.Tests;

public class FakeTaskRepositoryTests
{
    [Test]
    public async Task StartsWithSampleTask()
    {
        using var client = new NoDbTaskManagerFactory().CreateClient();


        using var doc = await client.GetFromJsonAsync<JsonDocument>("/tasks");


        Assert.That(doc?.RootElement.GetArrayLength(), Is.EqualTo(1));
        Assert.That(doc?.RootElement[0].GetProperty("title").GetString(), Does.Contain("in-memory"));
    }
}
