using System.Text.Json;
using System.Text.Json.Serialization;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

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
            string? errorField = null;
            ModelStateEntry? stateEntry = null;

            foreach (var (key, value) in ctx.ModelState)
            {
                if (key == nameof(UserTask.Title) || key == "$.title")
                {
                    errorField = "title";
                    stateEntry = value;
                    break;
                }

                if (key == nameof(UserTask.Priority) || key == "$.priority")
                {
                    errorField = "priority";
                    stateEntry = value;
                    break;
                }
            }

            if (errorField is null)
            {
                return new BadRequestObjectResult(ctx.ModelState);
            }

            return new UnprocessableEntityObjectResult(
                new
                {
                    Field = errorField,
                    Message = stateEntry!.Errors.First().ErrorMessage
                });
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
