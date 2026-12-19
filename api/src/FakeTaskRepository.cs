using System.Runtime.CompilerServices;

namespace TaskManager.Api;

class FakeTaskRepository : ITaskRepository
{
    private readonly Dictionary<Guid, UserTask> Tasks = [];

    public FakeTaskRepository()
    {
        var now = DateTime.UtcNow;
        var sample = new UserTask(
            Id: Guid.NewGuid(),
            Title: "Sample task (in-memory data, lost on restart)",
            Priority: UserTaskPriority.Medium,
            DueDate: null,
            IsDone: false,
            CreatedAt: now,
            UpdatedAt: now);
        Tasks[sample.Id] = sample;
    }

    public async IAsyncEnumerable<UserTask> GetAllAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        foreach (var task in Tasks.Values)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await Task.Yield();
            yield return task;
        }
    }

    public async IAsyncEnumerable<UserTask> GetFilteredAsync(
        bool? done,
        UserTaskPriority? priority,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        foreach (var task in Tasks.Values)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await Task.Yield();
            if (done is not null && task.IsDone != done.Value)
                continue;
            if (priority is not null && task.Priority != priority.Value)
                continue;
            yield return task;
        }
    }

    public Task<UserTask?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(Tasks.GetValueOrDefault(id));
    }

    public Task<UserTask> CreateAsync(UserTask task, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(task);

        var created = task with
        {
            Id = Guid.NewGuid(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        Tasks[created.Id] = created;
        return Task.FromResult(created);
    }

    public Task<bool> UpdateAsync(UserTask task, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentNullException.ThrowIfNull(task);

        if (!Tasks.ContainsKey(task.Id))
            return Task.FromResult(false);

        Tasks[task.Id] = task;
        return Task.FromResult(true);
    }

    public Task<bool> SetDoneAsync(Guid id, bool isDone, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!Tasks.TryGetValue(id, out UserTask? existing))
            return Task.FromResult(false);

        Tasks[id] = existing with { IsDone = isDone };
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult(Tasks.Remove(id));
    }
}