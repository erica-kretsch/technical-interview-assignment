using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace TaskManager.Api.Tests;

public class CreateTaskValidationTests
{
    [Test]
    public async Task MissingTitle()
    {
        using var client = new NoDbTaskManagerFactory().CreateClient();
        var payload = new { priority = "medium" };


        var response = await client.PostAsJsonAsync("/tasks", payload);


        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.UnprocessableEntity));

        using var doc = await response.Content.ReadFromJsonAsync<JsonDocument>();
        var field = doc?.RootElement.GetProperty("field").GetString();

        Assert.That(field, Is.EqualTo("title"));
    }

    [Test]
    public async Task EmptyTitle()
    {
        using var client = new NoDbTaskManagerFactory().CreateClient();
        var payload = new { title = "", priority = "medium" };


        var response = await client.PostAsJsonAsync("/tasks", payload);


        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.UnprocessableEntity));

        using var doc = await response.Content.ReadFromJsonAsync<JsonDocument>();
        var field = doc?.RootElement.GetProperty("field").GetString();

        Assert.That(field, Is.EqualTo("title"));
    }

    [Test]
    public async Task LongTitle()
    {
        using var client = new NoDbTaskManagerFactory().CreateClient();
        var payload = new { title = new string('0', 121), priority = "medium" };

        var response = await client.PostAsJsonAsync("/tasks", payload);


        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.UnprocessableEntity));

        using var doc = await response.Content.ReadFromJsonAsync<JsonDocument>();
        var field = doc?.RootElement.GetProperty("field").GetString();

        Assert.That(field, Is.EqualTo("title"));
    }

    [Test]
    public async Task MissingPriority()
    {
        using var client = new NoDbTaskManagerFactory().CreateClient();
        var payload = new { title = new string('0', 120) };


        var response = await client.PostAsJsonAsync("/tasks", payload);


        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.UnprocessableEntity));

        using var doc = await response.Content.ReadFromJsonAsync<JsonDocument>();
        var field = doc?.RootElement.GetProperty("field").GetString();

        Assert.That(field, Is.EqualTo("priority"));
    }

    [Test]
    public async Task InvalidPriority()
    {
        using var client = new NoDbTaskManagerFactory().CreateClient();
        var payload = new { title = new string('0', 120), priority = "media" };

        var response = await client.PostAsJsonAsync("/tasks", payload);


        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.UnprocessableEntity));

        using var doc = await response.Content.ReadFromJsonAsync<JsonDocument>();
        var field = doc?.RootElement.GetProperty("field").GetString();

        Assert.That(field, Is.EqualTo("priority"));
    }

    [Test]
    public async Task NoDueDate()
    {
        using var client = new NoDbTaskManagerFactory().CreateClient();
        var payload = new { title = new string('0', 120), priority = "medium" };


        var response = await client.PostAsJsonAsync("/tasks", payload);


        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
    }

    [Test]
    public async Task WithAllFields()
    {
        using var client = new NoDbTaskManagerFactory().CreateClient();
        var payload = new { title = new string('0', 120), priority = "medium", dueDate = "2024-06-01" };


        var response = await client.PostAsJsonAsync("/tasks", payload);


        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
    }

    [TestCase("""{"title":"a","priority":"low","dueDate":5}""", TestName = "InvalidDueDateHidesInternals")]
    [TestCase("""{bad""", TestName = "MalformedJsonHidesInternals")]
    public async Task InvalidJsonHidesInternals(string json)
    {
        using var client = new NoDbTaskManagerFactory().CreateClient();
        using var payload = new StringContent(json, Encoding.UTF8, "application/json");


        var response = await client.PostAsync("/tasks", payload);


        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

        var body = await response.Content.ReadAsStringAsync();

        Assert.That(body, Does.Not.Contain("TaskManager").And.Not.Contain("BytePositionInLine"));
    }
}
