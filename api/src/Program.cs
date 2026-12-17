using System.Text.Json;
using System.Text.Json.Serialization;

using Microsoft.AspNetCore.Mvc;

using TaskManager.Api;
using TaskManager.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not found.");
builder.Services.AddTaskRepository(connectionString);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = ctx =>
        {
            (string Field, string Message)? knownError = null;
            foreach (var (key, value) in ctx.ModelState)
            {
                if (key is nameof(UserTask.Title))
                {
                    knownError = ("title", value.Errors.First().ErrorMessage);
                    break;
                }
                if (key is "$.title")
                {
                    knownError = ("title", "Title must be a string between 1 and 120 characters.");
                    break;
                }
                if (key is nameof(UserTask.Priority) or "$.priority")
                {
                    knownError = ("priority", "Priority must be 'low', 'medium', or 'high'.");
                    break;
                }
            }

            return knownError is null
                ? new BadRequestObjectResult(ctx.ModelState)
                : new UnprocessableEntityObjectResult(new { knownError.Value.Field, knownError.Value.Message });
        };
    });

builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseCors(options =>
{
    options.WithOrigins(
            "http://localhost:3000",
            "http://frontend.localhost:3000",
            "http://frontend:3000")
        .AllowAnyMethod()
        .AllowAnyHeader();
});

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
