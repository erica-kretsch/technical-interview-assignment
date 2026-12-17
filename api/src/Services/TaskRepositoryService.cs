namespace TaskManager.Api.Services;

static class TaskRepositoryServiceExtensions
{
    public static IServiceCollection AddTaskRepository(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not found.");

        var useFakes = configuration.GetSection("DataAccess")?.GetValue<string>("Tasks")?.Equals("Fake", StringComparison.OrdinalIgnoreCase) ?? false;

        services.AddSingleton<ITaskRepository>(sp =>
            useFakes
                ? new FakeTaskRepository()
                : new DbTaskRepository(connectionString)
        );

        if (!useFakes)
        {
            services.AddHealthChecks().AddNpgSql(connectionString, name: "db");
        }

        services.AddHostedService<TaskRepositoryService>();

        return services;
    }
}

class TaskRepositoryService : IHostedService
{
    public Task StartAsync(CancellationToken cancellationToken)
    {
        // TODO: any data migration
        return Task.CompletedTask;
    }

    Task IHostedService.StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
