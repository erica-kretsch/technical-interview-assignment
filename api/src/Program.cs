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
            if (ctx.ModelState.Keys.Except([nameof(UserTask.Title), nameof(UserTask.Priority)]).Any())
            {
                return new BadRequestObjectResult(ctx.ModelState);
            }

            var firstError = ctx.ModelState
                .Where(entry => entry.Value?.Errors.Count > 0)
                .Select(entry => new
                {
                    Field = JsonNamingPolicy.CamelCase.ConvertName(entry.Key),
                    Message = entry.Value!.Errors.First().ErrorMessage
                })
                .FirstOrDefault();

            return new UnprocessableEntityObjectResult(firstError);
        };
    });

builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseHttpsRedirection();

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
