using System.Data.Common;
using System.Runtime.CompilerServices;

using Dapper;

namespace TaskManager.Api;

class DbTaskRepository(string connectionString) : ITaskRepository
{
    static DbTaskRepository()
    {
        SqlMapper.Settings.PreferTypeHandlersForEnums = true;
        SqlMapper.AddTypeHandler(new StringEnumTypeHandler<UserTaskPriority> { ToLowerCase = true });
        DefaultTypeMap.MatchNamesWithUnderscores = true;
    }

    public async Task<UserTask> CreateAsync(UserTask task, CancellationToken cancellationToken = default)
    {
        using var conn = await GetConnectionAsync(cancellationToken);
        var id = await conn.QuerySingleAsync<Guid>(new(
            @"INSERT INTO tasks (title, priority, due_date, done) VALUES (@Title, @Priority, @DueDate, @IsDone) RETURNING id",
            parameters: task,
            cancellationToken: cancellationToken));
        return task with { Id = id };
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using var conn = await GetConnectionAsync(cancellationToken);
        var rowsAffected = await conn.ExecuteAsync(new(
            @"DELETE FROM tasks WHERE id = @Id",
            parameters: new { Id = id },
            cancellationToken: cancellationToken));

        return rowsAffected > 0;
    }

    public async IAsyncEnumerable<UserTask> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var conn = await GetConnectionAsync(cancellationToken);
        var tasks = conn.QueryUnbufferedAsync<UserTask>(
            """
            SELECT id, title, priority, due_date, done AS IsDone, created_at, updated_at
            FROM tasks
            """);
        await foreach (var task in tasks.WithCancellation(cancellationToken))
            yield return task;
    }

    public async IAsyncEnumerable<UserTask> GetFilteredAsync(
        bool? done,
        UserTaskPriority? priority,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var conn = await GetConnectionAsync(cancellationToken);
        var tasks = conn.QueryUnbufferedAsync<UserTask>(
            """
            SELECT id, title, priority, due_date, done AS IsDone, created_at, updated_at
            FROM tasks
            WHERE (@Done IS NULL OR done = @Done)
              AND (@Priority IS NULL OR priority = @Priority)
            """,
            new { Done = done, Priority = priority });
        await foreach (var task in tasks.WithCancellation(cancellationToken))
            yield return task;
    }

    public async Task<UserTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        using var conn = await GetConnectionAsync(cancellationToken);
        return await conn.QuerySingleOrDefaultAsync<UserTask?>(new(
            """
            SELECT id, title, priority, due_date, done AS IsDone, created_at, updated_at
            FROM tasks
            WHERE id = @Id
            """,
            new { Id = id },
            cancellationToken: cancellationToken));
    }

    public async Task<bool> SetDoneAsync(Guid id, bool isDone, CancellationToken cancellationToken = default)
    {
        using var conn = await GetConnectionAsync(cancellationToken);
        var rowsAffected = await conn.ExecuteAsync(new(
            @"UPDATE tasks SET done = @IsDone, updated_at = NOW() WHERE id = @Id",
            parameters: new { Id = id, IsDone = isDone },
            cancellationToken: cancellationToken));

        return rowsAffected > 0;
    }

    public async Task<bool> UpdateAsync(UserTask task, CancellationToken cancellationToken = default)
    {
        using var conn = await GetConnectionAsync(cancellationToken);
        var rowsAffected = await conn.ExecuteAsync(new(
            @"UPDATE tasks SET title = @Title, priority = @Priority, due_date = @DueDate, done = @IsDone, updated_at = NOW() WHERE id = @Id",
            parameters: new { task.Id, task.Title, task.Priority, task.DueDate, task.IsDone },
            cancellationToken: cancellationToken));

        return rowsAffected > 0;
    }

    private async Task<DbConnection> GetConnectionAsync(CancellationToken cancellationToken = default)
    {
        var connection = new Npgsql.NpgsqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);
        return connection;
    }
}
