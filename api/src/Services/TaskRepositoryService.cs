namespace TaskManager.Api.Services;

static class TaskRepositoryServiceExtensions
{
    public static IServiceCollection AddTaskRepository(this IServiceCollection services, IConfiguration configuration)
    {
        var useFakes = configuration.GetSection("DataAccess")?.GetValue<string>("Tasks")?.Equals("Fake", StringComparison.OrdinalIgnoreCase) ?? false;

        if (useFakes)
        {
            services.AddSingleton<ITaskRepository, FakeTaskRepository>();
        }
        else
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not found.");

            services.AddSingleton<ITaskRepository>(new DbTaskRepository(connectionString));
            services.AddHealthChecks().AddNpgSql(connectionString, name: "db");
        }

        services.AddHostedService<TaskRepositoryService>();

        return services;
    }
}

class TaskRepositoryService(ITaskRepository repository, ILogger<TaskRepositoryService> logger) : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken)
    {
        if (repository is FakeTaskRepository)
        {
            logger.LogWarning("Using the in-memory fake task repository. Tasks are not saved to the database and will be lost on restart.");
        }

        // TODO: any data migration
        return Task.CompletedTask;
    }

    Task IHostedService.StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
