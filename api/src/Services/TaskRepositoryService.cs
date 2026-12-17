namespace TaskManager.Api.Services;

static class TaskRepositoryServiceExtensions
{
    public static IServiceCollection AddTaskRepository(this IServiceCollection services, string connectionString)
    {
        services.AddSingleton<ITaskRepository>(sp =>
            #if DEBUG
            new FakeTaskRepository()
            #else
            new DbTaskRepository(connectionString)
            #endif
        );

        #if !DEBUG
        services.AddHealthChecks().AddNpgSql(connectionString, name: "db");
        #endif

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
